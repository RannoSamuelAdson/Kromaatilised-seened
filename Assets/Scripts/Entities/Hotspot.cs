using Unity.Mathematics;
using UnityEngine;

public class Hotspot : MonoBehaviour
{
    public float DownloadSpeed = 30f;

    ParticleSystem _particleSystem;
    public enum HotspotType
    {
        Person,
        WifiTower,
    }

    public float WifiRange = 1.0f;
    public float MoveSpeed = 1f;
    public GameObject WifiSphere;
    public HotspotType type = HotspotType.Person;
    public int maxTimeSpentInRange = 3;
    public int maxTimeSpentInRange2 = 8;

    public GameObject pingObject;

    Player player;
    float moveSpeedCap = 1f;

    float timer = 0;
    float timeSpentInRange = 0;
    bool finalState = false;
    
    Vector3 dir = Vector3.zero;
    Vector3 newDir = Vector3.zero;

    public GameObject[] People;
    public Animator[] animators;

    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();
        if (type == HotspotType.Person)
        {
            dir = (new Vector3(UnityEngine.Random.Range(-1f, 1f), 0, UnityEngine.Random.Range(-1f, 1f))).normalized;
        }
        moveSpeedCap = MoveSpeed * 6f;
        WifiSphere.transform.localScale = new Vector3(WifiRange, WifiRange, WifiRange);

        /*
        // Ping Effect
        _particleSystem = GetComponent<ParticleSystem>();
        var animCurve = new AnimationCurve();
        animCurve.AddKey(0f, 0f);
        animCurve.AddKey(1f, WifiRange);
        var sizeOverLife = _particleSystem.sizeOverLifetime;
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, animCurve);
        */
        SpawnRandomPrefab();
    }
    void SpawnRandomPrefab()
    {
        if (People == null || People.Length == 0)
            return;

        int index = UnityEngine.Random.Range(0, People.Length);
        GameObject prefab = People[index];

        prefab.SetActive(true);

        // Optional: reset local position/rotation
        //instance.transform.localPosition = Vector3.zero;
        //instance.transform.localRotation = Quaternion.identity;
    }


    void Update()
    {
        timer += Time.deltaTime; //This counts down in seconds!!!!!!!!

        //Raise player progress and time spent in range when player is in range
        if (Vector3.Distance(transform.position, player.transform.position) < WifiRange / 2)
        {
            player.progress += (DownloadSpeed * Time.deltaTime);
            timeSpentInRange += Time.deltaTime;
        }

        float pingRange = WifiRange / 2f - WifiRange / 5f;
        pingObject.transform.localScale = new Vector3(pingRange, pingRange, pingRange);

        switch (type)
        {
            case HotspotType.Person:
                PersonUpdate();
                break;
            case HotspotType.WifiTower:
                StationaryUpdate();
                break;
            default:
                break;
        }
    }

    void PersonUpdate()
    {
        //Pick a new direction randomly ever so often
        if (timer >= 2 && !finalState)
        {
            newDir = (new Vector3(UnityEngine.Random.Range(-1f, 1f), 0, UnityEngine.Random.Range(-1f, 1f))).normalized;
            timer = 0;
        }

        dir = (0.995f * dir + 0.005f * newDir).normalized;

        //Override dir if spent long enough in range
        if (timeSpentInRange >= maxTimeSpentInRange && timeSpentInRange < maxTimeSpentInRange2)
        {
            dir = player.transform.position - this.transform.position;
            dir.y = 0;
            dir = -(dir.normalized);
            MoveSpeed = math.min(moveSpeedCap, MoveSpeed + 2 * Time.deltaTime);
        }
        else if (timeSpentInRange >= maxTimeSpentInRange2) //After even longer just run away in a single direction
        {
            finalState = true;
            MoveSpeed = math.min(moveSpeedCap * 1.2f, MoveSpeed + 2 * Time.deltaTime);
            foreach (Animator animator in animators)
            {
                animator.SetTrigger("Run");
            }
        }

        // ✅ ROTATE TOWARDS MOVEMENT
        if (dir != Vector3.zero)
        {
            //Quaternion targetRotation = Quaternion.LookRotation(dir);
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(dir);
        }

        transform.position += dir * MoveSpeed * Time.deltaTime;
    }

    void StationaryUpdate()
    {
        if (timeSpentInRange >= maxTimeSpentInRange && !finalState)
        {
            WifiRange = 0;
            WifiSphere.transform.localScale = Vector3.zero;
            finalState = true;
        }
    }
}
