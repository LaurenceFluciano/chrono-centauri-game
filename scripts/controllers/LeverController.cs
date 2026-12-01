using Godot;
using System;

public partial class LeverController : OnOffTriggerTimeArea 
{
    private AnimationPlayer _animPlayer;

    
    public override void _Ready()
    {
        base._Ready();
        _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        if (CurrentState == OnOffEnum.Off)
            _animPlayer.Play("RESET");
        else
            _animPlayer.Play("Ativado");
        
        _animPlayer.Seek(0, true);
    }


    public override void Toggle()
    {
        GD.Print($"Toggle chamado: {CurrentState}");

        if (CurrentState == OnOffEnum.Off)
        {
            CurrentState = OnOffEnum.On;
            _animPlayer.Play("Ativar");
        }

        base.Toggle();

        CreateTween().TweenCallback(Callable.From(() =>
        {

            CurrentState = OnOffEnum.Off;
            _animPlayer.Play("Desativar");

        })).SetDelay(LevelManager.Instance.TransactionDuration);
    }


}