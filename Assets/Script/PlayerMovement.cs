using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float movementSpeed = 1f;
    public float jumpHeight;
    public float rotationSpeed;
    private float movementX;
    private float movementY;
    public Animation anim;
    public string jumpTrigger = "Jump";
    public string slideTrigger = "Roll";
    public string dieTrigger = "Die";
    public string groundedBool = "Grounded";
    Rigidbody rb;
    int pos = 3;


    public Transform leftPos;
    public Transform rightPos;
    public Transform middlePos;

    InputAction moveAction;
    InputAction jumpAction;
    
    public GameObject groundPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        

        //initialise the actions
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");


    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

   

    private void Update()
    {
        Move();
        print("move=" + moveAction.ReadValue<Vector2>());
        jump();
        print("jump=" + jumpAction.ReadValue<Vector2>());
    }

    private void Move()
    {
        float xInput = moveAction.ReadValue<Vector2>().x;


        if (Keyboard.current.aKey.wasPressedThisFrame)
        {

            if (pos < 2)
            {
                pos++;

            }
        }
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if ( pos > 0)
            {
                pos--;
            }
                
        }
        
        rb.transform.position = new Vector3(leftPos.position.x, transform.position.y, transform.position.z);
        if (pos == 0)
        {
            rb.transform.position = new Vector3(rightPos.position.x, transform.position.y, transform.position.z);
        }
        if (pos == 1)
        {
            rb.transform.position = new Vector3(middlePos.position.x, transform.position.y, transform.position.z);
        }
        if (pos == 2)                            
        {
            rb.transform.position = new Vector3(leftPos.position.x, transform.position.y, transform.position.z);
        }
        

        print("input=" + xInput);
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y,2);

      
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Spawn"))
        {
            Instantiate(groundPrefab, new Vector3(62.8f, 0, 67.4f), Quaternion.identity);

        }
        if (other.gameObject.CompareTag("Spawn"))
        {
            Instantiate(groundPrefab, new Vector3(62.8f, 0, 67.4f), Quaternion.identity);

        }
    }

    void jump()
    {
        if (jumpAction.IsPressed())
        {

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 10, rb.linearVelocity.z);
        }


        //  if (Keyboard.current..wasPressedThisFrame)

        
        
    }   
}
