using Godot;

public partial class Hazard : TimeArea
{
    [Export] public bool CanDestroyBox = false;

    public override void _Ready()
    {
        base._Ready();

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            LevelManager.Instance?.RequestEraChange(
                LevelManager.Instance.InitialEra
            );

            player.Respawn();
        }
        else if (body is RigidBody2D)
        {
            foreach (Node child in body.GetChildren())
            {
                if (child is Box box && CanDestroyBox)
                {
                    box.CallDeferred(nameof(Box.Respawn));
                    break;
                }
            }
        }
    }
}