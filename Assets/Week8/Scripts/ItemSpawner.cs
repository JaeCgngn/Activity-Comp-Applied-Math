using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Runtime.CompilerServices;

public class ItemSpawner : MonoBehaviour
{
    public Item itemToSpawn;
    public float speed = 100f;
    public List<Item> items = new List<Item>();
    public Transform parent;

    public float[] lanesX = { -3f, 0f, 3f };
    public float spawnZ = 200f;



    // public float maxHorizontal;
    // public float minHorizontal;
    // public float maxVertical;
    // public float minVertical;



    private void Start()
    {
        InvokeRepeating(nameof(BeginSpawn), 1f, 1f);
    }

    private void BeginSpawn()
    {
        var spawnedItem = Instantiate(itemToSpawn, parent);

        int randomLane = Random.Range(0, lanesX.Length);

        Vector3 startPos = new Vector3(
            lanesX[randomLane],
            5f,
            spawnZ
        );

        spawnedItem.Initialize(startPos, spawnZ);

        items.Add(spawnedItem);
    }

    // private Vector3 GetRandomLocation()
    // {
    //     var xRand = Random.Range(minHorizontal, maxHorizontal);
    //     var yRand = Random.Range(minVertical, maxVertical);
    //     return new Vector3(xRand, yRand, 0);
    // }

    private void Update()
    {

        for (int i = items.Count - 1; i >= 0; i--)
    {
        if (items[i] == null)
        {
            items.RemoveAt(i);
            continue;
        }

        items[i].MoveForward(speed * Time.deltaTime);

        if (items[i].itemPosition.z <= 0f)
        {
            Destroy(items[i].gameObject);
            items.RemoveAt(i);
        }
    }

        // transform.position = GetRandomLocation();

        List<Transform> children = new List<Transform>();
        foreach(Transform child in transform)
        {
            children.Add(child);
        }       

        // children.OrderBy(x => x.position.z);

        children = children.OrderBy(x => x.position.z).ToList();
        
        for(int i = 0 ; i < children.Count; i++)
        {
            children[i].SetSiblingIndex(i);
        }
        
    }

    private void ItemMover(Item item)
    {
        item.itemPosition.z -= speed * Time.deltaTime;

        if (item.itemPosition.z <= 0f)
        {
            items.Remove(item);
            Destroy(item.gameObject);
        }
    }


}
