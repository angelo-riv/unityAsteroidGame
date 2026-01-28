using System.Collections;
using UnityEngine;

public class InvincibleOnEnable : MonoBehaviour {
    [SerializeField] float duration = 3;
    [SerializeField] float flashInterval = 0.25f;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Damageable damageable;

    bool firstEnable = true; // first life

    private void OnEnable() {
        if (firstEnable) {
            firstEnable = false;
            return;
        }

        StartCoroutine(Invincible());
    }

    IEnumerator Invincible() { // if not firstEnable true
        damageable.enabled = false; //cant be damaged
        float timer = 0; //how long youre invincible for
        float interval = 0;// how long current state of sprite (flashing on and off - flashInterval)
        bool visible = false;
        while (timer < duration) {
            if (interval > flashInterval) {
                spriteRenderer.enabled = visible;
                visible = !visible;
                interval -= flashInterval;
            }

            interval += Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }

        spriteRenderer.enabled = true;
        damageable.enabled = true;
    }

    void OnDisable() {
        spriteRenderer.enabled = true;
        damageable.enabled = true;
    }
}