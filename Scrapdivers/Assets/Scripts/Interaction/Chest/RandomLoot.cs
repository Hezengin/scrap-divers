using System.Collections.Generic;
using UnityEngine;

/*
 Script that generates random loot inside a chest. Part of chest mechanic
 */
public class RandomLoot : MonoBehaviour
{
    [SerializeField] private int minNumberOfItems = 1;
    [SerializeField] private int maxNumberOfItems = 3;
    [SerializeField] private List<GameObject> itemPrefabs;
    [SerializeField] private Transform pointInChest;

    private List<GameObject> itemsToInitialize = new List<GameObject>();
    private int itemCount;

    public void GenerateRandomLoot()
    {
        itemCount = Random.Range(minNumberOfItems, maxNumberOfItems + 1);

        for (int i = 0; i < itemCount; i++)
        {
            int randomItem = Random.Range(0, itemPrefabs.Count);

            GameObject item = Instantiate(
                itemPrefabs[randomItem],
                pointInChest
            );

            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector3 position = pointInChest.localPosition;

                float x = Random.Range(position.x - 0.35f, position.x + 0.35f);
                float y = position.y;
                float z = Random.Range(position.z - 0.15f, position.z + 0.15f);

                Vector3 pos = transform.TransformPoint(x, y, z);

                item.transform.position = pos;

                Physics.SyncTransforms();

                if (IsValidPosition(item))
                {
                    break;
                }
            }

            itemsToInitialize.Add(item);
        }
    }

    // Function to check whether spawn position for an object is valid or not. true => valid, false => not valid
    private bool IsValidPosition(GameObject item)
    {
        BoxCollider itemCollider = item.GetComponent<BoxCollider>();

        for (int i = 0; i < itemsToInitialize.Count; i++)
        {
            BoxCollider box = itemsToInitialize[i].GetComponent<BoxCollider>();

            if (itemCollider.bounds.Intersects(box.bounds))
            {
                return false;
            }
        }

        return true;
    }
}

//// -Items must spawn sufficiently far apart.
//// - Items must remain within the chest.
//// - If a generated position is invalid, try another position.
//// - If there is no suitable position available, stop after a limited number of attempts.Never risk an infinite loop.