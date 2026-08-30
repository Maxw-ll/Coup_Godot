using Godot;
using System.Collections.Generic;

namespace Globals;

/// <summary>
/// Classe para fazer o registro dos Players que se conectam ao servidor.
/// Funciona através do pedido de registro e do brodcast do servidor para os clients
/// </summary>
public partial class PlayerRegistry : Node
{
    public static PlayerRegistry Instance {get; private set;}

    private Dictionary<long, string> _players = new();

    public override void _Ready()
    {
        Instance = this;

        NetworkManager.Instance.Connect(NetworkManager.SignalName.HostCreated, Callable.From<string>(OnHostCreated));
    }

    public void OnHostCreated(string playerName)
    {
        RegisterHost(playerName);
    }

    private void RegisterHost(string playerName)
    {   
        if(!Multiplayer.IsServer()) return;

        long peerId = Multiplayer.GetUniqueId();
        
        _players[peerId] = playerName;

        GD.Print($"Host registrado com nome {playerName}");
    }

    public void RegisterLocalPlayer(string playerName)
    {
        RpcId(1, nameof(RegisterOnServer), playerName);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RegisterOnServer(string playerName)
    {
        if(!Multiplayer.IsServer()) return;

        long peerId = Multiplayer.GetRemoteSenderId();

        //Enviar os jogadores já conectados ao novo client
        foreach(var player in _players)
        {   
            RpcId(peerId, nameof(RegisterPlayer), player.Key, player.Value);
        }
        //Server adicionar o novo jogador
        _players[peerId] = playerName;
        //Enviar o jogador novo a todos os clients
        Rpc(nameof(RegisterPlayer), peerId, playerName);

    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RegisterPlayer(long peerId, string playerName)
    {
        _players[peerId] = playerName;
        GD.Print($"Jogador {playerName} Registrado");
    }

    public string GetPlayerName(long peerId)
    {
        if(_players.TryGetValue(peerId, out string name))
        {
            return name;
        }
        return "Unknown";
    }
}

