using System.Collections;
using UnityEngine;

public class PoliceStateChaseDirect : PoliceState
{
    // Does not care, only directly chases the player
    public override void UpdateState(Player player, Police self)
    {
        Vector3 VecToPlayer = player.transform.position - self.transform.position;

        Vector3 WalkDir = VecToPlayer.normalized;
        self.transform.position += WalkDir * self.MoveSpeed * Time.deltaTime;
    }
}
