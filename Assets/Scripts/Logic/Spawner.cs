using TMPro;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    [SerializeField]
    Transform PoliceHolder;
    [SerializeField]
    Transform HotspotHolder;



    void SpawnPolice(Vector3 TargetPosition, bool isPolice, Police.PoliceType type)
    {
        if (isPolice)
        {
            Police newPolice = new Police();
            newPolice.SetType(type);
            Instantiate(newPolice, TargetPosition, new Quaternion(), PoliceHolder);
        }
    }
    

    void SpawnHotspot(Vector3 TargetPosition)
    {
        
        //Instantiate(HotspotObject, TargetPosition, new Quaternion(), HotspotHolder);
        
    }
}

