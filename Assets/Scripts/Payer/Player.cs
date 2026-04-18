using UnityEngine;

public class Player : MonoBehaviour
{
    public float MoveSpeed = 0.01f;

    void Start()
    {
        
    }

    
    void Update()
    {
        Movement();
        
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
        gameObject.transform.position += new Vector3(dir.x, 0.0f, dir.y) * MoveSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
    }


}
