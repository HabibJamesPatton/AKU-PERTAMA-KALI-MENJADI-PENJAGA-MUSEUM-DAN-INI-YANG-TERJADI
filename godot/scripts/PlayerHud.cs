using Godot;

public partial class PlayerHud : CanvasLayer
{
	private Label objective;
	private Label counter;
	private Label subtitle;
	private Label flashlightHint;
	private Label interactionHint;
	private ColorRect sanityVignette;
	private Timer subtitleTimer;
	private string itemName;
	private int itemTotal;

	public override void _Ready()
	{
		objective = GetNode<Label>("Objective");
		counter = GetNode<Label>("Counter");
		subtitle = GetNode<Label>("Subtitle");
		flashlightHint = GetNode<Label>("FlashlightHint");
		interactionHint = GetNode<Label>("InteractionHint");
		sanityVignette = GetNode<ColorRect>("SanityVignette");
		subtitleTimer = GetNode<Timer>("SubtitleTimer");
		subtitleTimer.Timeout += HideSubtitle;
	}

	public void SetObjective(string text, string item, int total)
	{
		objective.Text = $"TUJUAN\n{text}";
		itemName = item;
		itemTotal = Mathf.Max(0, total);
		SetCollectedCount(0);
	}

	public void SetCollectedCount(int count)
	{
		counter.Text = $"{itemName} {Mathf.Clamp(count, 0, itemTotal)}/{itemTotal}";
	}

	public void SetSanity(float value)
	{
		float intensity = 1f - value / 100f;
		sanityVignette.SelfModulate = new Color(1f, 1f, 1f, intensity);
		sanityVignette.Visible = intensity > 0f;
	}

	public void ShowSubtitle(string text, double durationSeconds = 4.0)
	{
		if (string.IsNullOrWhiteSpace(text) || durationSeconds <= 0)
		{
			HideSubtitle();
			return;
		}

		subtitle.Text = text;
		subtitle.Show();
		subtitleTimer.Start(durationSeconds);
	}

	private void HideSubtitle()
	{
		subtitleTimer.Stop();
		subtitle.Hide();
		subtitle.Text = "";
	}

	public void SetFlashlightHint(bool isOn)
	{
		flashlightHint.Text = isOn ? "[F] Matikan senter" : "[F] Nyalakan senter";
	}

	public void SetInteractionHint(string text)
	{
		interactionHint.Text = text;
		interactionHint.Visible = text.Length > 0;
	}
}
