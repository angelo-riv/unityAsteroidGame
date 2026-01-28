using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    Rigidbody2D rb; //reference to rigid body
    [SerializeField] SpriteRenderer fireSprite;

    [SerializeField] float moveSpeed = 5; // serialized because we want to change these in inspector
    [SerializeField] float turnSpeed = 3;

    float moveAxis;
    float turnAxis;

    private void Awake() { //called once before start()
        rb = GetComponent<Rigidbody2D>(); //gets component reference of rigidbody
    }

    void OnMove(InputValue value) { //InputValue = unity input type that represents the value of an input action when triggered
        moveAxis = value.Get<float>() * moveSpeed; //get float gets value / returns value as a float (DOES NOT CAST)
        if (fireSprite) {
            fireSprite.color = new Color(fireSprite.color.r, fireSprite.color.g, fireSprite.color.b, value.Get<float>());
        }
    }

    void OnTurn(InputValue value) {
        turnAxis = value.Get<float>() * turnSpeed;
    }

    //fixed update runs on fixed time steps
    //update runs on computer specs so better computers will have diff update function returns than fixed update
    private void FixedUpdate() {
        rb.AddForce(transform.up * moveAxis); //apply move and turnAxis to rigid body
        rb.AddTorque(turnAxis);
    }

    private void OnDisable() { // when player dies
        moveAxis = 0;
        turnAxis = 0;
        rb.linearVelocity = Vector2.zero;
        if (fireSprite) {
            fireSprite.color = new Color(fireSprite.color.r, fireSprite.color.g, fireSprite.color.b, 0);
        }
    }
}
