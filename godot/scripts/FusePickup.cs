using Godot;

public partial class FusePickup : Area3D, IPlayerInteractable
{
	[Export] public FloorOnePuzzle Puzzle;

	private bool collected;

	public string GetInteractionHint()
	{
		return !collected && Puzzle != null ? "[E] Ambil sekring" : "";
	}

	public void Interact(Player player)
	{
		if (collected || Puzzle == null || !Puzzle.TryCollectFuse(player))
			return;

		collected = true;
		Hide();
		QueueFree();
	}
}
