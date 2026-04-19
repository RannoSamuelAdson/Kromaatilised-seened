using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public abstract class PoliceState
{
    public Animator animator;

    public float MoveSpeed = 1f;

    // Each state chases the player in its own way.
    abstract public void UpdateState(Player player, Police self);

    abstract public void SetSpeed(float speed);
}
