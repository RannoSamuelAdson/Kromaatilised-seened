using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{

    public float MoveSpeed = 1.0f;
    public int progress = 0;
    public TextMeshProUGUI progressText;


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
        gameObject.transform.position += new Vector3(dir.x, 0.0f, dir.y) * MoveSpeed * Time.deltaTime;
        Debug.Log(dir);

        progress = progress % 1000;
        progressText.text = ((float)progress / 10f).ToString();
    }

}
