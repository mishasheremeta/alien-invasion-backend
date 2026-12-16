using Godot;

public partial class PauseMenu : CanvasLayer
{
	[Export(PropertyHint.File, "*.tscn")] public string MainMenu = "res://menu.tscn";

	private Control _root;
	private Input.MouseModeEnum _oldMouse;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always; // працює під час паузи
		Layer = 10;

		_root = new ColorRect { Color = new Color(0, 0, 0, 0.7f), Visible = false };
		AddChild(_root);
		_root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

		var center = new CenterContainer();
		_root.AddChild(center);
		center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

		var box = new VBoxContainer { CustomMinimumSize = new Vector2(300, 0) };
		box.AddThemeConstantOverride("separation", 15);
		center.AddChild(box);

		AddButton(box, "Продовжити", Toggle);
		AddButton(box, "Почати заново", () =>
		{
			GetTree().Paused = false;
			GetTree().ReloadCurrentScene();
		});
		AddButton(box, "Головне меню", () =>
		{
			GetTree().Paused = false;
			GetTree().ChangeSceneToFile(MainMenu);
		});
		AddButton(box, "Вийти з гри", () => GetTree().Quit());
	}

	private void AddButton(VBoxContainer box, string text, System.Action action)
	{
		var button = new Button { Text = text, CustomMinimumSize = new Vector2(0, 50) };
		button.Pressed += action;
		box.AddChild(button);
	}

	private void Toggle()
	{
		bool open = !_root.Visible;
		_root.Visible = open;
		GetTree().Paused = open;

		if (open)
		{
			_oldMouse = Input.MouseMode;
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		else
		{
			Input.MouseMode = _oldMouse;
		}
	}

	public override void _Input(InputEvent e)
	{
		if (e.IsActionPressed("ui_cancel"))
		{
			Toggle();
			GetViewport().SetInputAsHandled();
		}
	}
}
