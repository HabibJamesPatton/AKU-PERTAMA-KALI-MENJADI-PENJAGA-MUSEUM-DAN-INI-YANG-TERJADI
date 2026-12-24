using Godot;

public partial class Player : CharacterBody3D
{
	[Export] public float WalkSpeed = 3.5f;
	[Export] public float SprintSpeed = 5.5f;
	[Export] public float JumpVelocity = 4.5f;
	[Export] public float Gravity = 9.8f;
	[Export] public float Sensitivity = 0.12f;

	private Node3D head;
	private float pitch;
	public Flashlight Flashlight { get; private set; }
	private Label flashlightHint;

	public override void _Ready()
	{
		// Floor detection must use the same vertical axis as gravity and jumping.
		UpDirection = Vector3.Up;
		head = GetNode<Node3D>("Head");
		Flashlight = GetNode<Flashlight>("Head/Camera3D/Flashlight");
		flashlightHint = GetNode<Label>("HUD/FlashlightHint");
		Flashlight.Toggled += UpdateFlashlightHint;
		UpdateFlashlightHint(Flashlight.IsOn);
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton button && button.Pressed &&
			button.ButtonIndex == MouseButton.Left &&
			Input.MouseMode == Input.MouseModeEnum.Visible)
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
			GetViewport().SetInputAsHandled();
			return;
		}

		if (@event.IsActionPressed("flashlight_toggle") &&
			Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			Flashlight.Toggle();
			GetViewport().SetInputAsHandled();
		}

		if (@event is InputEventMouseMotion mouse &&
			Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			RotateY(Mathf.DegToRad(-mouse.Relative.X * Sensitivity));

			pitch = Mathf.Clamp(
				pitch - mouse.Relative.Y * Sensitivity, -80f, 80f
			);

			head.Rotation = new Vector3(Mathf.DegToRad(pitch), 0, 0);
		}

		if (@event.IsActionPressed("ui_cancel"))
			Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	private void UpdateFlashlightHint(bool isOn)
	{
		flashlightHint.Text = isOn ? "[F] Matikan senter" : "[F] Nyalakan senter";
	}
	
	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
			velocity.Y -= Gravity * (float)delta;

		if (Input.IsActionJustPressed("jump") && IsOnFloor())
			velocity.Y = JumpVelocity;

		float speed = Input.IsActionPressed("sprint")
			? SprintSpeed : WalkSpeed;

		Vector2 input = Input.GetVector(
			"move_left", "move_right", "move_forward", "move_back"
		);

		Vector3 direction =
			(Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();

		velocity.X = direction.X * speed;
		velocity.Z = direction.Z * speed;

		Velocity = velocity;
		MoveAndSlide();
	}
}
