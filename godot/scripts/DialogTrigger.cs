using Godot;

public partial class DialogTrigger : Area3D
{
	[Signal] public delegate void TriggeredEventHandler();

	[Export(PropertyHint.MultilineText)] public string Text = "";
	[Export] public bool OneShot = true;

	public bool HasTriggered { get; private set; }

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is not CharacterBody3D)
			return;
		if (OneShot && HasTriggered)
			return;
		HasTriggered = true;
		EmitSignal(SignalName.Triggered);
		GD.Print($"[Dialog Lantai 2] {Text}");
	}
}
