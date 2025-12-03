using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] private GameObject clientPrefab;
    [SerializeField] private float spawnTime = 3f;   // Tiempo editable en el inspector
    [SerializeField] private bool autoSpawn = true;  // Por si quieres apagar el spawn
    [SerializeField] private Transform Target1;
    [SerializeField] private Transform Target2;
    [SerializeField] private Transform End;
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        if (autoSpawn)
        {
            StartCoroutine(SpawnClients());
        }
    }

    private IEnumerator SpawnClients()
    {
        while (true && !gameManager.GameOver)
        {
            GameObject newClient = Instantiate(clientPrefab, transform.position, transform.rotation);

            // Obtener el componente Client y pasar targets
            Client c = newClient.GetComponent<Client>();
            c.InitializeTargets(Target1, Target2, End);

            yield return new WaitForSeconds(spawnTime);
        }
    }

}
