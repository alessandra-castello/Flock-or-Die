using UnityEngine;
using UnityEngine.InputSystem; //

public class BattlefieldBounds : MonoBehaviour {
    [SerializeField] private Follow followScript;
    
    void FixedUpdate() {
        Vector3 avgCenter = followScript.avgCenter;
        transform.position = new Vector3(avgCenter.x, 0f, avgCenter.z);
    }
}