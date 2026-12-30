using Godot;

public partial class SanityRecoveryZone : Area3D
{
	[Signal] public delegate void PlayerEnteredEventHandler();
	[Signal] public delegate void PlayerExitedEventHandler();

	[Export] public float RecoveryPerSecond = 12.5f;

	public bool PlayerInside { get; private set; }

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is not CharacterBody3D)
			return;
		PlayerInside = true;
		EmitSignal(SignalName.PlayerEntered);
	}

	private void OnBodyExited(Node3D body)
	{
		if (body is not CharacterBody3D)
			return;
		PlayerInside = false;
		EmitSignal(SignalName.PlayerExited);
	}
}
