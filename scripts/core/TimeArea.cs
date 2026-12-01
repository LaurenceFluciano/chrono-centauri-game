using Godot;

public partial class TimeArea : Area2D
{
    [Export] public EraMask AllowedEras { get; set; } = EraMask.AllEras;

    [Export] public Texture2D TexturePast { get; set; }
    [Export] public Texture2D TexturePresent { get; set; }
    [Export] public Texture2D TextureFuture { get; set; }

    [Export] public Sprite2D Sprite { get; set; }

    public override void _Ready()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnEraChanged += OnEraChanged;
            OnEraChanged(LevelManager.Instance.CurrentEra);
        }
    }

    public override void _ExitTree()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnEraChanged -= OnEraChanged;
        }
    }

    private void OnEraChanged(Era newEra)
    {
        bool isVisibleInEra = newEra switch
        {
            Era.Past => AllowedEras.HasFlag(EraMask.Past),
            Era.Present => AllowedEras.HasFlag(EraMask.Present),
            Era.Future => AllowedEras.HasFlag(EraMask.Future),
            _ => false
        };

        Visible = isVisibleInEra;

        Monitoring = isVisibleInEra;
        Monitorable = isVisibleInEra;

        if (isVisibleInEra && Sprite != null)
        {
            UpdateTexture(newEra);
        }
    }

    private void UpdateTexture(Era currentEra)
    {
        Texture2D targetTexture = currentEra switch
        {
            Era.Past => TexturePast,
            Era.Present => TexturePresent,
            Era.Future => TextureFuture,
            _ => null
        };

        if (targetTexture != null)
        {
            Sprite.Texture = targetTexture;
        }
    }
}