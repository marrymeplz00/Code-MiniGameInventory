using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float playerSpeed;
    
    private Animator playerAnimator;
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {

        playerAnimator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float walkHAmount = Input.GetAxis("Horizontal") * playerSpeed * Time.deltaTime;
        float walkVAmount = Input.GetAxis("Vertical") * playerSpeed * Time.deltaTime;
        rb.MovePosition(rb.position + new Vector2(walkHAmount, walkVAmount));
        // transform.Translate(new Vector3(walkHAmount, walkVAmount, 0f ));
        playerAnimator.SetFloat("speed", Mathf.Abs(Input.GetAxis("Horizontal")) + Mathf.Abs(Input.GetAxis("Vertical")));

        if(Input.GetAxis("Horizontal") > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), (transform.localScale.y), (transform.localScale.z));
        }
        else if(Input.GetAxis("Horizontal") < -0.01f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), (transform.localScale.y), (transform.localScale.z));
        }
        
    }

// void OnCollisionEnter2D(Collision2D other)
// {
//     if(other.gameObject.tag == "vegetable")
//     {
       
//         Destroy(other.gameObject, 0.2f);
    
//     }

//     if(other.gameObject.tag == "fruit")
//     {
       
//         Destroy(other.gameObject, 0.2f);
    
//     }
// }

}

