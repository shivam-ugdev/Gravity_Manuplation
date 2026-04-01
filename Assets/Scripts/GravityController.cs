using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityController : MonoBehaviour
{
    private Rigidbody rb;
    public Transform arrow;
    public float gravityStrength = 15f;

    public Vector3 currentGravity = Vector3.down;   
    private Vector3 selectedGravity = Vector3.down; 

    private int currentIndex = 0;
    public float maxSpeed = 10f;

    Vector3[] lrDirections = { Vector3.up, Vector3.right, Vector3.left };
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        arrow.gameObject.SetActive(false);
    }

    void Update()
    {
        UpdateArrow();

        HandleInput();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedGravity = transform.forward;
            ShowArrow();
            currentIndex = 0;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedGravity = -transform.forward;
            ShowArrow();
            currentIndex = 0;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentIndex = (currentIndex + 1) % lrDirections.Length;
            selectedGravity = transform.TransformDirection(lrDirections[currentIndex]);
            //selectedGravity = lrDirections[currentIndex];
            ShowArrow();

        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentIndex = (currentIndex -1 + lrDirections.Length) % lrDirections.Length;
            selectedGravity = transform.TransformDirection(lrDirections[currentIndex]);
            //selectedGravity = lrDirections[currentIndex];
            ShowArrow();
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            currentGravity = selectedGravity.normalized;

            Vector3 oldUp = transform.up;

            Quaternion rotation = Quaternion.FromToRotation(transform.up, -currentGravity) * transform.rotation;
            transform.rotation = rotation;

            Vector3 newUp = transform.up;

            //  Offset correction (HEAD pivot effect)
            float heightOffset = -2f; // adjust based on player size

            Vector3 offset = (newUp - oldUp) * heightOffset;

            transform.position += offset;

            arrow.gameObject.SetActive(false);

        }
    }

    void FixedUpdate()
    {
        rb.AddForce(currentGravity * gravityStrength, ForceMode.Acceleration);
        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }
    }
    void UpdateArrow()
    {
        if (!arrow.gameObject.activeSelf) return;

        if (selectedGravity != Vector3.zero)
        {
            // Convert world gravity player local space
            Vector3 localDir = transform.InverseTransformDirection(selectedGravity);

            // Rotate arrow relative to player
            arrow.localRotation = Quaternion.FromToRotation(Vector3.up, localDir);
        }
    }
    void ShowArrow()
    {
        arrow.gameObject.SetActive(true);

        if (selectedGravity != Vector3.zero)
        {
            Vector3 localDir = transform.InverseTransformDirection(selectedGravity);

            arrow.localRotation = Quaternion.FromToRotation(Vector3.up, localDir);
            //arrow.rotation = Quaternion.FromToRotation(Vector3.up, selectedGravity);
        }
    }

}
