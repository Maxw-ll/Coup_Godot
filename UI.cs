using Godot;
using Globals;

public partial class UI : Control
{
    

    [Export]
    private Button _button;

    public override void _Ready()
    {
        _button.Connect(Button.SignalName.Pressed, Callable.From(OnButtonPressed));
    }

    private void OnButtonPressed()
    {
        LobbyManager.Instance.CreateLobby();
    }



}
