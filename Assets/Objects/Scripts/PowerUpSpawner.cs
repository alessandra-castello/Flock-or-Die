using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour {    
    [SerializeField] private PowerUp powerUpPrefab;
    [SerializeField] internal TerrainInstantiator terrainInstantiator;
    private float timer;
    [SerializeField] internal int spawnCount = 0;
    [SerializeField] private float spawnRate = 0.2f;
    [SerializeField] internal float heightOffset = 6.5f;
    [SerializeField] private int initialSpawns = 700;
    [SerializeField] private float maxTimeToLive = 30f;
    private float timeToLive;
    internal AudioSource boidPowerUpSound;
    internal AudioSource leaderPowerUpSound;

    void Start() {
        spawnRate = maxTimeToLive / initialSpawns;
        for(int i = 0; i < initialSpawns; i++) {
            timeToLive = Random.Range(6f, maxTimeToLive);
            createPowerUp();
        }
        timeToLive = maxTimeToLive;
        AudioSource[] powerUpSounds = GetComponents<AudioSource>();
        boidPowerUpSound = powerUpSounds[0];
        leaderPowerUpSound = powerUpSounds[1];
    }

    void FixedUpdate() {
        timer += Time.fixedDeltaTime;
        if(timer >= spawnRate) {
            timer -= spawnRate;
            if(spawnCount < initialSpawns) createPowerUp();
        }
    }

    private void createPowerUp() {
        Vector3 center = terrainInstantiator.followScript.avgCenter;
        float terrainSize = (float)terrainInstantiator.terrainSize;
        float terrainCenterX = Mathf.Round(center.x / terrainSize) * terrainSize;
        float terrainCenterZ = Mathf.Round(center.z / terrainSize) * terrainSize;
        float offsetX = Mathf.Abs(center.x - terrainCenterX);
        float offsetZ = Mathf.Abs(center.z - terrainCenterZ);
        float rangeX = 450f - offsetX;
        float rangeZ = 450f - offsetZ;
        float posX = Random.Range(center.x - rangeX, center.x + rangeX);
        float posZ = Random.Range(center.z - rangeZ, center.z + rangeZ);
        Vector3 spawnPos = new Vector3(posX, 0f, posZ);
        Terrain spawnTerrain = terrainInstantiator.terrainPrefabCopy;
        float terrainHeight = spawnTerrain.SampleHeight(spawnPos) + spawnTerrain.transform.position.y;
        spawnPos.y = terrainHeight - 2f;
        PowerUp newPowerUp = Instantiate(
            powerUpPrefab,
            spawnPos,
            Quaternion.Euler(45f, 0f, 45f),
            transform
        );
        newPowerUp.livingY = terrainHeight;
        newPowerUp.heightOffset = heightOffset;
        newPowerUp.followScript = terrainInstantiator.followScript;
        newPowerUp.terrainSize = terrainInstantiator.terrainSize;
        newPowerUp.timeToLive = timeToLive;
        Vector3 rotateVector = Vector3.zero;
        float rotateFactor = 60f;
        rotateVector[Random.Range(0, 3)] = rotateFactor;
        newPowerUp.rotateVector = rotateVector;
        spawnCount++;
    }
}




