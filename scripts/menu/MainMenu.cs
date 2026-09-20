using Godot;
using Globals;

public partial class MainMenu : Control
{
    [Export]
    private Button _connectionLocalButton;

    [Export]
    private Button _connectionSteamButton;

    public override void _Ready()
    {   
        _connectionLocalButton.Pressed += OnLocalConnectionPressed;
        _connectionSteamButton.Pressed += OnSteamConnectionPressed;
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
