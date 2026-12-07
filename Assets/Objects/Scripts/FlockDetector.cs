using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlockDetector : MonoBehaviour {
    private FlockMember parent;

    private void Awake() {
        parent = GetComponentInParent<FlockMember>();
    }

    private void OnTriggerEnter(Collider c) {
        parent.Context.Add(c.transform);
    }

    private void OnTriggerExit(Collider c) {
        parent.Context.Remove(c.transform);
    }
}
