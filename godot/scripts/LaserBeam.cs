using Godot;

public partial class LaserBeam : Node3D
{
	[Signal] public delegate void PlayerTouchedEventHandler(bool touched);

	[Export] public float Length = 4f;
	[Export] public float Thickness = 0.04f;

	public bool IsTriggered { get; private set; }

	private RayCast3D ray;
	private MeshInstance3D beam;
	private Area3D sensor;
	private CollisionShape3D sensorShape;
	private bool applied;

	public override void _Ready()
	{
		ray = GetNode<RayCast3D>("RayCast3D");
		beam = GetNode<MeshInstance3D>("Beam");
		sensor = GetNode<Area3D>("Area3D");
		sensorShape = sensor.GetNode<CollisionShape3D>("CollisionShape3D");

		sensor.BodyEntered += OnBodyEntered;
		sensor.BodyExited += OnBodyExited;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (applied)
			return;
		applied = true;

		float actualLength = Length;
		ray.TargetPosition = new Vector3(0, 0, -Length);
		ray.ForceRaycastUpdate();
		if (ray.IsColliding())
			actualLength = Mathf.Max(0.05f, ray.GetCollisionPoint().DistanceTo(ray.GlobalPosition));

		if (beam.Mesh is BoxMesh mesh)
			mesh.Size = new Vector3(Thickness, Thickness, actualLength);
		beam.Position = new Vector3(0, 0, -actualLength * 0.5f);

		if (sensorShape.Shape is BoxShape3D shape)
			shape.Size = new Vector3(Thickness * 2f, Thickness * 2f, actualLength);
		sensorShape.Position = new Vector3(0, 0, -actualLength * 0.5f);

		ray.Enabled = false;
		SetPhysicsProcess(false);
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is not CharacterBody3D)
			return;
		IsTriggered = true;
		EmitSignal(SignalName.PlayerTouched, true);
		GD.Print($"[Laser] Pemain tersentuh: {Name}");
	}

	private void OnBodyExited(Node3D body)
	{
		if (body is not CharacterBody3D)
			return;
		IsTriggered = false;
		EmitSignal(SignalName.PlayerTouched, false);
	}
}
