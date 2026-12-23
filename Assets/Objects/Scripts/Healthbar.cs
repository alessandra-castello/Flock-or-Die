using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour {
    private Image fillSprite;

    private void Start() {
        fillSprite = GetComponent<Image>();
    }

    internal void updateHealthbar(float currentHealth, float maxHealth) {
        if(!fillSprite) return;
        float halfMaxHealth = maxHealth / 2f;
        if(currentHealth <= halfMaxHealth && currentHealth > halfMaxHealth / 2) fillSprite.color = new Color32(227, 137, 0, 255);
        else if(currentHealth <= halfMaxHealth / 2) fillSprite.color = new Color32(227, 64, 0, 255);
        else fillSprite.color = new Color32(0, 227, 0, 255);
        if(currentHealth <= 0f) fillSprite.fillAmount = 0f;
        else fillSprite.fillAmount = currentHealth / maxHealth;
    }
}