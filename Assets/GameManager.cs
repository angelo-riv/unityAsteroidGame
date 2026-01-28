using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour //must be accessible to everything and there should only be one so singleton - so everything can access it
{
    public static GameManager instance;

    public ObjectPool explosionPool; //must be public not serialized as other scripts will access 
    [SerializeField] ObjectPool[] asteroidPools;
    public ObjectPool[] projectilePools;

    [SerializeField] float reSpawnDuration = 2;

    bool gameOver;

    [SerializeField] PlayerUI[] playerUI;
    int[] scores = new int[2];

    [SerializeField] bool twoPlayerGame = true;
    [SerializeField] float positionOffset = 3;
    [SerializeField] GameObject playerObject;
    [SerializeField] Color[] playerColors;
    [SerializeField] GameObject[] winScreens;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(this);
            return;
        }

        instance = this;
    }

    IEnumerator Start() {
        //set up players
        Player.totalPlayers = 0;
        int numPlayers = twoPlayerGame ? 2 : 1;

        for (int i = 0; i < numPlayers; i++) {
            GameObject player = Instantiate(playerObject);

            if (twoPlayerGame) {
                float xOffset = (i == 0) ? -positionOffset : positionOffset;
                player.transform.position = Vector3.right * xOffset; // vector3 = 1, 0, 0
            } else {
                player.transform.position = Vector3.zero;       
            }

            player.GetComponentInChildren<SpriteRenderer>().color = playerColors[i];
            playerUI[i].SetPlayerColor(playerColors[i]); 
            playerUI[i].gameObject.SetActive(true);
        }

        // run game
        while (!gameOver) {
            SpawnAsteroid();
            yield return new WaitForSeconds(Random.Range(1, 5));
        }

        // end game
        if (twoPlayerGame) {
            int highestScore = 0;
            int winningPlayer = 0;

            for (int i = 0; i < numPlayers; i++) {
                if (scores[i] > highestScore) { 
                    highestScore = scores[i];
                    winningPlayer = i;
                }
            }

            winScreens[winningPlayer].GetComponent<UnityEngine.UI.Image>().color = playerColors[winningPlayer];
            winScreens[winningPlayer].SetActive(true);
        }

        yield return new WaitForSeconds(5);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void SpawnAsteroid() { 
        int i = Random.Range(0, asteroidPools.Length);

        GameObject newAsteroid = asteroidPools[i].GetObject();
        newAsteroid.SetActive(true);
    }

    public void ReportPlayerDeath(GameObject player, int playerNumber, int lives) {
        // update the UI
        playerUI[playerNumber].UpdateLives(lives);

        if (lives > 0) {
            StartCoroutine(ReEnablePlayer(player));
            return;
        }

        if (lives <= 0) {
            Player.totalPlayers--;

            if (Player.totalPlayers == 0) {
                gameOver = true;
            }
        }

    }

    IEnumerator ReEnablePlayer(GameObject player) { 
        yield return new WaitForSeconds(reSpawnDuration);
        player.transform.position = Vector3.zero;
        player.SetActive(true);
    }

    public void UpdateScore(int pointsToAdd, int playerNumber) {
        scores[playerNumber] += pointsToAdd;
        playerUI[playerNumber].UpdateScore(scores[playerNumber]);
    }
}
