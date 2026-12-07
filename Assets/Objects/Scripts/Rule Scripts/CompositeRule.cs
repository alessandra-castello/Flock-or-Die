using UnityEngine;

[CreateAssetMenu(menuName = "Flock/Rule/Composite")]
public class CompositeRule : FlockingRule {
    public FlockingRule[] rules;
    public float[] strengths;

    internal override Vector3 calculateForce(Boid boid) {
        if(strengths.Length != rules.Length) return Vector3.zero;
        Vector3 force = Vector3.zero;
        for(int i = 0; i < rules.Length; i++) force += rules[i].calculateForce(boid) * strengths[i];;
        return force;
    }
}