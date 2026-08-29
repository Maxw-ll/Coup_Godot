using Globals;
using Godot;

public partial class Chat : Control
{
    
    [Export] private RichTextLabel _chatBox;
    [Export] private TextEdit _chatMessage;
    [Export] private Button _sendButton;

    private string _messageToSend;
    
    public override void _Ready()
    {
        _sendButton.Connect(Button.SignalName.Pressed, Callable.From(OnSendButtonPressed));
        NetworkManager.Instance.Connect(NetworkManager.SignalName.MessageReceive, Callable.From<string>(OnMessageReceive));
    }

    public override void _Process(double delta)
    {
        if(Input.IsKeyPressed(Key.Enter))
        {
            SendMessageToNetwork();
        }
    }


    private void OnSendButtonPressed()
    {   
        SendMessageToNetwork();
    }

    private void SendMessageToNetwork()
    {   
        _messageToSend = _chatMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(_messageToSend)) return;

        NetworkManager.Instance.SendMessage(_messageToSend);
        _chatMessage.Clear();
        _chatMessage.GrabFocus();
    }


    private void OnMessageReceive(string msg)
    {
        _chatBox.Text += $"{msg} \n";
    }

}
