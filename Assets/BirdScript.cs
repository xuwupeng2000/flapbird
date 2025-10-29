using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdScript : MonoBehaviour
{

    public Rigidbody2D rb;
    public float upForce;
    public GameManager gm;
    private bool birdIsAlive = true;
    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && birdIsAlive)
        {
            rb.velocity = Vector2.up * upForce;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        birdIsAlive = false;
        gm.gameOver();
    }
}
