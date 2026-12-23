using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour {    
    internal Vector3 rotateVector;
    internal Follow followScript;
    private float velY = 0f;
    internal int terrainSize;
    private float timer;
    internal float timeToLive;
    private PowerUpSpawner spawner;
    private bool isDying = false;
    internal float heightOffset;
    internal float livingY;
    private float dyingY;
    [SerializeField] private GameObject acquireFXPrefab;

    void Start() {
        spawner = transform.parent.GetComponent<PowerUpSpawner>();
        dyingY = livingY - heightOffset;
        livingY += heightOffset;
    }

    void Update() {
        transform.Rotate(rotateVector * Time.deltaTime, Space.World);
    }

    void FixedUpdate() {
        Vector3 center = followScript.avgCenter;
        Vector3 pos = transform.position;
        if(isDying) {
            if(pos.y > dyingY) velY -= Time.fixedDeltaTime * 0.1f;
            pos.y += velY;
            transform.position = pos;
            if(pos.y <= dyingY) Destroy(gameObject);
            return;
        }
        timer += Time.fixedDeltaTime;
        if(timer >= timeToLive) {
            spawner.spawnCount--;
            isDying = true;
        }
        //teleport closer to camera center (terrain is infinite)
        if(pos.x < center.x - 1.5f * terrainSize) pos.x += 3f * terrainSize;
        if(pos.x > center.x + 1.5f * terrainSize) pos.x -= 3f * terrainSize;
        if(pos.z < center.z - 1.5f * terrainSize) pos.z += 3f * terrainSize;
        if(pos.z > center.z + 1.5f * terrainSize) pos.z -= 3f * terrainSize;
        if(pos.y < livingY) velY += Time.fixedDeltaTime * 0.1f;
        else velY -= Time.fixedDeltaTime * 0.1f;
        if(pos.y < livingY - 0.5f || pos.y > livingY + 0.5f) velY *= 1f - Time.fixedDeltaTime * 2f;
        pos.y += velY;
        transform.position = pos;
    }

    private void spawnAcquireFX(Vector3 spawnDir) {
        GameObject acquireFX = Instantiate(
            acquireFXPrefab,
            transform.position,
            Quaternion.LookRotation(spawnDir.normalized)
        );
    }

    private void OnTriggerEnter(Collider c) {
        AudioSource powerUpSound;
        float p1Pitch = 1f;
        Boid boid = c.transform.parent.gameObject.GetComponent<Boid>();
        if(boid) {
            if(boid.isPoweredUp) return;
            powerUpSound = spawner.boidPowerUpSound;
            powerUpSound.pitch = p1Pitch + 0.5f * boid.flock.leader.PlayerIndex;
            boid.acquirePowerUp();
            powerUpSound.Play();
            spawnAcquireFX(boid.body.linearVelocity);
        }
        Leader leader = c.transform.parent.gameObject.GetComponent<Leader>();
        if(leader) {
            if(leader.currentHealth == leader.maxHealth) return;
            powerUpSound = spawner.leaderPowerUpSound;
            powerUpSound.pitch = p1Pitch + 0.5f * leader.PlayerIndex;
            leader.acquirePowerUp();
            powerUpSound.Play();
            spawnAcquireFX(leader.body.linearVelocity);
        }
        spawner.spawnCount--;
        Destroy(this.gameObject);
    }
}