using UnityEngine;

public class Police : MonoBehaviour
{
    [SerializeField]
    float MoveSpeed = 1.0f;


    Player player;
    


    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 DirToPlayer = (player.transform.position - this.transform.position).normalized;

        transform.position += DirToPlayer * MoveSpeed * Time.deltaTime;



    }
}
