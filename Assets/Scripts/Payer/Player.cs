using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float MoveSpeed = 1.0f;
    public float progress = 0;
    public TextMeshProUGUI progressText;

    void Start()
    {
        
    }

    
    void Update()
    {
        Movement();

        progress = progress % 100;
        progressText.text = Math.Round(progress, 1).ToString() + "%";
    } 


    // player input movement
    void Movement()
    {
        Vector2 dir = new Vector2();
        if (Input.GetKey(KeyCode.W))
        {
            dir.y = 1;
        }
        if (Input.GetKey(KeyCode.S))
        {
            dir.y = -1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            dir.x = 1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            dir.x = -1;
        }
        GetComponent<Rigidbody>().MovePosition(transform.position + new Vector3(dir.x, 0.0f, dir.y) * MoveSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Police")
        {
            Debug.Log("Bonk!");  
        }

    }


}
