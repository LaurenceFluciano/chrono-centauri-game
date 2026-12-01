using Godot;

public partial class Box : TimeArea
{
    [Export] public RigidBody2D Body;
    [Export] public float MoveSpeed = 60f;

    private bool PlayerInside = false;

    public override void _Ready()
    {
        base._Ready();

        Body.LockRotation = true;

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (PlayerInside && Input.IsActionPressed("Interagir"))
        {
            float direction = Input.GetAxis("ui_left", "ui_right");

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