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
        if (CurrentState == OnOffEnum.Off)
        {
            CurrentState = OnOffEnum.On;
            _animPlayer.Play("Ativar");
        }
        else
        {
            CurrentState = OnOffEnum.Off;
            _animPlayer.Play("Desativar");
        }

        base.Toggle();
    }


}