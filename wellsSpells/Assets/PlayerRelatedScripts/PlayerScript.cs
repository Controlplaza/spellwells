using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{

    [SerializeField] private int playerspeed;
    private float ManaAmount;
    public Rigidbody PlayRB;
    [SerializeField] private int JumpForce;
    Keyboard Player_keyboard = Keyboard.current;
    bool isGrounded = true;
    bool isFacingRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
    }

    public void PlayerMovement()
    {
          Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        float direction = 0f;
        if (keyboard.dKey.isPressed) direction -= 1f; // your "right" is world back (-Z)
        if (keyboard.aKey.isPressed) direction += 1f; // your "left" is world forward (+Z)

        // Move, keeping the current falling/jumping speed
        Vector3 velocity = PlayRB.linearVelocity;
        velocity.z = direction * playerspeed;
        PlayRB.linearVelocity = velocity;

        // Turn. With no input, keep facing the last direction
        if (direction != 0f)
        {
            PlayRB.rotation = Quaternion.LookRotation(new Vector3(0f, 0f, direction));
        }

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            PlayRB.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        // A contact pointing mostly upward means we're standing on something
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f) isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
