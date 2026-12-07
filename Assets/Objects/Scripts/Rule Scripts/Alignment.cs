using UnityEngine;

[CreateAssetMenu(menuName = "Flock/Rule/Alignment")]
public class Alignment : FlockingRule {
    internal override Vector3 calculateForce(Boid boid) {
        if(boid.Context.Count == 0) return boid.transform.forward;
        Vector3 alignmentForce = Vector3.zero;
        foreach(Transform item in boid.Context) alignmentForce += item.transform.forward; //equivalent to body.linearVelocity because of FixedUpdate() of boids (and transform.forward is unitary)
        float divFactor = boid.Context.Count;
        alignmentForce /= divFactor;
        return alignmentForce;
    }
}
