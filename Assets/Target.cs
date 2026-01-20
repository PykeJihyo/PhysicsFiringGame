using UnityEngine;

public class Target : MonoBehaviour
{
    public float radius = 3f;
    public float speed = 2f;

    private Vector3 center;
    private float angle;

    void Start()
    {
        center = transform.position;
        angle = 0f;
    }

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        transform.position = center + new Vector3(x, 0f, z);
    }
    public void Hit()
    {
        Destroy(gameObject);
    }
}
