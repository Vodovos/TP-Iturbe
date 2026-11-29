using System.Collections.Generic;
using UnityEngine;

public class ItemSpawnerManager : MonoBehaviour
{
    [Header("Configuración General")]
    [SerializeField] private int minThreshold = 3;
    [SerializeField] private int maxItems = 5;

    [Header("Munición (Cubos)")]
    [SerializeField] private GameObject ammoPrefab;
    [SerializeField] private Transform[] ammoSpawnPoints;

    [Header("Monedas (Esferas)")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private Transform[] coinSpawnPoints;

    void Update()
    {
        CheckAndRespawnAmmo();
        CheckAndRespawnCoins();
    }

    void CheckAndRespawnAmmo()
    {
        if (ammoPrefab == null || ammoSpawnPoints == null || ammoSpawnPoints.Length == 0) return;

        AmmoItem[] activeAmmo = FindObjectsByType<AmmoItem>(FindObjectsSortMode.None);

        if (activeAmmo.Length < minThreshold)
        {
            int toSpawn = maxItems - activeAmmo.Length;
            SpawnItems(ammoPrefab, ammoSpawnPoints, toSpawn);
        }
    }

    void CheckAndRespawnCoins()
    {
        if (coinPrefab == null || coinSpawnPoints == null || coinSpawnPoints.Length == 0) return;

        CoinItem[] activeCoins = FindObjectsByType<CoinItem>(FindObjectsSortMode.None);

        if (activeCoins.Length < minThreshold)
        {
            int toSpawn = maxItems - activeCoins.Length;
            SpawnItems(coinPrefab, coinSpawnPoints, toSpawn);
        }
    }

    void SpawnItems(GameObject prefab, Transform[] spawnPoints, int count)
    {
        // Buscar puntos de spawn que no tengan ya un ítem encima
        List<Transform> freePoints = new List<Transform>();
        foreach (Transform point in spawnPoints)
        {
            if (point == null) continue;

            Collider[] overlaps = Physics.OverlapSphere(point.position, 0.5f);
            bool occupied = false;
            foreach (Collider col in overlaps)
            {
                if (col.GetComponent<AmmoItem>() != null || col.GetComponent<CoinItem>() != null)
                {
                    occupied = true;
                    break;
                }
            }

            if (!occupied)
            {
                freePoints.Add(point);
            }
        }

        for (int i = 0; i < count; i++)
        {
            if (freePoints.Count > 0)
            {
                int randomIndex = Random.Range(0, freePoints.Count);
                Instantiate(prefab, freePoints[randomIndex].position, Quaternion.identity);
                freePoints.RemoveAt(randomIndex);
            }
            else
            {
                // Si todos los puntos están ocupados, usar uno aleatorio
                Transform fallbackPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                if (fallbackPoint != null)
                {
                    Instantiate(prefab, fallbackPoint.position, Quaternion.identity);
                }
            }
        }
    }
}