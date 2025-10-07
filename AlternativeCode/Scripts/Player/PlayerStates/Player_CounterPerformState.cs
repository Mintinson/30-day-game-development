using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_CounterPerformState : PlayerEntityState
{
    public Player_CounterPerformState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName) { }
}
