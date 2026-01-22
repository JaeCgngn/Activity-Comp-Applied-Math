using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 0.5f;
    public float hitRadius = 0.5f;
    private PlayerMovement player;  
    public Transform playerTransform;



    void Start()
    {
        FindPlayer();
    }
    void Update()
    {

        BulletMovement();

        if(Vector3.Distance(transform.position, playerTransform.position) <= hitRadius)
        {
            PlayerDeath();
        }

    }

    void BulletMovement()
    {
        Vector3 direction = transform.right;

        transform.position += direction * speed * Time.deltaTime;

        Destroy(gameObject, lifetime);
    }

    void PlayerDeath()
    {
        Debug.Log("Player Dead");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.GetComponent<PlayerMovement>();
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player object not found in the scene.");
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }

}
