using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PoliceStateDash : PoliceState
{

    float t = 0.0f;
    float DashTime = 600.0f;
    float DashRecoveryTime = 1200.0f;

    float _dashT = 0.0f;
    float _dashRecoveryT = 0.0f;

    bool isDashing = false;

    Vector3 _dashDirection = Vector3.zero;

    // Run towards the player and then rest.
    public override void UpdateState(Player player, Police self)
    {
        
        t += Time.deltaTime;

        if (isDashing)
        {
            Dash(self);
            _dashT += t;
            if (_dashT >= DashTime)
            {
                isDashing = false;
                _dashT = 0.0f;
                t = 0.0f;
            }
        }
        else 
        {
            _dashRecoveryT += t;

            if (_dashRecoveryT >= DashRecoveryTime) 
            {
                _dashDirection = (player.transform.position - self.transform.position).normalized;
                _dashRecoveryT = 0.0f;
                t = 0.0f;
                isDashing = true;
            }
        
        }
        self.transform.rotation = Quaternion.LookRotation(_dashDirection);

        if (isDashing)
        {
            animator.ResetTrigger("Stand");
            animator.ResetTrigger("Walk");
            animator.SetTrigger("Run");
        } else
        {
            animator.ResetTrigger("Run");
            animator.ResetTrigger("Walk");
            animator.SetTrigger("Stand");
        }
    }

    // TODO: Account for collisions?
    void Dash(Police self) 
    {
        self.transform.position += _dashDirection * self.BaseMoveSpeed * Time.deltaTime;
    }

    public override void SetSpeed(float speed)
    {
        MoveSpeed = speed * 13f;
    }

}
