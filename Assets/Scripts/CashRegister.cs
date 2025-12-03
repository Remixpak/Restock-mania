using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CashRegister : MonoBehaviour
{
    [SerializeField] private GameObject ObjectRecived;//producto entregado
    private Client currentClient;//cliente actual
    private GameObject clientRequiredObj;//objeto que requiere
    

    void Update()
    {
        if (ObjectRecived != null && currentClient != null)
        {

            Debug.Log("obj requerido: " +  currentClient.GetObjectRequired().name);
            Debug.Log("obj entregado: " + ObjectRecived.gameObject.name);
            // si el tag coincide = producto correcto
            if (clientRequiredObj != null && clientRequiredObj.tag == ObjectRecived.tag)
            {
                Destroy(ObjectRecived);

                currentClient.objRecived(true);

                
                clientRequiredObj = currentClient.GetObjectRequired();

                ObjectRecived = null;
            }
        }
        if(ObjectRecived == null)
        {
            Debug.Log("Sin entregar");
        }
        if(currentClient == null)
        {
            Debug.Log("Sin Cliente");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Client"))
        {
            //guardamos el cliente
            currentClient = other.GetComponent<Client>();

            //guardamos el objeto que el cliente quiere
            clientRequiredObj = currentClient.GetObjectRequired();
        }
        else
        {
            //si no es cliente, es un producto que entrego el player
            ObjectRecived = other.gameObject;
        }
    }
}

