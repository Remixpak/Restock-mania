using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Client : MonoBehaviour
{
    [SerializeField] private GameObject ObjectRequired;
    [SerializeField] private List<GameObject> PosibleObj;
    // Start is called before the first frame update
    void Start()
    {
        selectObj();
    }

    // Update is called once per frame
    void Update()
    {
        if(ObjectRequired != null)
        {
            Debug.Log(ObjectRequired.tag);
        }
    }

    private void selectObj()
    {
        if (PosibleObj == null || PosibleObj.Count == 0)
        {
            Debug.LogError("La lista PosibleObj está vacía en el cliente: " + name);
            return;
        }
        if (ObjectRequired == null)
        {
            int randomIndex = Random.Range(0, 2); // 0 o 1
            ObjectRequired = PosibleObj[randomIndex];
        }
    }

    public void objRecived(bool completed)
    {
        if(completed)
        {
            ObjectRequired = null;
            selectObj();
        }
    }

    public GameObject GetObjectRequired()
    {

        return ObjectRequired; 
    }
}
