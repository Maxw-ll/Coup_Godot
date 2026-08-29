using Godot;
using System;

public partial class World : Node
{
    private GodotObject _steam;

    public override void _Ready()
    {
        if (!Engine.HasSingleton("Steam"))
        {
            GD.PrintErr("GodotSteam não foi encontrado!");
            return;
        }

        GD.Print("GodotSteam encontrado!");
        

        _steam = Engine.GetSingleton("Steam");
        _steam.Call("isSteamRunning");

        bool steamRunning = _steam.Call("isSteamRunning").AsBool();

        GD.Print("Steam está aberta: ", steamRunning);

        bool initialized = _steam.Call("steamInit", 480, true).AsBool();

        if (!initialized)
        {
            GD.PrintErr("Não foi possível inicializar a Steam.");
            return;
        }


        GD.Print("Steam inicializada com sucesso!");

        Variant steamId = _steam.Call("getSteamID");
        Variant playerName = _steam.Call("getPersonaName");

        GD.Print("Steam ID: ", steamId);
        GD.Print("Usuário Steam: ", playerName);
    }
}
