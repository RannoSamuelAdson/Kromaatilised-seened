using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    // Singleton
    static public Spawner instance;

    [SerializeField]
    public Police PolicePrefab;
    public Hotspot HotspotPrefab;
    public Hotspot StationaryHotspotPrefab;

    private void Start()
    {
        instance = this;
    }

    public void SpawnPolice(Police.PoliceType type)
    {
        Vector3 pos = Player.instance.transform.position;
        pos = pos - new Vector3(Random.Range(0.5f, 1.1f), 0f, Random.Range(0.5f, 1.1f)) * 9f;
        Transform policeHolder = GameObject.FindGameObjectWithTag("PoliceHolder").transform;

        GameObject newPolice = PolicePrefab.gameObject;
        newPolice.GetComponent<Police>().SetType(type);
        newPolice.GetComponent<Police>().BaseMoveSpeed = Random.Range(1f, 1.3f);
        Instantiate(newPolice, pos, new Quaternion(), policeHolder);
    }
    

    public void SpawnMovingHotspot()
    {
        Vector3 pos = Player.instance.transform.position;
        pos = pos - new Vector3(Random.Range(0.5f, 1.1f), 0f, Random.Range(0.5f, 1.1f)) * 10f;

        Transform hotspotHolder = GameObject.FindGameObjectWithTag("HotspotHolder").transform;

        GameObject newHotspot = HotspotPrefab.gameObject;
        newHotspot.GetComponent<Hotspot>().MoveSpeed = Random.Range(2.5f, 4.5f);
        newHotspot.GetComponent<Hotspot>().WifiRange = Random.Range(5f, 12f);
        newHotspot.GetComponent<Hotspot>().DownloadSpeed = Random.Range(20f, 70f);

        Instantiate(newHotspot, pos, new Quaternion(), hotspotHolder);
        
    }

    public void SpawnStationaryHotspot()
    {
        Vector3 pos = Player.instance.transform.position;
        pos = pos - new Vector3(Random.Range(0.5f, 1.1f), 0f, Random.Range(0.5f, 1.1f)) * 10f;

        Transform hotspotHolder = GameObject.FindGameObjectWithTag("HotspotHolderStationary").transform;

        GameObject newHotspot = HotspotPrefab.gameObject;
        Instantiate(newHotspot, pos, new Quaternion(), hotspotHolder);
    }


}

