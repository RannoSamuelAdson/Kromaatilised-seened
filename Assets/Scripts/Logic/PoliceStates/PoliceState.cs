using System.Collections;
using UnityEngine;

public abstract class PoliceState
{

    public float MoveSpeed;

    // Each state chases the player in its own way.
    abstract public void UpdateState(Player player, Police self);

}
