using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonPlayer : MonoBehaviour
{
    [SerializeField] float mouseSensitivity = 500f;

    public Transform cameraHolder;
    private float xRot = 0f;

    public float moveSpeed = 5f;
    private CharacterController controller;
    private float verticalVelocity;
    public float gravity = -9.81f;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        // mouse control for rotation
        float mouseX = Input.GetAxis("Mouse X")
            * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y")
            * mouseSensitivity * Time.deltaTime;

        transform.Rotate(0f, mouseX, 0f);

        xRot -= mouseY;

        xRot = Mathf.Clamp(xRot, -90f, 90f);

        cameraHolder.localRotation = Quaternion.Euler(xRot, 0, 0);


        // position control
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        //controller.Move(move.normalized * moveSpeed * Time.deltaTime);


        //jumping and gravity

        //keeps the player grounded while not in the air
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        
        //jumping
        if(Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(1.5f * -2f * gravity);
        }

        // apply gravity to velocity
        verticalVelocity += gravity * Time.deltaTime;
        // applied normalized movement
        Vector3 velocity = move.normalized * moveSpeed;
        // apply vertical velocity to normalized movement
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
