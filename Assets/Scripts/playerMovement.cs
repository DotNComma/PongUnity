using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class playerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private InputAction movementAction;
    private Vector2 moveValue;

    public float moveSpeed = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movementAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    private void Update()
    { 
        moveValue = movementAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveValue * moveSpeed;
    }
}
