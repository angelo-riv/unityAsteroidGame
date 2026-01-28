using UnityEngine;
using UnityEngine.UI; // for ui in unity

public class PlayerUI : MonoBehaviour
{
    [SerializeField] Text livesDisplay;
    [SerializeField] Text scoreDisplay;

    public void SetPlayerColor(Color playerColor) { 
        livesDisplay.color = playerColor;
        scoreDisplay.color = playerColor;
    }

    public void UpdateLives(int lives) {
        switch (lives) {  //measures one thing and multiple outcomes
            case 3:
                livesDisplay.text = "^ ^ ^";
                break;
            case 2:
                livesDisplay.text = "^ ^";
                break;
            case 1:
                livesDisplay.text = "^";
                break;
            default:
                livesDisplay.text = "";
                break;
        }
    }

    public void UpdateScore(int score) {
        scoreDisplay.text = string.Format("{0:000000}", score);
    }
}
