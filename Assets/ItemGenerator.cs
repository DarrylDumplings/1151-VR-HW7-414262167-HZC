using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject TenPrefab;
    public GameObject FiftyPrefab;
    public GameObject HundPrefab;
    float span = 0.4f;
    float delta = 0;
    float speed = -4f;

    public void SetParameter(float span, float speed, int ratio)
    {
        this.span = span;
        this.speed = speed;
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GameObject item;
            int dice = Random.Range(1, 15);
            if (dice <= 8)
            {
                item = Instantiate(TenPrefab);
            }
            else if (dice > 8 && dice <= 12)
            {
                item = Instantiate(FiftyPrefab);
            }
            else
            {
                item = Instantiate(HundPrefab);
            }
            float x = Random.Range(-400, 400);
            float z = Random.Range(175, 675);
            item.transform.position = new Vector3(x, 700, z);
            item.GetComponent<ItemDrop>().dropSpeed = this.speed;
        }
    }
}