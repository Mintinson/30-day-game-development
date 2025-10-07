using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_StunnedState : EnemyEntityState
{
    public Enemy_StunnedState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName) { }

    public override void Enter()
    {
        base.Enter();

        startTimer_ = enemy_.stunnedDuration;
        enemy_.rb.velocity = new Vector2(
            enemy_.stunnedVelocity.x * (enemy_.faceRight_ ? -1 : 1),
            enemy_.stunnedVelocity.y
        );
    }

    public override void Update()
    {
        base.Update();

        if (startTimer_ < 0)
        {
            stateMachine_.ChangeState(enemy_.battleState);
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}
