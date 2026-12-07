using System.Collections.Generic;
using UnityEngine;

public class Flock : MonoBehaviour {
    [SerializeField] internal Leader leader;
    [SerializeField] private Boid boidPrefab;
    private List<Boid> boids = new List<Boid>();
    [SerializeField] private FlockingRule rule;
    [SerializeField] internal int flockSize = 250;
    private const float boidDensity = 0.08f;
    [SerializeField] internal Vector3 center;
    [SerializeField] internal float squareBoidSepDist;
    internal float SquareBoidSepDist { get { return squareBoidSepDist; } }
    internal float squareLeaderSepDist;
    internal float SquareLeaderSepDist { get { return squareLeaderSepDist; } }
    [SerializeField] internal float separationBuffer = 0.2f;
    internal float SeparationBuffer { get { return separationBuffer; } }
    internal float boidRadius;
    internal float BoidRadius { get { return boidRadius; } }
    [SerializeField] internal float neighborRadius = 1.3f;
    internal float NeighborRadius { get { return neighborRadius; } }
    [SerializeField] internal bool isPoweredUp = false;
    [SerializeField] internal Terrain currTerrain;  
    [SerializeField] private float hoverFactor = 0.8f;
    [SerializeField] private float targetHeight = 8f;

    private void Start() {
        currTerrain = leader.currTerrain;
        if(!currTerrain) currTerrain = leader.terrainPrefab;
        Transform meshBody = boidPrefab.transform.GetChild(0);
        float meshRadius = meshBody.GetComponent<MeshFilter>().sharedMesh.bounds.extents.magnitude;
        Vector3 boidScaleVec = meshBody.localScale;
        Vector3 leaderScaleVec = leader.transform.GetChild(0).localScale;
        boidRadius = meshRadius * Mathf.Max(boidScaleVec.x, boidScaleVec.y, boidScaleVec.z);
        float boidSepRad = boidRadius + separationBuffer;
        float boidSepDist = boidSepRad * 2f;
        squareBoidSepDist = boidSepDist * boidSepDist;
        float leaderSepRad = meshRadius * Mathf.Max(leaderScaleVec.x, leaderScaleVec.y, leaderScaleVec.z) + separationBuffer;
        float leaderSepDist = leaderSepRad + boidSepRad;
        squareLeaderSepDist = leaderSepDist * leaderSepDist;
        neighborRadius = Mathf.Max(neighborRadius, boidSepRad);
        for(int i = 0; i < flockSize; i++) {
            Vector2 spawnOffset = Random.insideUnitCircle * flockSize * boidDensity;
            Boid newBoid = Instantiate(
                boidPrefab,
                new Vector3(leader.transform.position.x + spawnOffset.x, currTerrain.transform.position.y + targetHeight, leader.transform.position.z + spawnOffset.y),
                Quaternion.Euler(Vector3.up * Random.Range(0f, 360f)),
                transform
            );
            newBoid.name = "boid#" + i;
            newBoid.flock = this;
            newBoid.flockDetectorCol.radius = neighborRadius;
            boids.Add(newBoid);
        }
    }

    private void FixedUpdate() {
        currTerrain = leader.currTerrain;
        center = Vector3.zero;
        foreach(Boid boid in boids) {   
            Rigidbody body = boid.body;
            Vector3 force = rule.calculateForce(boid);
            force *= body.mass;
            body.AddForce(force);
            applyHover(body);
            center += boid.transform.position;
        }
        center /= boids.Count;
    }

    private void applyHover(Rigidbody body) {
        Vector3 pos = body.position;
        Vector3 gravityForce = Physics.gravity * body.mass;
        Vector3 antiGravity = -gravityForce;
        float terrainHeight = currTerrain.SampleHeight(pos) + currTerrain.transform.position.y;
        float dist =  pos.y - (targetHeight + terrainHeight);
        float antiGravityFactor = -dist * hoverFactor;
        body.AddForceAtPosition(antiGravity * antiGravityFactor, body.position);
    }

    internal Vector3 alignDir() {
        return dir2D(leader.body.linearVelocity + (leader.transform.forward * 1f));
    }
    
    internal Vector3 dir2D(Vector3 v) {
        v.y = 0f;
        return v.normalized; 
    }

    internal void alignBoids(float strength) {
        Vector3 forceDir = alignDir();
        foreach(Boid boid in boids) {   
            Rigidbody body = boid.body;
            body.AddForce(
                forceDir * strength * body.mass, 
                ForceMode.Impulse  //force is already multiplied by dt
            );
        }
    }

    internal void cohereBoids(float strength) {
        foreach(Boid boid in boids) {   
            Rigidbody body = boid.body;
            Vector3 leaderToBoid = body.position - leader.transform.position;
            leaderToBoid.y = 0f;
            body.AddForce(
                -leaderToBoid * strength * body.mass, 
                ForceMode.Impulse
            );
        }
    }

    internal void separateBoids(float strength) {
        foreach(Boid boid in boids) {  
            Rigidbody body = boid.body;
            Vector3 leaderToBoid = dir2D(body.position - leader.transform.position);
            body.AddForce(
                leaderToBoid * strength * body.mass, 
                ForceMode.Impulse
            );
        }
    }
}