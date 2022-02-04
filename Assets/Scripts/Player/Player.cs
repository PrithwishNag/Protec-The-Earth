using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float movementSpeed = 5;
    public int life = 3;
    public int maxLife = 3;
    public PlayerLife playerLifeUI;
    public Transform bound;
    public ParticleSystem ps;

    private Rigidbody2D rb;
    private bool inputEnabled;
    private float boundaryRadiusSq;
    private float nextEnableTime = 0;

    // Start is called before the first frame update
    void Start()
    {
        ps.Stop();
        rb = GetComponent<Rigidbody2D> ();
        boundaryRadiusSq = bound.position.x * bound.position.x +
        bound.position.y * bound.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        movement();
        boundary();
    }

    void boundary() {
        float x = transform.position.x;
        float y = transform.position.y;
        float inputDisableTime = 0.5f;
        float boundRepelSpeed = 0.5f;
        Vector3 origin = new Vector3(0, 0, 0);

        if(x*x + y*y > boundaryRadiusSq) {
            nextEnableTime = Time.time + inputDisableTime;
            inputEnabled = false;
        } 

        if(Time.time >= nextEnableTime) {
            inputEnabled = true;
        } else {
            Vector3 direction = origin - transform.position;
            transform.position += direction * Time.deltaTime * boundRepelSpeed;
        }
    }

    void movement() {
        if(inputEnabled) {
            smoke();

            var moveH = Input.GetAxis("Horizontal");
            var moveV = Input.GetAxis("Vertical");
            transform.position += new Vector3(moveH, moveV, 0) * Time.deltaTime * movementSpeed;
            
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mousePosition - (Vector2)transform.position;
            transform.up = direction;
        }
    }

    void smoke() {
        if(Input.GetButtonDown("Horizontal") || Input.GetButtonDown("Vertical")) {
            ps.Play();
        }

        if(Input.GetButtonUp("Horizontal") || Input.GetButtonUp("Vertical")) {
            ps.Stop();
        }
    }

    public void hit() {
        this.life--;
        playerLifeUI.minus();
        if(this.life == 0) {
            die();
        }
    }

    void die() {
        Destroy(this.gameObject);
    }
}
