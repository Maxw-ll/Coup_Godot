using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;

namespace Globals;
public partial class NetworkManager : Node
{

    public static NetworkManager Instance {get; private set;}

    private MultiplayerPeer _peer;

    private bool _isHost = false;

    public ConnectionType CurrentConnectionType {get; private set;}

    private string _ipLocal = "127.0.0.1";
    private int _portaLocal = 7777;

    [Signal]
    public delegate void MessageReceiveEventHandler(long peerId,string msg);
    [Signal]
    public delegate void HostCreatedEventHandler(string playerName);

    public override void _Ready()
    {
        Instance = this;
        //Sinais MultiplayerAPI
        ConnectMultiplayerSignals();

        //Sinais LobbyManager
        ConnectLobbyManagerSignals();
    }

    public void SetCurrentConnectionType(ConnectionType connectionType)
    {
        CurrentConnectionType = connectionType;
        GD.Print($"Conexão Selecionada: {CurrentConnectionType}");

    }
    
    #region Conexão Sinais
    public void ConnectMultiplayerSignals()
    {   
        Multiplayer.Connect(MultiplayerApi.SignalName.PeerConnected, Callable.From<long>(OnPeerConnected)); 
        Multiplayer.Connect(MultiplayerApi.SignalName.PeerDisconnected, Callable.From<long>(OnPeerDisconnected));
        Multiplayer.Connect(MultiplayerApi.SignalName.ConnectedToServer, Callable.From(OnConnectedToServer));
        Multiplayer.Connect(MultiplayerApi.SignalName.ConnectionFailed, Callable.From(OnConnectionFailed));
        Multiplayer.Connect(MultiplayerApi.SignalName.ServerDisconnected, Callable.From(OnServerDisconnected));
    }

    public void ConnectLobbyManagerSignals()
    {
        LobbyManager.Instance.Connect(LobbyManager.SignalName.LobbyJoined, Callable.From<string>(OnLobbyJoined));
        LobbyManager.Instance.Connect(LobbyManager.SignalName.LobbyCreated, Callable.From(OnLobbyCreated));
    }
    #endregion

    #region Sinais MultiplayerAPI
    /*
    É chamada quando um peer se conecta a outros peers
    É chamada tanto nos peers que já estavam conectado, como também no peer novo com os valores de peerId dos outros peers
    */
    private void OnPeerConnected(long peerId)
    {
        GD.Print($"Peer conectado: {peerId}");
    }
    /*
    É chamada nos peers que permenacem na rede identificando qual peer saiu
    */
    private void OnPeerDisconnected(long peerId)
    {
        GD.Print($"Peer desconectado: {peerId}");
    }

    private void OnConnectedToServer()
    {
        GD.Print("Conectado ao Servidor!");
        PlayerRegistry.Instance.RegisterLocalPlayer(SteamManager.Instance.SteamName);
    }

    private void OnConnectionFailed()
    {
        GD.PrintErr("Falha ao conectar ao Servidor!");  
    }

    public void OnServerDisconnected()
    {
        GD.PrintErr("Servidor Desconectado!");  
    }

    #endregion

    #region Connection Public
    /*
    Funções públicas para coordenar a criação de Host e Client. 
    As funções decidem a partir do CurrentConnectionType quais funçoes chamar, se Locais ou da Steam
    */
    public void CreateHostPeer()
    {
        switch(CurrentConnectionType)
        {
            case ConnectionType.Local:
                {
                    CreateHostPeerLocal();
                    break;
                }
            case ConnectionType.Steam:
                {
                    CreateHostPeerSteam();
                    break;
                }
        }
 
    }

    public void CreateClientPeer(string roomCode = "")
    {      
        //Host não pode ser Client
        if(_isHost) return;

        switch(CurrentConnectionType)
        {
            case ConnectionType.Local:
                {
                    CreateClientPeerLocal();
                    break;
                }
            case ConnectionType.Steam:
                {
                    CreateClientPeerSteam(roomCode);
                    break;
                }
        }
    }
    #endregion

    #region Connection Local
    private void CreateHostPeerLocal()
    {
        ENetMultiplayerPeer peer = new();

        Error response = peer.CreateServer(_portaLocal, LobbyManager.Instance.MaxPlayers);

        if(response != Error.Ok)
        {
           GD.PrintErr($"Não foi possível criar o Host {CurrentConnectionType}");
           return;
        }

        _peer = peer;
        _isHost = true;
        Multiplayer.MultiplayerPeer = _peer;
        EmitSignal(SignalName.HostCreated, SteamManager.Instance.SteamName);
        GD.Print($"Host {CurrentConnectionType} criado com sucesso!");
    }

    private void CreateClientPeerLocal()
    {
        ENetMultiplayerPeer peer = new();

        Error response = peer.CreateClient(_ipLocal, _portaLocal);

        if(response != Error.Ok)
        {
            GD.PrintErr($"Não foi possível criar o Client {CurrentConnectionType} [Conectar ao host]");
            return;
        }
        _peer = peer;
        _isHost = false;
        Multiplayer.MultiplayerPeer = _peer;
        GD.Print($"Cliente {CurrentConnectionType} criado com sucesso!");
        GD.Print($"Status: {peer.GetConnectionStatus()}");
        
    }
    #endregion

    #region Connection Steam

    /*
    Essa função chama o CreateLobby e a função seguinte é chamada quando o sinal de que criou o Lobby foi emitido
    Necessário para garantir que o Peer seja criado apenas quando o host já estiver no Lobby
    */
    private void CreateHostPeerSteam()
	{   
        LobbyManager.Instance.CreateLobby();
    }

    private void OnLobbyCreated()
    {
        Variant peerVariant = ClassDB.Instantiate("SteamMultiplayerPeer");

		_peer = peerVariant.As<MultiplayerPeer>();

		Error response = (Error)_peer.Call("host_with_lobby", LobbyManager.Instance.LobyyId).AsInt32();

		if(response != Error.Ok)
		{	
			GD.PrintErr($"Não foi possível criar o Host {CurrentConnectionType}");
			return;
		}
        _isHost = true;
		Multiplayer.MultiplayerPeer = _peer;
        EmitSignal(SignalName.HostCreated, SteamManager.Instance.SteamName);
		GD.Print($"Host {CurrentConnectionType} criado com sucesso!");
	}

    /*
    Essa função chama o JoinLobby e a função seguinte é chamada quando o sinal de que entrou no Lobby foi emitido
    Necessário para garantir que o Peer seja criado apenas quando o cliente já estiver no Lobby
    */
    public void CreateClientPeerSteam(string roomCode)
	{   
        LobbyManager.Instance.JoinLobby(roomCode);
	}

    private void OnLobbyJoined(string roomCode)
    {   
        if(_isHost) return;
       
        Variant peerVariant = ClassDB.Instantiate("SteamMultiplayerPeer");

		_peer = peerVariant.As<MultiplayerPeer>();

		Error response = (Error)_peer.Call("connect_to_lobby", LobbyManager.Instance.LobyyId).AsUInt32();

		if(response != Error.Ok)
		{	
			GD.PrintErr($"Não foi possível criar o Client {CurrentConnectionType} [Conectar ao host]");
			return;
		}
        _isHost = false;
		Multiplayer.MultiplayerPeer = _peer;
		GD.Print($"Cliente {CurrentConnectionType} criado com sucesso!");   
    }

    #endregion

    #region Teste RPC  
    [Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void ReceiveMessage(string msg)
    {   
        long senderId = Multiplayer.GetRemoteSenderId();
        EmitSignal(SignalName.MessageReceive, senderId, msg);
        GD.Print($"{senderId}: {msg}");
    }

    /// <summary>
    /// Envia mensagem chamando a função RPC
    /// </summary>
    /// <param name="msg"></param>
    public void SendMessage(string msg)
    {
        Rpc(nameof(ReceiveMessage), msg);
    }

    

    #endregion
}
