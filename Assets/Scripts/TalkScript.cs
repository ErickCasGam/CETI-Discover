using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NPCController : MonoBehaviour
{
    [SerializeField] private GameObject TalkMark;
    [SerializeField] private GameObject UI;
    [SerializeField] private GameObject TextUI;
    [SerializeField] private Button ActionBtn;
    [SerializeField] private TMP_Text TalkText;
    [SerializeField, TextArea(4, 6)] private string[] TextLines;
    private bool IsPlayerInRange = false;
    private bool IsTalking = false;
    private int IndexLine=0;
    public float TextSpeed = 0.05f;
    public float LineSpeed = 2f;

     void Start()
    {
        // Suscribir el método Talk al evento onClick del botón
        ActionBtn.onClick.AddListener(Talk);
    }

    void OnDestroy()
    {
        // Desuscribir el método Talk del evento onClick cuando el objeto se destruya
        ActionBtn.onClick.RemoveListener(Talk);
    }

    public void Talk(){
        if(IsPlayerInRange){
            StartTalk();
        }
    } 

    private void StartTalk(){
            IsTalking = true;
            TextUI.SetActive (true);
            TalkMark.SetActive (false);
            UI.SetActive(false);
            IndexLine = 0;

            StartCoroutine(ShowLine());
    }

    private IEnumerator ShowLine(){
       TalkText.text = string.Empty;
        foreach(char ch in TextLines[IndexLine]){
            TalkText.text += ch;
            yield return new WaitForSeconds(TextSpeed);
        }
        yield return new WaitForSeconds(LineSpeed);
        NextLine();
    }

    private void NextLine(){
        IndexLine ++;
        
        if (IndexLine < TextLines.Length){
            StartCoroutine(ShowLine());
        }else {
            IsTalking = false;
            TextUI.SetActive (false);
            TalkMark.SetActive (true);
            UI.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TalkMark.SetActive(true);
            IsPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TalkMark.SetActive(false);
            IsPlayerInRange = false;
        }
    }

    public bool CheckPlayerInRange()
    {
        return IsPlayerInRange;
    }
}
