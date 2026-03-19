using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class PlayerSpawner : SimulationBehaviour, IPlayerJoined
{
    [Header("Player Prefab")]
    public NetworkPrefabRef playerPrefab;

    [Header("Spawn Points")]
    public List<Transform> spawnPoints = new List<Transform>();

    public void PlayerJoined(PlayerRef player)
    {
        // Chỉ host/shared authority mới spawn
        if (Runner.IsServer || Runner.IsSharedModeMasterClient)
        {
            SpawnPlayer(player);
        }
    }

    void SpawnPlayer(PlayerRef player)
    {
        if (spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points set!");
            return;
        }

        // Random vị trí
        int randomIndex = Random.Range(0, spawnPoints.Count);
        Transform spawnPoint = spawnPoints[randomIndex];

        // Spawn player
        Runner.Spawn(
            playerPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            player
        );
    }
}