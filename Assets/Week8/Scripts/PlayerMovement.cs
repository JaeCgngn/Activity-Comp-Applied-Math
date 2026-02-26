using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{

    private float[] positions = { -3f, 0f, 3f };
    private int currentIndex = 1;

    private bool canMove = true;

    [Header("Health")]
    public int health = 100;
    private int currentHealth;

    [Header("UI")]
    public TextMeshProUGUI healthText;

    public int hitDamage = 5;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        transform.position = new Vector3(positions[currentIndex], transform.position.y, 0f);

        currentHealth = health;

        spriteRenderer = GetComponent<SpriteRenderer>();

        UpdateHealthUI();
    }


    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (canMove)
        {
            if (moveInput > 0 && currentIndex < positions.Length - 1)
            {
                currentIndex++;
                MovePlayer();
            }
            else if (moveInput < 0 && currentIndex > 0)
            {
                currentIndex--;
                MovePlayer();
            }
        }
    }

    void MovePlayer()
    {
        transform.position = new Vector3(positions[currentIndex], transform.position.y, 0f);
        StartCoroutine(MoveCooldown());
    }

    System.Collections.IEnumerator MoveCooldown()
    {
        canMove = false;
        yield return new WaitForSeconds(0.2f); // prevents holding key spam
        canMove = true;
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
