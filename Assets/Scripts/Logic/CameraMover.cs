using UnityEngine;

public class CameraMover : MonoBehaviour
{
    [SerializeField]
    Player player;

    private Vector3 startVector;

    private void Start()
    {
        startVector = transform.position;
        if (player == null) 
        {
            player = GameObject.FindAnyObjectByType<Player>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        CamFollow();
    }

    void CamFollow()
    {
        Vector3 TargetPos = player.transform.position;
        
        transform.position = new Vector3(TargetPos.x, transform.position.y, TargetPos.z + startVector.z);
        
    }


}

