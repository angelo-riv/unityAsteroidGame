using UnityEngine;

public class Damageable : MonoBehaviour
{
    float hp;

    private void OnEnable() {
        hp = 100;
    }

    public bool Damage(float dmg) {
        if (!isActiveAndEnabled) { // if script is not turned on nothing happens (for things that are not damageable or cant be destroyed)
            return false;
        }

        hp -= dmg;

        if (hp < 0) {
            // note transform is what every single GameObject has describing location, rotation, and how big it is
            GameObject explosion = GameManager.instance.explosionPool.GetObject();
            explosion.transform.position = transform.position; //moves explosion to object pos
            explosion.transform.localScale = transform.localScale; //match explosion size to obj size
            explosion.SetActive(true); //turns explosion on, triggers onEnable()
            gameObject.SetActive(false); //remove object from gameplay and returns to pool
            return true; // returns true if died
        }

        return false; 
    }
}
