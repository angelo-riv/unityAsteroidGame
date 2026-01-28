using UnityEngine;

public class Asteroid : MonoBehaviour
{
    Rigidbody2D rb;
    [HideInInspector] public int pointsValue; //creates public value that is hidden from inspector
    float defaultScale;

    private void Awake() { 
        rb = GetComponent<Rigidbody2D>();
        defaultScale = transform.localScale.x;
    }

    private void OnEnable() {
        transform.localScale = transform.localScale * Random.Range(0.5f, 1.5f);
        pointsValue = Mathf.RoundToInt(100 * transform.localScale.x);

        transform.position = Random.insideUnitCircle.normalized * 50; //moves it outside viewport so infinite bounds moves it
        rb.AddForce(Random.insideUnitCircle, ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-10,10));
    }

    private void OnDisable() {
        transform.localScale = Vector3.one * defaultScale; //Vector3.one == Vector3(1, 1, 1) --> short form
    }
}
