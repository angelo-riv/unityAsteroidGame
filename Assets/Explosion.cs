using System.Collections;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] float duration = 0.5f;
    [SerializeField] AnimationCurve curve; // tweak animation not only linearly instead of with math funcs
    [SerializeField] AudioClip explosionSFX;

    private void OnEnable() {
        StartCoroutine(ShrinkScale());
    }

    IEnumerator ShrinkScale() {
        AudioManager.instance.PlaySFX(explosionSFX, 1); //get global var
        float startScale = transform.localScale.x;
        float scale;
        float timer = 0;

        while (timer < duration) {
            float t = timer / duration;
            scale = Mathf.Lerp(startScale, 0, curve.Evaluate(t)); //basically ensures that theres a curved gradual time function rather than linear
            transform.localScale = Vector3.one * scale;
            timer += Time.deltaTime;
            yield return null; // suspends the operation until the next frame / while timer is true
        }

        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);    
    }
}
