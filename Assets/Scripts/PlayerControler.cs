using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControler : MonoBehaviour
{

    public Rigidbody rb;
    public float moveSpeed;

       float input;
       private void Update()
    {

        input = 0f;

        if (Keyboard.current.aKey.isPressed)
        {
             input = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
             input = 1f;
        }

        
    }

    private void FixedUpdate()
    {
        Vector3 velocity = new Vector3(input * moveSpeed, 0f, 0f);
        rb.linearVelocity = velocity;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Sheep"))
        {
            Destroy(other.gameObject);
        }
    }
}
