using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    private Rigidbody rb;
    public float groundCheckDistance = 1.1f;
    public LayerMask groundLayer;
    private GravityController gravityController;

    Animator anim;

    //modelmove
    public Transform model;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gravityController = GetComponent<GravityController>();
        anim = GetComponentInChildren<Animator>(); // since Animator is on child

    }

    void Update()
    {
        Movement();

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            Vector3 gravityDir = gravityController.currentGravity.normalized;
            rb.velocity += -gravityDir * jumpForce;
        }

        if (IsGrounded() == false)
        {
            anim.SetBool("isfalling", true);
        }
        else
        {
            anim.SetBool("isfalling", false);
        }

    }
    void Movement()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.A)) moveX = -1f;
        if (Input.GetKey(KeyCode.D)) moveX = 1f;
        if (Input.GetKey(KeyCode.W)) moveZ = 1f;
        if (Input.GetKey(KeyCode.S)) moveZ = -1f;

        //  Movement relative to player rotation
        Vector3 moveDir = transform.right * moveX + transform.forward * moveZ;
        moveDir = moveDir.normalized * speed;
        Vector3 velocity = rb.velocity;

        Vector3 gravityDir = gravityController.currentGravity.normalized;
        if (gravityController.currentGravity != Vector3.zero)
        {
          
            Vector3 gravityVel = Vector3.Project(velocity, gravityDir);
            Vector3 horizontalVel = velocity - gravityVel;
            horizontalVel = moveDir;
            rb.velocity = horizontalVel + gravityVel;
            float moveSpeed = horizontalVel.magnitude;

            //model
            if (moveDir != Vector3.zero)
            {
                Vector3 surfaceDir = Vector3.ProjectOnPlane(moveDir, gravityDir);

                if (surfaceDir.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(surfaceDir, -gravityDir);

                    model.rotation = Quaternion.Slerp(model.rotation, targetRotation, 10f * Time.deltaTime);
                }
            }

            moveSpeed = Mathf.Clamp(moveSpeed, 0f, 1f);
            anim.SetFloat("movement", moveSpeed);
        }
    }

    bool IsGrounded()
    {
        if (gravityController.currentGravity == Vector3.zero) return false;
        Vector3 rayDir = gravityController.currentGravity.normalized;
        return Physics.Raycast(transform.position, rayDir, groundCheckDistance, groundLayer);
    }

    
    
    void OnDrawGizmos()
    {
        if (gravityController == null || gravityController.currentGravity == Vector3.zero) return;

        Gizmos.color = Color.red;
        Vector3 dir = gravityController.currentGravity.normalized;
        Gizmos.DrawLine(transform.position, transform.position + dir * groundCheckDistance);
    }
}
