using UnityEngine;

public abstract class FlockingRule : ScriptableObject {
    internal abstract Vector3 calculateForce(Boid boid);
}
