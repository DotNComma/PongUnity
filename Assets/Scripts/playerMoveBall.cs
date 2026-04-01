using UnityEngine;

public class playerMoveBall : MonoBehaviour
{
    private Rigidbody2D targetRb;
    public float addedYForce = 5f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        targetRb = collision.gameObject.GetComponent<Rigidbody2D>();

        if (targetRb != null)
        {
            targetRb.AddForce(new Vector2(0, 1000 * addedYForce) * Time.deltaTime);
        }
    } 
}
