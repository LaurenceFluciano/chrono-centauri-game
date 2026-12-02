using Godot;

public partial class Box : TimeArea
{
    [Export] public RigidBody2D Body;
    [Export] public float MoveSpeed = 60f;

    private bool PlayerInside = false;

    private Vector2 _spawnPosition;

    public override void _Ready()
    {
        base._Ready();

        _spawnPosition = Body.GlobalPosition;

        Body.LockRotation = true;

        // DEBUG
        Body.Freeze = false;
        Body.Sleeping = false;
        Body.CanSleep = false;
        Body.GravityScale = 1f;
        Body.ProcessMode = ProcessModeEnum.Always;

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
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

        PlayerInside = false;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (PlayerInside && Input.IsActionPressed("Interagir"))
        {
            float direction = Input.GetAxis("Esquerda", "Direita");

            Body.LinearVelocity = new Vector2(
                direction * MoveSpeed,
                Body.LinearVelocity.Y
            );
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            PlayerInside = true;
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is Player)
        {
            PlayerInside = false;
        }
    }
}