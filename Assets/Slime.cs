using UnityEngine;
using UnityEngine.InputSystem;

public class Slime : MonoBehaviour
{
    GameDirector director;
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float rotateSpeed = 12f;

    public float hopHeight = 0.3f;
    public float hopFrequency = 8f;
    public bool squashStretch = true;

    public Renderer groundRenderer;
    public float edgePadding = 0.5f;

    float groundY;
    float minX, maxX, minZ, maxZ;
    Vector3 baseScale;
    float hopTimer;
    Quaternion baseRotation = Quaternion.Euler(-90f, 0f, 0f);

    void Start()
    {
        groundY = transform.position.y;
        baseScale = transform.localScale;

        if (groundRenderer != null)
        {
            Bounds b = groundRenderer.bounds;
            minX = b.min.x + edgePadding;
            maxX = b.max.x - edgePadding;
            minZ = b.min.z + edgePadding;
            maxZ = b.max.z - edgePadding;
        }
    }

    void Update()
    {
        Vector2 input = Vector2.zero;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed) input.y += 1;
            if (kb.sKey.isPressed) input.y -= 1;
            if (kb.dKey.isPressed) input.x += 1;
            if (kb.aKey.isPressed) input.x -= 1;
        }

        Vector3 dir = new Vector3(input.x, 0, input.y).normalized;
        bool isMoving = dir.sqrMagnitude > 0.01f;

        Vector3 pos = transform.position;

        if (isMoving)
        {
            pos += dir * moveSpeed * Time.deltaTime;

            Quaternion targetRot = Quaternion.LookRotation(dir) * baseRotation;
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);

            hopTimer += Time.deltaTime * hopFrequency;
        }
        else
        {
            hopTimer = Mathf.Lerp(hopTimer, Mathf.Round(hopTimer / Mathf.PI) * Mathf.PI, 10f * Time.deltaTime);
        }

        if (groundRenderer != null)
        {
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        }

        float hop = isMoving ? Mathf.Abs(Mathf.Sin(hopTimer)) * hopHeight : 0f;
        pos.y = groundY + hop;

        transform.position = pos;

        if (squashStretch)
        {
            float t = isMoving ? Mathf.Abs(Mathf.Sin(hopTimer)) : 0f;
            float stretch = 1f + t * 0.15f;
            float squash = 1f - t * 0.1f;
            Vector3 targetScale = new Vector3(baseScale.x * squash, baseScale.y * squash, baseScale.z * stretch);
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, 15f * Time.deltaTime);
        }
    }
}