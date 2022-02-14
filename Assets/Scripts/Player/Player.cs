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
    public ParticleSystem particlesOnDestroy;

    private Rigidbody2D rb;
    private float boundaryRadiusSq;
    private float nextEnableTime = 0;
    private GameManager gm;

    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager> ();
        rb = GetComponent<Rigidbody2D> ();
        rb.isKinematic = true;
        boundaryRadiusSq = bound.position.x * bound.position.x +
        bound.position.y * bound.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        movement();
        boundary();
    }

    bool inputDisabled = false;
    void boundary() {
        float x = transform.position.x;
        float y = transform.position.y;
        float inputDisableTime = 0.5f;
        float boundRepelSpeed = 0.5f;
        Vector3 origin = new Vector3(0, 0, 0);

        if(x*x + y*y > boundaryRadiusSq) {
            nextEnableTime = Time.time + inputDisableTime;
            gm.inputEnabled = false;
            inputDisabled = true;
        } 

        if(Time.time >= nextEnableTime) {
            if(inputDisabled) {
                gm.inputEnabled = true;
                inputDisabled = false;
            }
        } else {
            Vector3 direction = origin - transform.position;
            transform.position += direction * Time.deltaTime * boundRepelSpeed;
        }
    }

    void movement() {
        if(gm.inputEnabled) {
            var moveH = Input.GetAxis("Horizontal");
            var moveV = Input.GetAxis("Vertical");
            transform.position += new Vector3(moveH, moveV, 0) * Time.deltaTime * movementSpeed;
            
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mousePosition - (Vector2)transform.position;
            transform.up = direction;
        }
    }

    public void hit() {
        this.life--;
        playerLifeUI.minus();
        if(this.life == 0) {
            die();
        }
    }

    public void addForce(Vector3 dir) {
        StartCoroutine(push(dir));
    }

    IEnumerator push(Vector3 dir) {
        float elapsed = 0f;
        float duration = 0.5f;

        while(elapsed < duration) {
            transform.position += Vector3.Normalize(transform.position - dir) 
            * 3f
            * Time.deltaTime;

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    void die() {
        gm.gameOver(1f);
        Instantiate(particlesOnDestroy, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }
}
