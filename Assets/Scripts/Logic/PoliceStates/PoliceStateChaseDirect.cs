using System.Collections;
using UnityEngine;

public class PoliceStateChaseDirect : PoliceState
{

    // Does not care, only directly chases the player
    public override void UpdateState(Player player, Police self)
    {
        Vector3 VecToPlayer = player.transform.position - self.transform.position;

        Vector3 WalkDir = VecToPlayer.normalized;
        self.transform.position += WalkDir * self.BaseMoveSpeed * Time.deltaTime;
        self.transform.rotation = Quaternion.LookRotation(WalkDir);

        animator.ResetTrigger("Stand");
        animator.ResetTrigger("Walk");
        animator.SetTrigger("Run");
    }

    public override void SetSpeed(float speed)
    {
        MoveSpeed = speed * 4.5f;
    }
}
