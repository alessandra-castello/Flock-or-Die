using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class Menu : MonoBehaviour {
    [SerializeField] private GameObject[] mainButtons;
    [SerializeField] private GameObject tutorialScreen;
    [SerializeField] private GameObject settingsScreen;
    [SerializeField] private GameObject aboutScreen;

    private void Awake() {
        tutorialScreen.SetActive(false);
        aboutScreen.SetActive(false);
        settingsScreen.SetActive(false);
        if(PlayerPrefs.HasKey("musicOff")) if(PlayerPrefs.GetInt("musicOff") == 1) GetComponent<AudioSource>().mute = true;
    }

    private void Update() {
        if(!gameObject || !gameObject.activeSelf) return;
        if(EventSystem.current.currentSelectedGameObject != null) return;
        foreach(Gamepad pad in Gamepad.all) {
            if(pad.leftStick.ReadValue() != Vector2.zero) {
                getButtonToSelect();
                break;
            }
        }
    }
    private void getButtonToSelect() {
        GameObject activeScreen = tutorialScreen.activeSelf ? tutorialScreen 
                                  : settingsScreen.activeSelf ? settingsScreen 
                                  : aboutScreen.activeSelf ? aboutScreen 
                                  : null;
        if(activeScreen) EventSystem.current.SetSelectedGameObject(activeScreen.transform.GetChild(0).gameObject);
        else EventSystem.current.SetSelectedGameObject(mainButtons[0]);
    }

    internal void setMenuButtons(bool active) {
        EventSystem.current.SetSelectedGameObject(null);
        foreach(GameObject button in mainButtons) button.SetActive(active);
    }

    public void playGame() {
        SceneManager.LoadScene("GameScene");
    }

    public void openTutorial() {
        setMenuButtons(false);
        tutorialScreen.SetActive(true);
    }

    public void closeTutorial() {
        tutorialScreen.SetActive(false);
        setMenuButtons(true);
    }

    public void openSettings() {
        setMenuButtons(false);
        settingsScreen.SetActive(true);
    }

    public void closeSettings() {
        settingsScreen.SetActive(false);
        setMenuButtons(true);
    }

    public void openAbout() {
        setMenuButtons(false);
        aboutScreen.SetActive(true);
    }

    public void closeAbout() {
        aboutScreen.SetActive(false);
        setMenuButtons(true);
    }

    public void quitGame() {
        Application.Quit();
    }
}