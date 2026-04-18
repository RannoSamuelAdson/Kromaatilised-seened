using System.Collections;
using UnityEngine;

public abstract class PoliceState
{
    // Each state chases the player in its own way.
    abstract public Vector3 UpdateState(Player player, ArrayList polices, Police self);

}
