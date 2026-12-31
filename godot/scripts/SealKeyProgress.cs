using Godot;
using System.Collections.Generic;

public partial class SealKeyProgress : Node
{
	public enum KeyVariant { K1, K2, K3, K4 }

	private readonly HashSet<KeyVariant> collected = new();

	public bool HasKey(KeyVariant variant) => collected.Contains(variant);

	public bool TryCollect(KeyVariant variant, Player player)
	{
		if (!collected.Add(variant))
			return false;

		player.Hud.SetCollectedCount(collected.Count);
		return true;
	}
}
