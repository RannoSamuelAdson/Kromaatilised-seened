using System.Collections;
using UnityEngine;

public abstract class PoliceState
{
    // Each state chases the player in its own way.
    abstract public void UpdateState(Player player, Police self);

}
