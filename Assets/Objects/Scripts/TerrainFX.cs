using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainFX : MonoBehaviour {
    [SerializeField] private GameObject puffFXPrefab;

    private void OnCollisionEnter(Collision collision) {   
        GameObject puffFX = Instantiate(
            puffFXPrefab,
            collision.contacts[0].point,
            Quaternion.identity,
            transform
        );
    }
}
