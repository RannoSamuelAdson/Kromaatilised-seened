using System.Collections;
using UnityEngine;

public class PoliceStateDash : PoliceState
{

    public float MoveSpeed = 12f;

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

    }

    // TODO: Account for collisions?
    void Dash(Police self) 
    {
        self.transform.position += _dashDirection * self.BaseMoveSpeed * Time.deltaTime;
    }

}
