using Godot;
using Globals;

public partial class Menu : Control
{
    
    [Export] private Button _hostButton;
    [Export] private Button _joinButton;
    [Export] private LineEdit _codeLine;
    [Export] private LineEdit _nameLine;

    public override void _Ready()
    {
        _hostButton.Connect(Button.SignalName.Pressed, Callable.From(OnHostPressed));
        _joinButton.Connect(Button.SignalName.Pressed, Callable.From(OnJoinPressed));

        if(NetworkManager.Instance.CurrentConnectionType == ConnectionType.Local)
        {
            _codeLine.Visible = false;
            _nameLine.Visible = true;
        }
        else if(NetworkManager.Instance.CurrentConnectionType == ConnectionType.Local)
        {
            _codeLine.Visible = true;
            _nameLine.Visible = false;
        }
    }

    private void OnHostPressed()
    {
        //Criar o Lobby
    
        if(!VerifyName() && NetworkManager.Instance.CurrentConnectionType == ConnectionType.Local) return;
        NetworkManager.Instance.CreateHostPeer(); 
        GetTree().ChangeSceneToFile("res://scenes//chat//chat.tscn");
    }

    private void OnJoinPressed()
    {   
        if(VerifyName() || VerifyRoomCodeTemplate())
        {
            //Entrar em um Lobby
            NetworkManager.Instance.CreateClientPeer(_codeLine.Text);
            GetTree().ChangeSceneToFile("res://scenes//chat//chat.tscn");
        }
    }

    private bool VerifyRoomCodeTemplate()
    {   
        
        if(_codeLine.Visible)
        {
            string roomCodeClean = _codeLine.Text.Trim();
            if(roomCodeClean.Length == LobbyManager.Instance.LengthRoomCode) return true;
        }

        _codeLine.Clear();
        return false;
    }

    private bool VerifyName()
    {
        if(_nameLine.Visible && _nameLine.Text.Trim() != "")
        {
            SteamManager.Instance.SteamName = _nameLine.Text;
            return true;
        }

        return false;
    }


}
