using Godot;

public partial class SealKeyPickup : Area3D, IPlayerInteractable
{
	[Export] public SealKeyProgress.KeyVariant Variant;
	[Export] public SealKeyProgress Progress;

	public string GetInteractionHint()
	{
		return Progress != null && !Progress.HasKey(Variant) ? "[E] Ambil kunci segel" : "";
	}

	public void Interact(Player player)
	{
		if (Progress == null || !Progress.TryCollect(Variant, player))
			return;

		QueueFree();
	}
}
