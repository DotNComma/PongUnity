using UnityEngine;

public class moveBall : MonoBehaviour
{
    private Rigidbody2D rb;
    private int launchLocation = -1;

    public float ballLaunch = 200;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(new Vector2(200 * ballLaunch * launchLocation, 10) * Time.deltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
