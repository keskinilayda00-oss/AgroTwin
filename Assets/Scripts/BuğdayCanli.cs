using UnityEngine;

public class BuğdayCanli : MonoBehaviour
{
    Vector3 baseScale;

    public float min = 0.3f;
    public float max = 1.2f;
    public float speed = 0.5f;

    float hedef;

    void Start()
    {
        baseScale = transform.localScale;
        transform.localScale = baseScale * min;

        hedef = Random.Range(0.8f, max);
    }

    void Update()
    {
        Vector3 s = transform.localScale;

        float y = Mathf.Lerp(s.y, baseScale.y * hedef, speed * Time.deltaTime);

        transform.localScale = new Vector3(
            baseScale.x,
            y,
            baseScale.z
        );
    }
}