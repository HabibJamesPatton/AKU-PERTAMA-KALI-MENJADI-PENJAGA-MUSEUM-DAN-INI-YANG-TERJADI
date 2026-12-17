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

	public override void _Ready()
	{
		head = GetNode<Node3D>("Head");
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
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
