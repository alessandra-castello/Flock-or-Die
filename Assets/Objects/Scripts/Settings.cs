using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using System.Threading.Tasks;

public class Settings : MonoBehaviour {
    private TMP_Dropdown player0Dropdown;
    private TMP_Dropdown player1Dropdown;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Image musicToggleIcon;       
    [SerializeField] private Sprite musicOn; 
    [SerializeField] private Sprite musicOff;
    private GameObject warning;
    string player0DeviceName;
    string player1DeviceName;

    void Start() {
        player0Dropdown = transform.GetChild(0).GetComponent<TMP_Dropdown>();
        player1Dropdown = transform.GetChild(1).GetComponent<TMP_Dropdown>();
        player1Dropdown.value = 1;
        warning = gameObject.transform.GetChild(2).gameObject;
        warning.SetActive(false);
        loadSettings();
    }

    private void Update() {
        if(!gameObject || !gameObject.activeSelf) return;
        isSelectionAllowed();
    }

    public void saveSettings() {
        PlayerPrefs.SetInt("Player0DeviceValue", player0Dropdown.value);
        PlayerPrefs.SetInt("Player1DeviceValue", player1Dropdown.value);
        PlayerPrefs.SetString("Player0DeviceName", player0DeviceName);
        PlayerPrefs.SetString("Player1DeviceName", player1DeviceName);
        PlayerPrefs.Save();
        transform.parent.GetComponent<Menu>().closeSettings();
    }
    
    public void toggleSwitch() {
        bool isOff = musicToggle.isOn;
        musicToggleIcon.sprite = isOff ? musicOff : musicOn;
        transform.parent.GetComponent<Menu>().GetComponent<AudioSource>().mute = isOff;
        PlayerPrefs.SetInt("musicOff", isOff ? 1 : 0);
    }

    private void loadSettings() {
        int player0Device = PlayerPrefs.GetInt("Player0DeviceValue");
        int player1Device = PlayerPrefs.GetInt("Player1DeviceValue");
        if(PlayerPrefs.HasKey("Player0DeviceValue")) player0Dropdown.value = player0Device;
        if(PlayerPrefs.HasKey("Player1DeviceValue")) player1Dropdown.value = player1Device;
        if(PlayerPrefs.HasKey("musicOff")) musicToggle.isOn = PlayerPrefs.GetInt("musicOff") == 1 ? true : false;
    }

    public void isSelectionAllowed() {
        string player0SelectedName = player0Dropdown.options[player0Dropdown.value].text;
        string player1SelectedName = player1Dropdown.options[player1Dropdown.value].text;
        if(player0SelectedName == player1SelectedName && player0SelectedName != "Gamepad") {
            if(player0DeviceName != player0SelectedName) player1Dropdown.value = 1 - player0Dropdown.value;
            else if(player1DeviceName != player1SelectedName) player0Dropdown.value = 1 - player1Dropdown.value;
        }
        player0DeviceName = player0SelectedName;
        player1DeviceName = player1SelectedName;
        int gamepadsSelected = 0;
        if(player0SelectedName == "Gamepad") gamepadsSelected++;
        if(player1SelectedName == "Gamepad") gamepadsSelected++;
        if(Gamepad.all.Count < gamepadsSelected) {
            warning.transform.GetChild(0).GetComponent<TMP_Text>().text = "CONNECT ENOUGH GAMEPADS TO PLAY";
            warning.SetActive(true);
        } else {
            warning.SetActive(false);
        }
    }
}