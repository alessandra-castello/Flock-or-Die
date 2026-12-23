using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tracker : MonoBehaviour {
    [SerializeField] private Camera cam;
    [SerializeField] private Flock trackedFlock;
    private Image trackerImage;
    private GameObject trackerCircle;
    private Image trackerCircleImage;

    void Start() {
        trackerImage = GetComponent<Image>();
        trackerCircle = transform.GetChild(0).gameObject;
        trackerCircleImage = trackerCircle.GetComponent<Image>();
    }

    void LateUpdate() {
        Vector3 trackedWPos = trackedFlock.center;
        Vector3 trackerScreenPos = cam.WorldToScreenPoint(trackedWPos);
        if(trackerScreenPos.z < 0f) {
            trackerScreenPos.x = -trackerScreenPos.x;
            trackerScreenPos.y = -trackerScreenPos.y;
        }
        Vector3 trackedScreenPos = trackerScreenPos;
        bool isInsideX = false;
        bool isInsideY = false;
        if(trackedScreenPos.x > cam.pixelWidth) trackedScreenPos.x = cam.pixelWidth;
        else if(trackedScreenPos.x < 0f) trackedScreenPos.x = 0f;
        else isInsideX = true;
        if(trackedScreenPos.y > cam.pixelHeight) trackedScreenPos.y = cam.pixelHeight;
        else if(trackedScreenPos.y < 0f) trackedScreenPos.y = 0f;
        else isInsideY = true;
        if(isInsideX && isInsideY && trackerScreenPos.z > 0f) {
            trackerImage.enabled = false;
            trackerCircleImage.enabled = false;
        }
        else {
            trackerImage.enabled = true;
            trackerCircleImage.enabled = true;
        }
        Vector3 dir = trackedScreenPos - trackerScreenPos;
        float angle = (Mathf.Rad2Deg * Mathf.Atan2(dir.y, dir.x)) + 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        trackerCircle.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        trackedScreenPos.z = 0f;
        transform.position = trackedScreenPos;
    }
}
