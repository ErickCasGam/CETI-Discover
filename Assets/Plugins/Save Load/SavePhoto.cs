using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.Events;

public class SavePhoto : MonoBehaviour
{
    public UnityEvent Function_onPicked_Return; // Visual Scripting trigger [On Unity Event]
    public UnityEvent Function_onSaved_Return; // Visual Scripting trigger [On Unity Event]

    public RawImage rawImage; // Referencia a la RawImage donde se mostrará la imagen cargada

    private Texture2D loadedTexture; // Variable para almacenar la textura cargada

    private const string textureKey = "SavedTexture"; // Clave para guardar y cargar la textura desde PlayerPrefs

    public NativeFilePicker.Permission permission; // Permission to access Camera Roll

    public void SavePhotoToCameraRoll(Texture2D MyTexture,string AlbumName, string filename)
    {
        NativeGallery.SaveImageToGallery(MyTexture, AlbumName, filename , (callback, path) => 
        {
            if (callback == false)
            {
                Debug.Log("Failed to save !");
            }
            else
            {
                Debug.Log("Photo is saved to Camera Roll on phone device.");

                Function_onSaved_Return.Invoke(); // Triggered [On Unity Event] in Visual Scripting
            }
        
        });

    }

    public void PickPhotoCameraRoll()
    {
        
        if ( permission == NativeFilePicker.Permission.Granted)
        {
            Debug.Log("Permission Granted");
            NativeFilePicker.PickFile((path) =>
            {
                if (path == null)
                {
                    Debug.Log("Pick Photo : Canceled");
                }
                else
                {
                    Debug.Log("Pick Photo : Success");
                    Variables.ActiveScene.Set("Picked File", path);
                    LoadTextureFromFile(path);
                    Function_onPicked_Return.Invoke(); // Triggered [On Unity Event] in Visual Scripting
                }
            }, "image/*");
        }
        else
        {
            Debug.Log("Permission Not Granted");
            AskPermission();
            
        }

    }

    public async void AskPermission()
    {
        NativeFilePicker.Permission permissionResult = await NativeFilePicker.RequestPermissionAsync(false);
        permission = permissionResult;

        if (permission == NativeFilePicker.Permission.Granted)
        {
            PickPhotoCameraRoll();
        }
    }

    private void LoadTextureFromFile(string path)
    {
        // Lee los bytes de la imagen
        byte[] bytes = System.IO.File.ReadAllBytes(path);

        // Crea una nueva textura y la carga con los bytes de la imagen
        loadedTexture = new Texture2D(2, 2);
        loadedTexture.LoadImage(bytes);

        // Asigna la textura a la RawImage
        rawImage.gameObject.SetActive(true);
        rawImage.texture = loadedTexture;

        // Guarda la textura en PlayerPrefs para que persista entre escenas
        SaveTextureToPlayerPrefs();
    }

    private void SaveTextureToPlayerPrefs()
    {

        string encodedTexture = System.Convert.ToBase64String(loadedTexture.EncodeToPNG());

        PlayerPrefs.SetString(textureKey, encodedTexture);
        PlayerPrefs.Save();
    }

    private void Start()
    {
        // Carga la textura guardada al iniciar la escena
        LoadTextureFromPlayerPrefs();
    }

    private void LoadTextureFromPlayerPrefs()
    {
        // Comprueba si hay una textura guardada en PlayerPrefs
        if (PlayerPrefs.HasKey(textureKey))
        {
            // Obtiene la textura guardada desde PlayerPrefs
            rawImage.gameObject.SetActive(true);
            string encodedTexture = PlayerPrefs.GetString(textureKey);
            byte[] bytes = System.Convert.FromBase64String(encodedTexture);

            // Crea una nueva textura y la carga con los bytes guardados
            loadedTexture = new Texture2D(2, 2);
            loadedTexture.LoadImage(bytes);

            // Asigna la textura a la RawImage
            rawImage.texture = loadedTexture;
        }
    }
}
