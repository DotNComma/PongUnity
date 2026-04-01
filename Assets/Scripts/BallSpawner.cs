using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class BallSpawner : MonoBehaviour
{
    public GameObject ball;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(ball);
    }

    // Update is called once per frame
    public void spawnBall()
    {
        Instantiate(ball);
    }
}
