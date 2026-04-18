using System.Collections;
using UnityEngine;

public class PoliceStateChaseDirect : PoliceState
{
    // Does not care, only directly chases the player
    public override Vector3 UpdateState(Player player, ArrayList polices, Police self)
    {
        Vector3 VecToPlayer = player.transform.position - self.transform.position;

        return VecToPlayer;
    }
}
