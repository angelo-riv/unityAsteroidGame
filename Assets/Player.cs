using UnityEngine;

public class Player : MonoBehaviour
{
    public static int totalPlayers;
    public int Number { get; private set; } //publicly readable but can only set within in script
    int lives = 3;

    Damageable damageable;

    private void Awake() {
        Number = totalPlayers;
        totalPlayers++;

        damageable = GetComponent<Damageable>(); //set damageable
    }

    private void OnCollisionEnter2D(Collision2D collision) {  // when obj collides with another
        if (collision.gameObject.CompareTag("Asteroid")) {
            if (damageable.Damage(200)) {
                lives--;
                //player dies
                GameManager.instance.ReportPlayerDeath(gameObject, Number, lives);
            }
        }
    }
}
