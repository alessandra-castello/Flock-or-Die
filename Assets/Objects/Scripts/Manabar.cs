using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Manabar : MonoBehaviour {
    private Image fillSprite;

    private void Start() {
        fillSprite = GetComponent<Image>();
    }

    internal void updateManabar(float newCurrentMana) {
        if(!fillSprite) return;
        newCurrentMana = Mathf.Clamp(newCurrentMana, 0f, 1f);
        fillSprite.fillAmount = newCurrentMana;
    }
}