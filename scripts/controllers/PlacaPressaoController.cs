using Godot;
using System.Collections.Generic;

public partial class PlacaPressaoController : OnOffTriggerTimeArea
{
    private AnimationPlayer _animPlayer;

    private readonly HashSet<Node2D> _bodies = new();

    public override void _Ready()
    {
        base._Ready();

        _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");

        CurrentState = OnOffEnum.Off;

        _animPlayer.Play("Rest");
        _animPlayer.Advance(0);

        BodyEntered += OnWeightEntered;
        BodyExited += OnWeightExited;
    }

    public override void _Process(double delta)
    {
        // A placa não utiliza interação manual.
    }

    private void OnWeightEntered(Node2D body)
    {
        if (body is not Player && body is not RigidBody2D)
            return;

        _bodies.Add(body);

        UpdateState();
    }

    private void OnWeightExited(Node2D body)
    {
        if (_bodies.Remove(body))
        {
            UpdateState();
        }
    }

    private void UpdateState()
    {
        bool possuiPeso = _bodies.Count > 0;

        OnOffEnum newState = possuiPeso
            ? OnOffEnum.On
            : OnOffEnum.Off;

        if (CurrentState == newState)
            return;

        CurrentState = newState;

        if (CurrentState == OnOffEnum.On)
        {
            _animPlayer.Play("Ativando");
        }
        else
        {
            _animPlayer.Play("Desativando");
        }

        GD.Print($"Placa {Id}: {CurrentState}");

        base.Toggle();
    }
}