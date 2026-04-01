using UnityEngine;
using System.Collections;

public class resetBall : MonoBehaviour
{
    public BallSpawner ballSpawner;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(collision.gameObject);
        StartCoroutine(waitAndSpawn());
    }

    private IEnumerator waitAndSpawn()
    {
        yield return new WaitForSeconds(2f);
        ballSpawner.spawnBall();
    }
}
