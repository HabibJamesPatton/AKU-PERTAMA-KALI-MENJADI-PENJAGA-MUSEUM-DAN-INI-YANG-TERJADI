using Godot;

public partial class Player : CharacterBody3D
{
	public enum MuseumFloor { Lantai1, Lantai2 }

	[Export] public float WalkSpeed = 3.5f;
	[Export] public float SprintSpeed = 5.5f;
	[Export] public float JumpVelocity = 4.5f;
	[Export] public float Gravity = 9.8f;
	[Export] public float Sensitivity = 0.12f;
	[Export] public MuseumFloor Floor = MuseumFloor.Lantai1;
	[Export] public Marker3D Checkpoint;
	[Export(PropertyHint.Range, "0,100,1")] public float InitialSanity = 100f;

	private Node3D head;
	private RayCast3D interactionRay;
	private bool interactionRequested;
	private float pitch;
	public Flashlight Flashlight { get; private set; }
	public PlayerHud Hud { get; private set; }
	public float Sanity { get; private set; }

	public override void _Ready()
	{
		// Floor detection must use the same vertical axis as gravity and jumping.
		UpDirection = Vector3.Up;
		head = GetNode<Node3D>("Head");
		interactionRay = GetNode<RayCast3D>("Head/Camera3D/InteractionRay");
		interactionRay.AddException(this);
		Flashlight = GetNode<Flashlight>("Head/Camera3D/Flashlight");
		Hud = GetNode<PlayerHud>("HUD");
		Flashlight.Toggled += Hud.SetFlashlightHint;
		Hud.SetFlashlightHint(Flashlight.IsOn);

		if (Floor == MuseumFloor.Lantai2)
			Hud.SetObjective("Cari empat kunci segel", "Kunci segel", 4);
		else
			Hud.SetObjective("Cari tiga sekring untuk memulihkan daya", "Sekring", 3);

		SetSanity(InitialSanity);
		RespawnAtCheckpoint();
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public void SetSanity(float value)
	{
		Sanity = Mathf.Clamp(value, 0f, 100f);
		Hud?.SetSanity(Sanity);
	}

	public GodotObject GetInteractionCollider()
	{
		return interactionRay.IsColliding() ? interactionRay.GetCollider() : null;
	}

	public void TryInteract()
	{
		interactionRay.ForceRaycastUpdate();
		if (GetInteractionCollider() is IPlayerInteractable target)
			target.Interact(this);
	}

	public void RespawnAtCheckpoint()
	{
		if (!GodotObject.IsInstanceValid(Checkpoint))
			return;

		GlobalPosition = Checkpoint.GlobalPosition;
		GlobalRotation = new Vector3(0, Checkpoint.GlobalRotation.Y, 0);
		Velocity = Vector3.Zero;
		pitch = 0f;
		head.Rotation = Vector3.Zero;
		SetSanity(InitialSanity);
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

		if (@event.IsActionPressed("interact") &&
			Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			interactionRequested = true;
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

		if (interactionRequested)
		{
			interactionRequested = false;
			TryInteract();
		}

		string hint = GetInteractionCollider() is IPlayerInteractable target
			? target.GetInteractionHint() : "";
		Hud.SetInteractionHint(hint);
	}
}
