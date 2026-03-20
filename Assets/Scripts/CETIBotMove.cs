using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CETIBot : MonoBehaviour
{
   [SerializeField] private Transform objetivo;
   private NavMeshAgent navMeshAgent;
   [SerializeField] public Transform Player;
   public float radio; 

   private void Start() {

    navMeshAgent = GetComponent<NavMeshAgent>();
    navMeshAgent.updateRotation = false;
    navMeshAgent.updateUpAxis = false;

   }

   private void Update() {
      float PlayerDistance = Vector3.Distance(transform.position, Player.position);
      if (PlayerDistance > radio)
      {
         navMeshAgent.SetDestination(objetivo.position);
      }
      else
      {
         navMeshAgent.ResetPath();
      }
   }
    private void OnDrawGizmosSelected()
    {
        // Dibujar una esfera alrededor del objeto para visualizar el radio
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radio);
    }
}
