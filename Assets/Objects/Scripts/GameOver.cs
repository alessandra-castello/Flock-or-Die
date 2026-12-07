using TMPro;
using UnityEngine;

public class GameOver : MonoBehaviour {
    [SerializeField] private Leader[] leaders = new Leader[2];
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TMP_Text winnerText;

    internal void gameOver(int loser) {
        foreach(Leader leader in leaders) leader.gameOver = true; 
        gameOverUI.transform.gameObject.SetActive(true);
        winnerText.text = "Winner Is " + (loser == 0 ? "P2" : "P1") + "!";    
    }
}