using UnityEngine;

[CreateAssetMenu(menuName = "Flock/Rule/Cohesion")]
public class Cohesion : FlockingRule {
    private Vector3 currentVelocity;

    internal override Vector3 calculateForce(Boid boid) {
        if(boid.Context.Count == 0) return Vector3.zero;
        Vector3 cohesionForce = Vector3.zero;
        foreach(Transform item in boid.Context) cohesionForce += item.position;
        float divFactor = boid.Context.Count;
        cohesionForce /= divFactor;
        cohesionForce -= boid.transform.position;
        return cohesionForce;
    }
}