using NUnit.Framework;
using System;
using System.Collections;
using UnityEngine;

public class Police : MonoBehaviour
{
    
    public float BaseMoveSpeed = 1f;

    public Animator animator;

    // Choose what kind of chase "AI" this uses
    public enum PoliceType {
        None = 0,
        Chase = 1,
        Cutoff = 2,
        Dash = 3,
    }

    [SerializeField]
    public PoliceType type = PoliceType.None;

    PoliceState _policeState;

    public Player player;
    


    void Start()
    {
        if (player == null) {
            player = GameObject.FindWithTag("Player").GetComponent<Player>();
        }

        if (BaseMoveSpeed <= 0f)
        {
            BaseMoveSpeed = 1f;
        }

        if (type == PoliceType.None) { return; }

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
        _policeState.SetSpeed(BaseMoveSpeed);
        _policeState.animator = animator;
        BaseMoveSpeed = BaseMoveSpeed * _policeState.MoveSpeed;

    }

    // Used for spawners to set type
    public void SetType(PoliceType newType) 
    {
        type = newType;
    }
    
    void Update()
    {
        _policeState.UpdateState(player, this); // Returns the vector to target pos
    }

}
