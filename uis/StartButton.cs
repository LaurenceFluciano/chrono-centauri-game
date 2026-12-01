using Godot;

public partial class StartButton : TextureButton
{
    public override void _Ready()
    {
        GD.Print("StartButton inicializado!");

        MouseEntered += () => GD.Print("Mouse sobre o botão!");
        MouseExited += () => GD.Print("Mouse saiu do botão!");

        Pressed += OnButtonPressed;
    }
    
    private void OnButtonPressed()
    {
        GD.Print("BOTÃO PRESSIONADO!");

        Error result = GetTree().ChangeSceneToFile(
            "res://levels/lvl_1.tscn"
        );

        GD.Print($"Resultado: {result}");
    }
}