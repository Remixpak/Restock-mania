using System.Collections.Generic;
using UnityEngine;

public class Shelf : MonoBehaviour
{
    [Header("Tipo de ítem que acepta esta shelf (tag)")]
    [SerializeField] private string itemType;

    [Header("Lista de posiciones donde se colocarán los objetos")]
    [SerializeField] private List<Transform> itemTransformList = new List<Transform>();

    // Objetos actualmente dentro de la shelf
    [SerializeField] private List<GameObject> itemList = new List<GameObject>();

    [SerializeField] private GameManager gameManager;

    private bool clientInside = false;

    private void OnTriggerEnter(Collider other)
    {
        //---------------------------------------------------------------------
        // 1. Si entra un objeto Y su tag coincide  reposición del estante
        //---------------------------------------------------------------------
        if (other.CompareTag(itemType))
        {
            TryRestockItem(other.gameObject);
        }

        //---------------------------------------------------------------------
        // 2. Si entra un cliente  toma solo 1 ítem
        //---------------------------------------------------------------------
        if (other.CompareTag("Client") && !clientInside)
        {
            if (itemList.Count > 0)
            {
                clientInside = true;

                Client client = other.GetComponent<Client>();

                if (!client.itemGot)
                {
                    client.itemGot = true;
                    RemoveItem();//el cliente toma el primer objeto
                    gameManager.AddScore(100);
                }
            }
            else
            {
                gameManager.GameOver = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Client"))
        {
            clientInside = false;
        }
    }

    // -------------------------------------------------------------------------
    //  MÉTODOS DE STOCK
    // -------------------------------------------------------------------------

    private void TryRestockItem(GameObject playerItem)
    {
        //buscar un spawn libre
        Transform freeSpot = null;

        foreach (Transform t in itemTransformList)
        {
            bool spotOccupied = false;

            //revisar si ya hay un objeto en esa posición
            foreach (GameObject obj in itemList)
            {
                if (obj != null &&
                    Vector3.Distance(obj.transform.position, t.position) < 0.05f)
                {
                    spotOccupied = true;
                    break;
                }
            }

            if (!spotOccupied)
            {
                freeSpot = t;
                break;
            }
        }

        if (freeSpot == null)
        {
            Debug.Log("Shelf llena, no hay lugar para reponer " + itemType);
            return;
        }

        //nstanciar copia en la shelf
        GameObject newItem = Instantiate(playerItem, freeSpot.position, freeSpot.rotation);

        //agregar a la lista interna
        itemList.Add(newItem);

        
        Destroy(playerItem);
        gameManager.AddScore(200);
    }

    private void RemoveItem()
    {
        if (itemList.Count == 0) return;

        GameObject item = itemList[0];

        if (item != null)
            Destroy(item);

        itemList.RemoveAt(0);
    }
}
