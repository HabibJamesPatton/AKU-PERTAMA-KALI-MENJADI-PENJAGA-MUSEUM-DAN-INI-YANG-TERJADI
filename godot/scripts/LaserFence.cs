using Godot;

public partial class LaserFence : Node3D
{
	[Export] public PackedScene BeamScene;
	[Export] public float FenceLength = 9.75f;
	[Export] public float FenceHeight = 3.5f;
	[Export] public float GapCenter = 0f;
	[Export] public float GapWidth = 1.4f;
	[Export] public float BeamSpacing = 0.7f;

	public override void _Ready()
	{
		if (BeamScene == null)
			return;

		float half = FenceLength * 0.5f;
		for (float z = -half; z <= half + 0.001f; z += BeamSpacing)
		{
			if (Mathf.Abs(z - GapCenter) < GapWidth * 0.5f)
				continue;

			var beam = BeamScene.Instantiate<LaserBeam>();
			beam.Name = $"Laser_Vertical_{z:0.00}";
			beam.Length = FenceHeight;
			beam.Position = new Vector3(0, 0.05f, z);
			beam.Rotation = new Vector3(Mathf.Pi * 0.5f, 0, 0);
			AddChild(beam);
		}
	}
}
