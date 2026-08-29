using Godot;
using Globals;

public partial class MainMenu : Control
{
    [Export]
    private Button _ConnectionLocalButton;

    [Export]
    private Button _ConnectionSteamButton;

    public override void _Ready()
    {
        _ConnectionLocalButton.Connect(Button.SignalName.Pressed, Callable.From(OnLocalConnectionPressed));
        _ConnectionSteamButton.Connect(Button.SignalName.Pressed, Callable.From(OnSteamConnectionPressed));
    }

    private void OnLocalConnectionPressed()
    {
        NetworkManager.Instance.SetCurrentConnectionType(ConnectionType.Local);
        ChangeMenuScene();
    }

    private void OnSteamConnectionPressed()
    {
        NetworkManager.Instance.SetCurrentConnectionType(ConnectionType.Steam);
        ChangeMenuScene();
    }

    private void ChangeMenuScene()
    {
        GetTree().ChangeSceneToFile("res://scenes//menus//menu.tscn");
    }

}
