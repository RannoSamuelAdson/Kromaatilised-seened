using Unity.Mathematics;
using UnityEngine;

public class Hotspot : MonoBehaviour
{
    public float WifiRange = 1.0f;
    public float MoveSpeed = 1f;
    public GameObject WifiSphere;

    Player player;
    float moveSpeedCap = 1f;

    int timeSpentInRange = 0;

    int timer = 0;
    Vector3 dir = Vector3.zero;
    Vector3 newDir = Vector3.zero;

    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();
        moveSpeedCap = MoveSpeed * 6f;
    }

    void Update()
    {
        WifiSphere.transform.localScale = new Vector3(WifiRange, WifiRange, WifiRange);
        if (Vector3.Distance(transform.position, player.transform.position) < WifiRange / 2)
        {
            player.progress += (10 * Time.deltaTime);
            timeSpentInRange++;
        }

        if (timer == 0)
        {
            newDir = (new Vector3(UnityEngine.Random.Range(-1f, 1f), 0, UnityEngine.Random.Range(-1f, 1f))).normalized;
        }
        dir = (0.995f * dir + 0.005f * newDir).normalized;
        if (timeSpentInRange >= 1000)
        {
            dir = player.transform.position - this.transform.position;
            dir.y = 0;
            dir = -(dir.normalized);
            MoveSpeed = math.min(moveSpeedCap, MoveSpeed + 0.05f);
        }

        transform.position += dir * MoveSpeed * Time.deltaTime;

        timer = (timer + 1) % 500;
    }
}
