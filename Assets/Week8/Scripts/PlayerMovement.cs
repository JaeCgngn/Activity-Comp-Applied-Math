using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movement Refs")]
        public float slideSpeed = 10f;
        private float[] positions = { -3f, 0f, 3f };
        private int currentIndex = 1;
        private bool isMoving = false;
        private float targetX;

    [Header("Jump Settings")]
        public float jumpForce = 8f;
        public float gravity = 20f;
        private float verticalVelocity = 0f;
        private bool isGrounded = true;
        private float groundY;


    [Header("Health")]
        public int health = 100;
        private int currentHealth;
        public int hitDamage = 5;

    [Header("UI")]
        public TextMeshProUGUI healthText;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        groundY = transform.position.y;
        targetX = positions[currentIndex];
        transform.position = new Vector3(targetX, groundY, 0f);

        currentHealth = health;
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateHealthUI();
    }




    void Update()
    {
        HandleInput();
        SmoothMove();
        HandleJump();
        ApplyGravity();
    }

    void HandleInput()
    {
        if (isMoving) return; 
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                targetX = positions[currentIndex];
                isMoving = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentIndex < positions.Length - 1)
            {
                currentIndex++;
                targetX = positions[currentIndex];
                isMoving = true;
            }
        }
    }

    void HandleJump()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            verticalVelocity = jumpForce;
            isGrounded = false;
        }
    }


    void SmoothMove()
    {
        if (!isMoving) return;

        Vector3 currentPos = transform.position;
        Vector3 targetPos = new Vector3(targetX, currentPos.y, 0f);

        transform.position = Vector3.MoveTowards(currentPos, targetPos, slideSpeed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x - targetX) < 0.01f)
        {
            transform.position = new Vector3(targetX, transform.position.y, 0f);
            isMoving = false;
        }
    }

    void ApplyGravity()
    {
        if (!isGrounded)
        {
            verticalVelocity -= gravity * Time.deltaTime;

            transform.position += new Vector3(0f, verticalVelocity * Time.deltaTime, 0f);

            if (transform.position.y <= groundY)
            {
                transform.position = new Vector3(transform.position.x, groundY, 0f);
                verticalVelocity = 0f;
                isGrounded = true;
            }
        }
    }



    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, health);
        Debug.Log("Player HP: " + currentHealth);

        StartCoroutine(HitFlash());
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Debug.Log("Player Died");
            Destroy(gameObject);
        } 
    }

    System.Collections.IEnumerator HitFlash()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
    }

    public float CurrentLaneX()
    {
        return positions[currentIndex];
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth;
        }
    }
}
