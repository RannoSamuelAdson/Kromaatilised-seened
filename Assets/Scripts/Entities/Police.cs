using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class Police : MonoBehaviour
{
    [SerializeField]
    public float MoveSpeed = 0.01f;

    // Choose what kind of chase "AI" this uses
    enum PoliceType {
        None = 0,
        Chase = 1,
        Cutoff = 2,
        Dash = 3,
    }

    [SerializeField]
    PoliceType type = PoliceType.None;

    PoliceState _policeState;

    ;
    Player player;
    


    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();

        if (type == PoliceType.Chase)
        {
            
            _policeState = new PoliceStateChaseDirect();
        }
        if (type == PoliceType.Cutoff)
        {
            _policeState = new PoliceStateCutoff();
        }
        if (type == PoliceType.Dash)
        {
            _policeState = new PoliceStateDash();
        }

    }

    
    void Update()
    {
        _policeState.UpdateState(player, this); // Returns the vector to target pos
    }

}
