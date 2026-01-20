using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.GraphicsBuffer;

public class Shooter : MonoBehaviour
{
    public Camera gameCamera;
    public float maxDistance = 100f;
    public ScoreManager scoreManager;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance))
            {
                Target target =
                    hit.collider.GetComponent<Target>();

                if (target != null)
                {
                    float distance = Vector3.Distance(
                        transform.position,
                        hit.transform.position
                    );

                    scoreManager.AddScore(distance);
                    target.Hit();
                }
            }
        }
    }
}
