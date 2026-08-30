using Godot;
using Godot.Collections;

namespace Globals;
public partial class LobbyManager : Node2D
{
	private GodotObject Steam => SteamManager.Instance.Steam;

	public static LobbyManager Instance {get; private set;}

	private enum LobbyDistanceFilter { Close = 0, Default = 1, Far = 2, Worldwide = 3}

    private enum LobbyComparison 
	{ 
		EqualToOrLessThan = -2, LessThan = -1, Equal = 0, GreaterThan = 1, EqualToOrGreaterThan = 2, NotEqual = 3
    }

	private enum LobbyType {Private = 0, FriendsOnly = 1, Public = 2, Invisible = 3}

	public int MaxPlayers {get; private set;} = 6;
	public int LengthRoomCode {get; private set;} = 6; 
	private string _roomCode;
	private float _timeAwait = 0.125f;
	
	public long LobyyId {get; private set;}

	[Signal]
	public delegate void LobbyJoinedEventHandler(string roomCode);
	[Signal]
	public delegate void LobbyCreatedEventHandler();
 
	public override void _Ready()
	{	
		Instance = this;

		Steam.Connect("lobby_created", Callable.From<long, long>(OnLobbyCreated));
		Steam.Connect("lobby_joined", Callable.From<long, long, bool, long>(OnLobbyJoined));
		Steam.Connect("lobby_match_list", Callable.From<Array>(OnLobbyMatchListReceived));
	}
	/*
	Funçao para buscar os lobbys com base nos filtros aplicados 
	*/ 
	private async void RequestLobbyList()
	{	
		await ToSignal(GetTree().CreateTimer(_timeAwait), SceneTreeTimer.SignalName.Timeout);

		Steam.Call("addRequestLobbyListDistanceFilter", (int)LobbyDistanceFilter.Worldwide);
		Steam.Call("addRequestLobbyListStringFilter", "game", "10", (int)LobbyComparison.Equal);
		Steam.Call("requestLobbyList");
	}
	/*
	Função para criar o Lobby com um quantidade máxima de Playeres
	*/
	public void CreateLobby()
	{
		Steam.Call("createLobby", (int)LobbyType.Public, MaxPlayers);
		GD.Print("[INFO] Criando Lobby");
	}
	/*
	Função para entrar no Lobby. Faz a requisição para ter a lista de Lobbys
	e as funções seguintes seguem para realizar o Join
	*/
	public void JoinLobby(string roomCode)
	{	
		_roomCode = roomCode;
		RequestLobbyList();
	}
	
	/*
	Função para procurar o lobby pelo roomCode e entrar quando encontrado
	*/
	private void SearchAndJoinLobbyByRoomCode(Array lobbies)
	{
		GD.Print($"ROOMCODE FROM UI: {_roomCode}");
		foreach(Variant lobby in lobbies)
		{
			long lobbyId = lobby.AsInt64();
			string lobbyRoomCode = Steam.Call("getLobbyData", lobbyId, "roomCode").AsString();

			if(lobbyRoomCode == _roomCode && _roomCode != "")
			{
				LobyyId = lobbyId;
				GD.Print($"Sala Encontrada! Entrando no Lobby: {LobyyId}");
				Steam.Call("joinLobby", LobyyId);
				return;
			}
		}

		GD.PrintErr("Não foi possível encoontrar o Lobby!");
		return;
	}
	/*
	Função chamada quando a lista de lobbies está pronta
	*/
	private void OnLobbyMatchListReceived(Array lobbies)
	{
		//ShowLobbyList(lobbies);
		SearchAndJoinLobbyByRoomCode(lobbies);
	}
	/* 
	Função chamada ao criar um lobby
	*/
	private void OnLobbyCreated(long result, long lobbyId)
	{
		if(result == -1)
		{
			GD.PrintErr("Não foi possível criar o Lobby");
			return;
		}

		LobyyId = lobbyId;
		GenerateRoomCode(LengthRoomCode);

		bool isCodeSucess = Steam.Call("setLobbyData", lobbyId, "roomCode", _roomCode).AsBool();
		bool isGameSucess = Steam.Call("setLobbyData", lobbyId, "game", "10").AsBool();
		bool isNameSucess = Steam.Call("setLobbyData", lobbyId, "name", "Max Ama Sabys S2").AsBool();

		EmitSignal(SignalName.LobbyCreated);
		GD.Print($"Status:\nCode[{isCodeSucess}] Game[{isGameSucess}] Name[{isNameSucess}]\nLobby Criado com Sucesso!");
	}
	/* 
	Função chamada ao entrar em um lobby
	*/
	private void OnLobbyJoined(long lobbyId, long permissions, bool locked, long response)
	{	
			
		string lobbyName = Steam.Call("getLobbyData", lobbyId, "name").AsString();
		string roomCode = Steam.Call("getLobbyData", lobbyId, "roomCode").AsString();
		
		EmitSignal(SignalName.LobbyJoined, _roomCode);
		GD.Print($"Joined! Lobby Name: {lobbyName} | Lobby Code: {roomCode}");
	}
	
	/*
	Função para mostrar a lista de lobbies retornados 
	*/
	private void ShowLobbyList(Array lobbies)
	{
		foreach (Variant lobby in lobbies)
		{	
			long lobbyId = lobby.AsInt64();
			long lobbyMembers = Steam.Call("getNumLobbyMembers", lobbyId).AsInt64();
			string lobbyName = Steam.Call("getLobbyData", lobbyId, "name").AsString();
			string roomCode = Steam.Call("getLobbyData", lobbyId, "roomCode").AsString();
			
			GD.Print($"Lobby ID [{lobbyId}] | Lobby Name: {lobbyName} | Lobby Code: {roomCode}: {lobbyMembers} Membros");
		}
	}
	/*
	Função para gerar o código da sala do lobby 
	*/
	private void GenerateRoomCode(int lengthRoomCode)
	{
		_roomCode = "";
		string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
		int size = chars.Length;
		
		for(int i=0; i<lengthRoomCode; i++)
		{	
			char choosed_char = chars[GD.RandRange(0, size - 1)];
			_roomCode += choosed_char;
		}
	}
}
