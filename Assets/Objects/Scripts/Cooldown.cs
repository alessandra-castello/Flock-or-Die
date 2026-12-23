using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Cooldown : MonoBehaviour {
    internal Image cooldownSprite;
    [SerializeField] internal Image cooldownFill;
    [SerializeField] internal float consumeDuration;
    [SerializeField] internal float rechargeDuration;
    [SerializeField] internal float strength;
    internal AudioSource cooldownSound;
    [SerializeField] internal string skillName;

    private void Start() {
        cooldownSprite = GetComponent<Image>();
        cooldownSound = GetComponent<AudioSource>();
    }
        
    internal void updateCooldown(float updatedFill) {
        cooldownFill.fillAmount = Mathf.Clamp(updatedFill, 0f, 1f);
    }
}