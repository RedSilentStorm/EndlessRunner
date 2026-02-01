using System.Collections;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float laneDistance = 3f;
    public float laneChangeSpeed = 5f;

    public float jumpForce = 10f;

    private Rigidbody rb;
    private int currentLane = 0;      // -1: left, 0: mid, 1: right

    public float currentSpeed = 10f;

    private bool isGrounded;
    private float fallMultiplier = 10f;


    public float crouchHeight = 0.5f;
    public float crouchSpeed = 0.05f;
    private float standingHeight;
    public float crouchDuration = 0.1f;
    private bool isCrouching = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        standingHeight = transform.localScale.y;
    }

    void Update()
    {
        float targetX = currentLane * laneDistance;

        Vector3 newPosition = transform.position;
        newPosition.x = Mathf.Lerp(newPosition.x, targetX, Time.deltaTime * laneChangeSpeed);

        transform.position = newPosition;

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        if ((Input.GetKey(KeyCode.S) || (Input.GetKey(KeyCode.DownArrow))) && !isCrouching)
        {
            StartCoroutine(CrouchAction());
        }
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.y <= 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier) * Time.fixedDeltaTime;
        }
    }

    public void OnMove(InputValue value)
    {
        Vector2 inputVector = value.Get<Vector2>();

        if ((inputVector.x < -0.5f) && currentLane > -1)
        {
            currentLane--;
        }
        else if ((inputVector.x > 0.5f) && currentLane < 1)
        {
            currentLane++;
        }
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over");
            FindObjectOfType<UIManager>().ShowGameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("RoadTrigger"))
        {
            FindObjectOfType<RoadSpawner>().SpawnRoad();

            Destroy(other.transform.parent.gameObject, 1.5f);
        }
    }
    
    IEnumerator CrouchAction()
    {
        isCrouching = true;

        float elapsed = 0f;
        float transitionTime = 0.2f;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector3(startScale.x, crouchHeight, startScale.z);

        while (elapsed < transitionTime)
        {
            transform.localScale = Vector3.Lerp(startScale, targetScale, elapsed / transitionTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = targetScale;

        yield return new WaitForSeconds(crouchDuration/5);

        elapsed = 0f;
        Vector3 standingScale = new Vector3(startScale.x, standingHeight, startScale.z);

        while (elapsed < transitionTime)
        {
            transform.localScale = Vector3.Lerp(targetScale, standingScale, elapsed / transitionTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = standingScale;

        isCrouching = false;
    }
}
