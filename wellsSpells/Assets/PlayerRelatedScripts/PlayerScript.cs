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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player_keyboard.spaceKey.isPressed && isGrounded)
        {
            PlayRB.AddForce(Vector3.up * JumpForce);
            Debug.Log("Jump");
            isGrounded = false;
        }
        isGrounded =  true;

        if (Player_keyboard.dKey.isPressed)
        {
            transform.Translate(Vector3.back * playerspeed * Time.deltaTime);
        }

        if (Player_keyboard.aKey.isPressed)
        {
            transform.Translate(Vector3.forward * playerspeed * Time.deltaTime);
        }
    }
}
