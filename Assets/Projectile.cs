using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] int playerNumber;
    [SerializeField] float damage = 30;
    [SerializeField] float speed = 30;
    [SerializeField] float duration = 5;

    [SerializeField] AudioClip fireClip;
    [SerializeField] AudioClip hitClip;

    Collider2D[] hitColliders = new Collider2D[5]; // check a maximum of 5 collisions

    float timer;

    void OnEnable() {
        AudioManager.instance.PlaySFX(fireClip, 1);
    }
    void Update(){
        // move
        transform.position += transform.up * speed * Time.deltaTime;

        // check if hit
        int numHit = Physics2D.OverlapBoxNonAlloc(transform.position, transform.localScale, transform.rotation.z, hitColliders); // return how many number of colliders it hits

        if (numHit > 0) {
            for (int i = 0; i < numHit; i++) {
                if (hitColliders[i].TryGetComponent(out Damageable damageable)) { // checks if damageable exists, if it does then assigns to out variable and returns true
                    if (damageable.Damage(damage)) {
                        //object was destroyed
                        if (hitColliders[i].TryGetComponent(out Asteroid asteroid)) {
                            GameManager.instance.UpdateScore(asteroid.pointsValue, playerNumber);
                        }
                    }

                    AudioManager.instance.PlaySFX(hitClip, 1);
                    gameObject.SetActive(false);
                    break;
                }
            }
        }

        // advance timer
        timer += Time.deltaTime; //how long projectile exists for


        //disable
        if (timer > duration) {
            gameObject.SetActive(false);
        }
    }

    private void OnDisable() {
        timer = 0;
    }
}
