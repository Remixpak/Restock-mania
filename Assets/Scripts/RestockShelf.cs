using System.Collections.Generic;
using UnityEngine;

public class RestockShelf : MonoBehaviour
{
    [Header("Objetos que puede spawnear")]
    [SerializeField] private List<GameObject> objsToSpawn = new List<GameObject>();

    [Header("Spawns fijos de cada objeto")]
    [SerializeField] private Transform Obj1Spawn;
    [SerializeField] private Transform Obj2Spawn;

    // Referencias a los objetos actualmente colocados
    private GameObject currentObj1;
    private GameObject currentObj2;

    void Start()
    {
        SpawnInitialObjects();
    }

    private void SpawnInitialObjects()
    {
        // Spawnear objeto 1 si está vacío
        if (currentObj1 == null)
        {
            currentObj1 = Instantiate(objsToSpawn[0], Obj1Spawn.position, Obj1Spawn.rotation);
        }

        // Spawnear objeto 2 si está vacío
        if (currentObj2 == null && objsToSpawn.Count > 1)
        {
            currentObj2 = Instantiate(objsToSpawn[1], Obj2Spawn.position, Obj2Spawn.rotation);
        }
    }

    private void Update()
    {
        // Si desapareció un objeto (se lo llevó el jugador), respawnearlo
        if (currentObj1 == null)
        {
            currentObj1 = Instantiate(objsToSpawn[0], Obj1Spawn.position, Obj1Spawn.rotation);
        }

        if (currentObj2 == null)
        {
            currentObj2 = Instantiate(objsToSpawn[1], Obj2Spawn.position, Obj2Spawn.rotation);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Detecta si un objeto salió del estante
        if (other.gameObject == currentObj1)
        {
            currentObj1 = null;
        }

        if (other.gameObject == currentObj2)
        {
            currentObj2 = null;
        }
    }
}
