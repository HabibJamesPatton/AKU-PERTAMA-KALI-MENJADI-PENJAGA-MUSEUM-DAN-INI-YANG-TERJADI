using Godot;

public partial class Flashlight : Node3D
{
	[Signal] public delegate void ToggledEventHandler(bool isOn);
	[Export] public bool StartsOn = true;
	[Export] public float WallClearance = 0.015f;
	[Export] public float ReturnSpeed = 10f;

	public bool IsOn { get; private set; }
	private SpotLight3D beam;
	private MeshInstance3D lens;
	private Camera3D camera;
	private ShapeCast3D wallCheck;
	private Vector3 restPosition;
	private const float FrontOffset = -0.205f;
	private const float BackOffset = 0.12f;
	private const float CastStartZ = -0.08f;

	public override void _Ready()
	{
		beam = GetNode<SpotLight3D>("Beam");
		lens = GetNode<MeshInstance3D>("Lens");
		camera = GetParent() as Camera3D;
		wallCheck = GetNode<ShapeCast3D>("WallCheck");
		restPosition = Position;
		// Ignore the player capsule, but still detect walls, floors and ceilings.
		for (Node ancestor = GetParent(); ancestor != null; ancestor = ancestor.GetParent())
		{
			if (ancestor is CollisionObject3D collider)
				wallCheck.AddException(collider);
		}
		SetOn(StartsOn);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (camera == null)
			return;

		// Sweep a sphere as wide as the head of the flashlight.
		// Keep the check fixed to the camera so retraction cannot move its origin.
		wallCheck.GlobalTransform = camera.GlobalTransform * new Transform3D(
			Basis.Identity, new Vector3(restPosition.X, restPosition.Y, CastStartZ));
		wallCheck.TargetPosition = new Vector3(0, 0, restPosition.Z + FrontOffset - CastStartZ);
		wallCheck.ForceShapecastUpdate();

		float targetZ = restPosition.Z;
		if (wallCheck.IsColliding())
		{
			float distance = wallCheck.TargetPosition.Length();
			targetZ += distance * (1f - wallCheck.GetClosestCollisionSafeFraction())
				+ Mathf.Max(0f, WallClearance);
		}

		// Retract immediately to stay clear of a wall, then ease back out.
		float nextZ = targetZ > Position.Z ? targetZ : Mathf.Lerp(
			Position.Z, targetZ, 1f - Mathf.Exp(-Mathf.Max(0f, ReturnSpeed) * (float)delta));
		Position = new Vector3(restPosition.X, restPosition.Y, nextZ);

		// If there is no room between the wall and camera, hide the flashlight.
		Visible = nextZ + BackOffset < -camera.Near - 0.01f;
	}

	public void Toggle()
	{
		SetOn(!IsOn);
	}

	public void SetOn(bool isOn)
	{
		IsOn = isOn;
		beam.Visible = isOn;
		lens.Visible = isOn;
		EmitSignal(SignalName.Toggled, isOn);
	}
}
