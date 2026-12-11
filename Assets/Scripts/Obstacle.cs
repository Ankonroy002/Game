using UnityEngine;

public class ObstacleScale : MonoBehaviour
{
    public float speed = 2f;
    public float minScale = 0.05f;
    public float maxScale = 1f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float scale = Mathf.Lerp(
            minScale,
            maxScale,
            Mathf.PingPong(Time.time * speed, 1f)
        );

        transform.localScale = originalScale * scale;
    }
}