using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public Vector3 itemPosition;
    private SpriteRenderer spriteRenderer;

    private float spawnZ;
    private float startY = 5f;
    private float endY = -3.5f;
    

    private PlayerMovement playerMovement;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer != null)
        {
            spriteRenderer.color = GetRandomColor();
        }
    }

    private void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
    }

    private void Update()
    {
            // var perspective = CameraComponent.focalLenth / (CameraComponent.focalLenth + itemPosition.z);
            // transform.localScale = Vector3.one * perspective;
            // transform.position = new Vector2(itemPosition.x, itemPosition.y) * perspective;

        float perspective = CameraComponent.focalLenth / (CameraComponent.focalLenth + itemPosition.z);

        transform.localScale = Vector3.one * perspective;

        float t = 1f - (itemPosition.z / spawnZ);
        itemPosition.y = Mathf.Lerp(startY, endY, t);

        Vector2 projectedPosition = new Vector2(itemPosition.x, itemPosition.y) * perspective;

        transform.position = projectedPosition;

        CheckCollision();
        
    }

    private Color GetRandomColor()
    {
        var rRand = Random.Range(0f, 1f);
        var gRand = Random.Range(0f, 1f);
        var bRand = Random.Range(0f, 1f);
        return new Color(rRand, gRand, bRand);                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                
    }

    public void Initialize(Vector3 startPos, float spawnZValue)
    {
        itemPosition = startPos;
        spawnZ = spawnZValue;
    }

    public void MoveForward(float amount)
    {
        itemPosition.z -= amount;
    }

    void CheckCollision()
    {
        if (playerMovement == null) return;

        if (itemPosition.z <= 2f)
        {
            float laneDifference = Mathf.Abs(itemPosition.x - playerMovement.CurrentLaneX());
            float yDifference = Mathf.Abs(transform.position.y - playerMovement.transform.position.y);

            if (laneDifference < 0.5f && yDifference < 1f)
            {
                playerMovement.TakeDamage(5);
                Destroy(gameObject);
            }
        }
    }


}
