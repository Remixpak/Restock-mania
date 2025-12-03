using System.Collections.Generic;
using UnityEngine;

public class Client : MonoBehaviour
{
    [SerializeField] private GameObject ObjectRequired;
    [SerializeField] private List<GameObject> PosibleObj;
    [SerializeField] private Transform Target1;
    [SerializeField] private Transform Target2;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Transform end;
    public bool itemGot;
    private Transform currentTarget;

    void Start()
    {
        selectObj();
        UpdateTarget();
    }

    void Update()
    {
        if (ObjectRequired != null || currentTarget == end)
        {
            MoveToTarget();
        }
    }

    private void MoveToTarget()
    {
        if (currentTarget == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        float distance = Vector3.Distance(transform.position, currentTarget.position);

        if (distance < 0.1f && currentTarget != end)
        {
            currentTarget = end;
        }
        else if (distance < 0.1f && currentTarget == end)
        {
            Destroy(gameObject);
        }
    }

    private void selectObj()
    {
        if (PosibleObj == null || PosibleObj.Count == 0)
        {
            Debug.LogError("La lista PosibleObj está vacía en el cliente: " + name);
            return;
        }

        int randomIndex = Random.Range(0, PosibleObj.Count);
        ObjectRequired = PosibleObj[randomIndex];

        Debug.Log("Cliente "  + " eligió: " + ObjectRequired.tag);

        
        UpdateTarget();
    }


    private void UpdateTarget()
    {
        if (ObjectRequired == null) return;

        if (ObjectRequired == PosibleObj[0])
        {
            currentTarget = Target1;
        }
        else if (PosibleObj.Count > 1 && ObjectRequired == PosibleObj[1])
        {
            currentTarget = Target2;
        }
        else
        {
            currentTarget = null;
        }

    }

    public void objRecived(bool completed)
    {
        if (completed)
        {
            ObjectRequired = null;
            selectObj();
        }
    }

    public GameObject GetObjectRequired()
    {
        return ObjectRequired;
    }

    //método para asignar Targets desde el Spawn
    public void InitializeTargets(Transform t1, Transform t2, Transform e)
    {
        Target1 = t1;
        Target2 = t2;
        end = e;
    }
}
