using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SlimeCont : MonoBehaviour
{
    public AudioClip catchSound;
    [Range(0f, 1f)] public float volume = 1f;

    GameDirector director;
    Collider myCollider;
    AudioSource audioSource;

    void Start()
    {
        Application.targetFrameRate = 60;
        director = FindFirstObjectByType<GameDirector>();
        myCollider = GetComponentInChildren<Collider>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (director != null && director.IsGameOver) return;
        if (myCollider == null) return;

        CheckTag("10", 10);
        CheckTag("50", 50);
        CheckTag("100", 100);
    }

    void CheckTag(string tagName, int score)
    {
        foreach (GameObject item in GameObject.FindGameObjectsWithTag(tagName))
        {
            Collider itemCollider = item.GetComponentInChildren<Collider>();
            if (itemCollider == null) continue;

            if (myCollider.bounds.Intersects(itemCollider.bounds))
            {
                if (director != null) director.AddScore(score);
                if (catchSound != null) audioSource.PlayOneShot(catchSound, volume);
                Destroy(item);
            }
        }
    }
}