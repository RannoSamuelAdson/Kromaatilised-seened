using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class Police : MonoBehaviour
{
    [SerializeField]
    float MoveSpeed = 0.01f;

    // Choose what kind of chase "AI" this uses
    enum PoliceType {
        None = 0,
        Chase = 1,
        Cutoff = 2
    }

    [SerializeField]
    PoliceType type = PoliceType.None;

    PoliceState _policeState;

    ArrayList polices = new ArrayList();
    Player player;
    


    void Start()
    {
        var policeObjects = GameObject.FindGameObjectsWithTag("Police");
        for (int i = 0; i < policeObjects.Length; i++) 
        {
            polices.Add(policeObjects[i].GetComponent<Police>());
        }
        player = GameObject.FindWithTag("Player").GetComponent<Player>();

        if (type == PoliceType.Chase)
        {
            
            _policeState = new PoliceStateChaseDirect();
        }
        if (type == PoliceType.Cutoff)
        {
            _policeState = new PoliceStateCutoff();
        }

    }

    
    void Update()
    {
        Vector3 WalkDir = _policeState.UpdateState(player, polices, this); // Returns the vector to target pos
        WalkDir = WalkDir.normalized;
        transform.position += WalkDir * MoveSpeed * Time.deltaTime;

    }

}
