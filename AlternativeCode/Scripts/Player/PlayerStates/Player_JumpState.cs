public class Player_JumpState : Player_AirState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();

        player_.SetVelocity(yVel: player_.jumpForce);
    }
    public override void Update()
    {
        base.Update();

        // prevent enter falling state if we are in jump attack state
        if (player_.rb.velocity.y < -0.1f && stateMachine_.currentState != player_.jumpAttackState)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
    }
}
