using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public abstract class FlockMember : MonoBehaviour {
    [SerializeField] internal Flock flock;
    internal Rigidbody body;
    internal SphereCollider flockDetectorCol;
    internal HashSet<Transform> context = new HashSet<Transform>();
    internal HashSet<Transform> Context { get { return context; } }

    protected virtual void Awake() {
        body = GetComponent<Rigidbody>();
        FlockDetector flockDetector = GetComponentInChildren<FlockDetector>();
        flockDetectorCol = flockDetector.GetComponent<SphereCollider>();
    }
}