using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float movementSpeed = 5;
    public int life = 3;
    public int maxLife = 3;
    public PlayerLife playerLifeUI;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        movement();
    }

    void movement() {
        var moveH = Input.GetAxis("Horizontal");
        var moveV = Input.GetAxis("Vertical");
        transform.position += new Vector3(moveH, moveV, 0) * Time.deltaTime * movementSpeed;
        
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePosition - (Vector2)transform.position;
        transform.right = direction;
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
