using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectIndicatorHUD : MonoBehaviour {    
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject trackedObject;
    private Image trackerImage;

    void LateUpdate() {
        Vector3 trackedWPos = trackedObject.transform.position;
        trackedWPos.z += 2.4f;
        trackedWPos.y += 4f - 0.15f * Mathf.Pow(1f + Mathf.Sin(Time.time * 8f) * 0.4f, 6) ;
        Vector3 trackerScreenPos = cam.WorldToScreenPoint(trackedWPos);
        float dist = (cam.transform.position - trackedObject.transform.position).magnitude; 
        float heightThresh = 500f;
        float newScale = Mathf.Lerp(1.75f, 1f, dist / heightThresh);
        transform.localScale = new Vector3(newScale, newScale * 2.5f, newScale);
        trackerScreenPos.x = Mathf.Round(trackerScreenPos.x);
        trackerScreenPos.y = Mathf.Round(trackerScreenPos.y);
        trackerScreenPos.z = Mathf.Round(trackerScreenPos.z);
        transform.position = trackerScreenPos;
    }
}