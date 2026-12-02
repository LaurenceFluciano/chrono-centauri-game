using Godot;

public partial class TimeHUD : CanvasLayer
{
    [Export] public TextureRect HudTexture;

    [Export] public Texture2D TexturePast;
    [Export] public Texture2D TexturePresent;
    [Export] public Texture2D TextureFuture;

    [Export] public TextureRect PastLight;
    [Export] public TextureRect PresentLight;
    [Export] public TextureRect FutureLight;

    public override void _Ready()
    {
        Visible = false;

        LevelManager.Instance.OnEraChanged += OnEraChanged;

        OnEraChanged(LevelManager.Instance.CurrentEra);
    }

    public override void _Process(double delta)
    {
        Visible = Player.Instance != null &&
                  Player.Instance.GauntletTime != null;
    }

    public override void _ExitTree()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnEraChanged -= OnEraChanged;
        }
    }

    private void OnEraChanged(Era era)
{
        HudTexture.Texture = era switch
        {
            Era.Past => TexturePast,
            Era.Present => TexturePresent,
            Era.Future => TextureFuture,
            _ => TexturePresent
        };

        PastLight.Visible = era == Era.Past;
        PresentLight.Visible = era == Era.Present;
        FutureLight.Visible = era == Era.Future;
    }
}