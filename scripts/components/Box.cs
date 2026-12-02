using Godot;

public partial class Box : TimeArea
{
    [Export] public RigidBody2D Body;
    [Export] public float MoveSpeed = 60f;

    private Vector2 _spawnPosition;

    public override void _Ready()
    {
        base._Ready();

        _spawnPosition = Body.GlobalPosition;

        Body.LockRotation = true;
        Body.Freeze = false;
        Body.Sleeping = false;
        Body.CanSleep = false;
        Body.GravityScale = 1f;
    }

    public void Respawn()
    {
        GD.Print($"RESPAWN DA CAIXA: {Body.GlobalPosition}");

        Body.SetDeferred(
            Node2D.PropertyName.GlobalPosition,
            _spawnPosition
        );

        Body.LinearVelocity = Vector2.Zero;
        Body.AngularVelocity = 0f;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Monitoring)
            return;

        if (!Input.IsActionPressed("Interagir"))
            return;

        foreach (Node2D body in GetOverlappingBodies())
        {
            if (body is Player)
            {
                float direction = Input.GetAxis(
                    "Esquerda",
                    "Direita"
                );

                Body.LinearVelocity = new Vector2(
                    direction * MoveSpeed,
                    Body.LinearVelocity.Y
                );

                break;
            }
        }
    }
}