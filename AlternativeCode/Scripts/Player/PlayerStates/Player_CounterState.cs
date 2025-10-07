using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_CounterState : PlayerEntityState
{
    private Player_Combat playerCombat_;
    private bool hasCounter;
    public Player_CounterState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        playerCombat_ = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();
        startTimer_ = playerCombat_.GetCounterAttackWindow();
        hasCounter = playerCombat_.HandleCounterAttack();
        player_.animator.SetBool("isCounterPerform", hasCounter);
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled_)
        {
            stateMachine_.ChangeState(player_.idleState);
        }
        if (startTimer_ < 0 && !hasCounter)
        {
            stateMachine_.ChangeState(player_.idleState);
        }
    }
}
