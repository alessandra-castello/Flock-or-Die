using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour {
    private Camera cam;
    private float fov;
    private const float tiltAngle = 60f;
    private const float minHeight = 90f;
    private float triBase;
    [SerializeField] private Leader[] leaders = new Leader[2];
    internal Vector3 avgCenter;
    private AudioSource hoveringSound;
    private const float minVolumeDist = 2.5f;
    private const float minVolume = 0.05f;
    private const float maxVolume = 0.2f;
    private const float lowerVolumeRate = 40f;
    private Vector3 viewDir;

    private void Start() {
        cam = GetComponent<Camera>();
        fov = cam.fieldOfView;
        transform.rotation = Quaternion.Euler(tiltAngle, 0f, 0f);
        AudioSource[] audios = GetComponents<AudioSource>();
        viewDir = transform.forward.normalized;
        hoveringSound = audios[0];
        hoveringSound.loop = true;
        if(PlayerPrefs.HasKey("musicOff")) if(PlayerPrefs.GetInt("musicOff") == 1) audios[1].mute = true;
    }

    private void Update() {
        if(leaders[0].movementInput.sqrMagnitude > 0f || leaders[1].movementInput.sqrMagnitude > 0f) playHoveringSound();
        else stopHoveringSound();
        Vector3 p0 = leaders[0].transform.position;
        Vector3 p1 = leaders[1].transform.position;
        focusOn(p0, p1);
    }

    private void focusOn(Vector3 p0, Vector3 p1) {
        avgCenter = (p0 + p1) / 2;
        Vector3 diag = p0 - p1;
        diag.y = 0;
        diag.x /= cam.aspect;
        triBase = diag.magnitude;
        triBase = triBase / 2 + 2f; 
        float triHeight = triBase / Mathf.Tan(fov / 2 * Mathf.Deg2Rad);
        triHeight = Mathf.Max(triHeight, minHeight);
        Vector3 viewDirVec = viewDir;
        viewDirVec *= triHeight;
        transform.position = new Vector3(avgCenter.x - viewDirVec.x, avgCenter.y - viewDirVec.y, avgCenter.z - viewDirVec.z);
    }

    internal void playHoveringSound() {
        updateHoverVolume();
        if(!hoveringSound.isPlaying) hoveringSound.Play();
    }

    internal void stopHoveringSound() {
        hoveringSound.Stop(); 
    }

    private void updateHoverVolume() {
        float leadersDist = (leaders[0].transform.position - leaders[1].transform.position).magnitude;
        float pastMinFactor = Mathf.Max(0f, leadersDist - minVolumeDist);
        float volumeFactor = lowerVolumeRate / (lowerVolumeRate + pastMinFactor);
        float volume = maxVolume * volumeFactor;
        hoveringSound.volume = Mathf.Max(minVolume, volume);
    }
}