using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    public float dropSpeed = 0f;
    public float rotateSpeedX = 90f;
    public float rotateSpeedZ = 90f;

    GameDirector director;

    void Start()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        transform.Translate(0, dropSpeed, 0, Space.World);
        transform.Rotate(rotateSpeedX * Time.deltaTime, 0, rotateSpeedZ * Time.deltaTime, Space.Self);

        if (transform.position.y < -5.0f)
        {
            Destroy(gameObject);
        }
    }
}