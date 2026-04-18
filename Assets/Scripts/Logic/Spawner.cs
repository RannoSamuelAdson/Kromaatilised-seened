using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    GameObject PoliceObject;
    [SerializeField]
    GameObject HotspotObject;
    [SerializeField]
    Transform PoliceHolder;
    [SerializeField]
    Transform HotspotHolder;



    private void Start()
    {
        for (int i = 0; i < 5; i++) 
        {
            SpawnObject(new Vector3(i * 10f, 0f, i * 10f), true);
        }
    }


    void SpawnObject(Vector3 TargetPosition, bool isPolice) 
    {
        if (isPolice)
        {
            Instantiate(PoliceObject, TargetPosition, new Quaternion(), PoliceHolder);
        }
        else 
        {
            Instantiate(HotspotObject, TargetPosition, new Quaternion(),HotspotHolder);
        }
    }


}
