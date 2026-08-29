using Godot;
using Godot.Collections;


namespace Globals;
public partial class SteamManager : Node
{
	public static SteamManager Instance {get; private set;}
	public GodotObject Steam {get; private set;}
	private const string _SteamAppId = "480";
	
	
	public bool IsSteamConnected {get; private set;}
	public string SteamName {get; private set;}
	public long SteamId {get; private set;}

	public override void _Ready()
	{	
		//Para ser acessado corretamente como Autoload
		Instance = this;

		//Verifica a extensão da GodotSteam no projeto
		if(!Engine.HasSingleton("Steam"))
		{
			GD.PrintErr("[Erro] GodotSteam não foi encontrado!");
			IsSteamConnected = false;
			return;
		}

		//Acessando a SteamGodot
		Steam = Engine.GetSingleton("Steam");
		GD.Print("SteamGodot encontrada!");
		InitializeConnectionSteam();
	}


	//Estabelece a conexão com a Steam
	private void InitializeConnectionSteam()
	{	
		//Atuliza as varivaeis de ambiente para se conectar ao SteamWorks
		OS.SetEnvironment("steamAppID", _SteamAppId);
		OS.SetEnvironment("steamGameID", _SteamAppId);

		//Conexao e verificação do status retornado
		Dictionary responseToConnect = Steam.Call("steamInitEx").AsGodotDictionary();
		int status = responseToConnect["status"].AsInt32();

		if(status != 0)
		{
			GD.PrintErr("[ERRO] Não foi possível se conectar à Steam");
			IsSteamConnected = false;
		}

		IsSteamConnected = true;
		SteamName = Steam.Call("getPersonaName").AsString();
		SteamId = Steam.Call("getSteamID").AsInt64();

		GD.Print($"[SUCESSO] Conexão com a Steam estabelecida! \nNome Steam: {SteamName} \nId Steam: {SteamId}");
	}

	public override void _Process(double delta)
	{
		if(IsSteamConnected)
		{
			Steam.Call("run_callbacks");
		}	
	}
}
