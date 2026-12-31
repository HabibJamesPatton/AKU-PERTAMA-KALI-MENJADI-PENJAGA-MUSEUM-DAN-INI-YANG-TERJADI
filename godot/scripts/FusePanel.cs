using Godot;

public partial class FusePanel : StaticBody3D, IPlayerInteractable
{
	[Export] public FloorOnePuzzle Puzzle;
	[Export] public PackedScene FuseModel;

	private Node3D slots;
	private bool installing;

	public override void _Ready()
	{
		slots = GetNode<Node3D>("Slots");
	}

	public string GetInteractionHint()
	{
		if (Puzzle == null)
			return "";
		if (installing)
			return "Memasang sekring...";
		if (Puzzle.IsPowerRestored)
			return "Daya sudah pulih";
		if (Puzzle.Carried == 0)
			return "Cari sekring untuk panel";

		return $"[E] Pasang sekring ({Puzzle.Installed}/{FloorOnePuzzle.RequiredFuses})";
	}

	public void Interact(Player player)
	{
		if (installing || Puzzle == null || Puzzle.Carried == 0 || Puzzle.IsPowerRestored)
			return;

		var slot = slots.GetChild<Marker3D>(Puzzle.Installed);
		var fuse = FuseModel.Instantiate<Node3D>();
		slot.AddChild(fuse);
		fuse.Position = new Vector3(0, 0, 0.15f);
		installing = true;

		Tween tween = CreateTween();
		tween.TweenProperty(fuse, "position", Vector3.Zero, 0.28)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);
		tween.Finished += () =>
		{
			installing = false;
			if (!Puzzle.TryInstallFuse(player))
				fuse.QueueFree();
		};
	}
}
