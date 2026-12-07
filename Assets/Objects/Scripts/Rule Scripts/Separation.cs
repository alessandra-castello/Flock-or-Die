using UnityEngine;

[CreateAssetMenu(menuName = "Flock/Rule/Separation")]
public class Separation : FlockingRule {
    internal override Vector3 calculateForce(Boid boid) {
        if(boid.context.Count == 0) return Vector3.zero;
        float squareSepDist = 0f;
        Vector3 separationDir = Vector3.zero;
        Vector3 separationForce = Vector3.zero;
        float maxDanger = 0f;
        int nSep = 0;
        Transform leaderTransform = boid.flock.leader.transform;
        foreach(Transform neighbourTransform in boid.context) {
            squareSepDist = neighbourTransform != leaderTransform ? 
                            boid.isPoweredUp ? boid.flock.SquareBoidSepDist + boid.PoweredUpSepBuffer : boid.flock.SquareBoidSepDist
                            : boid.flock.SquareLeaderSepDist;
            float dist = Vector3.SqrMagnitude(neighbourTransform.position - boid.transform.position);
            if(dist < squareSepDist) {
                nSep++;
                float danger = Mathf.Clamp(1f - Mathf.Sqrt(dist / squareSepDist), 0f, 1f); 
                if(maxDanger < danger) maxDanger = danger;
                separationDir += (boid.transform.position - neighbourTransform.position).normalized;
            }
        }
        if(nSep > 0) separationForce = separationDir / nSep  * maxDanger;
        return separationForce;
    }
}