using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class pauseMenu : MonoBehaviour {
    private PlayerInput playerInput;
    [SerializeField] private GameObject pauseMenuUI;
    private InputAction escapeAction;
    private InputAction resumeAction;
    private List<InputDevice> devicesToPair = new List<InputDevice>();

    void Start() {
        playerInput = GetComponent<PlayerInput>();
        setDevicesAndSchemes();
        escapeAction = playerInput.actions["Escape"];  
        resumeAction = playerInput.actions["Resume"];
        escapeAction.performed += isGamePaused;
        resumeAction.performed += closePauseMenu;
    }

    internal void setDevicesAndSchemes() {
        devicesToPair.Clear();
        devicesToPair.Add(Keyboard.current);
        foreach(Gamepad g in Gamepad.all) devicesToPair.Add(g);
        playerInput.SwitchCurrentControlScheme("All", devicesToPair.ToArray());
    }

    private void Update() {
        if(!pauseMenuUI || !pauseMenuUI.activeSelf) return;
        if(EventSystem.current.currentSelectedGameObject != null) return;
        foreach(Gamepad pad in Gamepad.all) {
            if(pad.leftStick.ReadValue() != Vector2.zero) {
                if(pauseMenuUI.transform.GetChild(0).gameObject.activeSelf) EventSystem.current.SetSelectedGameObject(pauseMenuUI.transform.GetChild(0).gameObject);
                else EventSystem.current.SetSelectedGameObject(pauseMenuUI.transform.GetChild(1).gameObject);
                break;
            }
        }
    }

    internal void showDeathMenu() {
        if(!pauseMenuUI) return;
        pauseMenuUI.SetActive(true);
        pauseMenuUI.transform.GetChild(0).gameObject.SetActive(false);
    }

    private void pauseGame() {
        Time.timeScale = 0f;
        pauseMenuUI.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
    }

    private void isGamePaused(InputAction.CallbackContext ctx) {
        if(!pauseMenuUI) return;
        if(!pauseMenuUI.activeSelf) pauseGame();
        else resumeGame();
    }

    private void closePauseMenu(InputAction.CallbackContext ctx) {
        if(!pauseMenuUI || !pauseMenuUI.activeSelf) return;
        resumeGame();
    }

    private void resumeGame() {
        if(!pauseMenuUI.transform.GetChild(0).gameObject.activeSelf) return;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    private void restartGame() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void loadMainMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }

    private void OnDestroy() {
        escapeAction.performed -= isGamePaused;
        resumeAction.performed -= closePauseMenu;
    }
}