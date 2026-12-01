using Godot;

public partial class BlastDoor : TimeEntity
{
    [Export]
    public BlastDoorState CurrentState = BlastDoorState.Disabled;

    [Export] public int OpenId = -1;
    [Export] public int ActivateId = -1;

    [Export] private OnOffEventAggregator _eventAgreggator;
    [Export] private AnimationPlayer _animPlayer;
    [Export] private CollisionShape2D _doorCollision;

    private bool _isAnimating = false;

    public bool IsOpen =>
        CurrentState == BlastDoorState.ActiveOpen ||
        CurrentState == BlastDoorState.DisabledOpen;

    public bool IsActive =>
        CurrentState == BlastDoorState.Active ||
        CurrentState == BlastDoorState.ActiveOpen;

    public override void _Ready()
    {
        base._Ready();

        if (_eventAgreggator != null)
        {
            _eventAgreggator.OnEvent += HandleInteract;
        }

        if (_animPlayer != null)
        {
            _animPlayer.AnimationFinished += OnAnimationFinished;
        }

        UpdateState();
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        if (_eventAgreggator != null)
        {
            _eventAgreggator.OnEvent -= HandleInteract;
        }

        if (_animPlayer != null)
        {
            _animPlayer.AnimationFinished -= OnAnimationFinished;
        }
    }

    private void HandleInteract(object sender, OnOffEventArgs eventArgs)
    {
        if (eventArgs.Id == ActivateId)
        {
            SetActive(eventArgs.State == OnOffEnum.On);
            return;
        }

        if (eventArgs.Id == OpenId)
        {
            if (eventArgs.State == OnOffEnum.On)
                Open();
            else
                Close();
        }
    }

    public void Open()
    {
        if (!IsActive || IsOpen)
            return;

        CurrentState = BlastDoorState.ActiveOpen;

        _isAnimating = true;

        _animPlayer.Play("open");
    }

    public void Close()
    {
        if (!IsActive || !IsOpen)
            return;

        CurrentState = BlastDoorState.Active;

        _isAnimating = true;

        _doorCollision.SetDeferred(
            CollisionShape2D.PropertyName.Disabled,
            false
        );

        _animPlayer.Play("close");
    }

    public void SetActive(bool active)
    {
        CurrentState = active
            ? (IsOpen ? BlastDoorState.ActiveOpen : BlastDoorState.Active)
            : (IsOpen ? BlastDoorState.DisabledOpen : BlastDoorState.Disabled);

        if (!_isAnimating)
        {
            UpdateState();
        }
    }

    private void OnAnimationFinished(StringName animationName)
    {
        if (animationName != "open" && animationName != "close")
            return;

        _isAnimating = false;
        UpdateState();
    }

    private void UpdateState()
    {
        _doorCollision.SetDeferred("disabled", IsOpen);

        string animation = CurrentState switch
        {
            BlastDoorState.Active => "active",
            BlastDoorState.ActiveOpen => "active_open",
            BlastDoorState.Disabled => "disabled",
            BlastDoorState.DisabledOpen => "disabled_open",
            _ => "disabled"
        };

        _animPlayer.Play(animation);
    }
}

