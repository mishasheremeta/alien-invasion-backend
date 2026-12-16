using Godot;

public partial class Prologue : Control
{
	[Export(PropertyHint.File, "*.tscn")] public string NextScene = "res://world/map.tscn";
	[Export] public Font TextFont;
	[Export] public float Speed = 30f; // символів за секунду

	private readonly string[] _pages =
	{
		"Земля...\nПросте слово, яким описують те, на чому зазвичай стоять.\nА також — нашу планету.",
		"Ми думаємо, що вона наша за правом.\nМи думаємо так, бо живемо тут. Живемо вже мільйони років.",
		"Але, на жаль, не тільки ми вважаємо цю планету нашою.\nВони прийшли забрати наш дім.",
		"Хтось тікав, хтось боровся, а хтось просто змирився.",
		"Ти втратив усе: сім'ю, дім, близьких і навіть власні спогади...\nАле я вірю. Я — ВЕЛИКИЙ ПЕДРО — вірю, що ти обереш правильний шлях.",
		"Іди. Іди у цей похмурий, залитий кров'ю світ.\nВеликий ПЕДРО завжди на твоєму боці."
	};

	private int _page;
	private Label _label;
	private Tween _tween;

	public override void _Ready()
	{
		SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		var bg = new ColorRect { Color = Colors.Black };
		AddChild(bg);
		bg.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		_label = new Label
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			AutowrapMode = TextServer.AutowrapMode.WordSmart
		};
		AddChild(_label);
		_label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect, LayoutPresetMode.Minsize, 80);
		_label.AddThemeFontSizeOverride("font_size", 36);
		if (TextFont != null)
			_label.AddThemeFontOverride("font", TextFont);

		ShowPage();
	}

	private void ShowPage()
	{
		_label.Text = _pages[_page];
		_label.VisibleRatio = 0f;
		_tween = CreateTween();
		_tween.TweenProperty(_label, "visible_ratio", 1.0f, _pages[_page].Length / Speed);
	}

	public override void _Input(InputEvent e)
	{
		if (e.IsActionPressed("ui_cancel")) // Esc пропускає пролог
		{
			GetTree().ChangeSceneToFile(NextScene);
			return;
		}

		bool click = e is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left };
		if (!click && !e.IsActionPressed("ui_accept"))
			return;

		if (_label.VisibleRatio < 1f)
		{
			_tween.Kill();
			_label.VisibleRatio = 1f;
		}
		else if (_page < _pages.Length - 1)
		{
			_page++;
			ShowPage();
		}
		else
		{
			GetTree().ChangeSceneToFile(NextScene);
		}
	}
}
