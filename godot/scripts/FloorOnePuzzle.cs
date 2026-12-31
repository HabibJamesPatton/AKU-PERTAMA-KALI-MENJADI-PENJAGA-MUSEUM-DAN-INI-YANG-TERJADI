using Godot;

public partial class FloorOnePuzzle : Node
{
	[Signal] public delegate void PowerRestoredEventHandler();

	public const int RequiredFuses = 3;

	public int Collected { get; private set; }
	public int Installed { get; private set; }
	public int Carried => Collected - Installed;
	public bool IsPowerRestored => Installed == RequiredFuses;

	public bool TryCollectFuse(Player player)
	{
		if (Collected >= RequiredFuses)
			return false;

		Collected++;
		UpdateHud(player);
		return true;
	}

	public bool TryInstallFuse(Player player)
	{
		if (Carried == 0 || IsPowerRestored)
			return false;

		Installed++;
		UpdateHud(player);
		if (IsPowerRestored)
			EmitSignal(SignalName.PowerRestored);
		return true;
	}

	private void UpdateHud(Player player)
	{
		string objective;
		if (IsPowerRestored)
			objective = "Daya pulih. Akses tangga terbuka";
		else if (Carried > 0)
			objective = $"Pasang sekring di panel ({Installed}/{RequiredFuses} terpasang)";
		else
			objective = $"Cari {RequiredFuses - Collected} sekring yang tersisa";

		player.Hud.SetObjective(objective, "Sekring", RequiredFuses);
		player.Hud.SetCollectedCount(Collected);
	}
}
