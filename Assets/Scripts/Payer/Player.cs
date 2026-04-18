using UnityEngine;

public class Player : MonoBehaviour
{

    public float MoveSpeed = 1.0f;


    void Start()
    {
        
    }

    
    void Update()
    {
        // player input
        Vector2 dir = new Vector2();
        if (Input.GetKey(KeyCode.W)) {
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
        float modifier = 0.01f;
        dir *= modifier;
        gameObject.transform.position += new Vector3(dir.x, 0.0f, dir.y) * MoveSpeed;
        Debug.Log(dir);
    }

}
