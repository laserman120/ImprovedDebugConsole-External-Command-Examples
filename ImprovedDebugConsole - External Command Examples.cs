using RedLoader;
using SonsSdk;
using SonsSdk.Attributes;

namespace ImprovedDebugConsole___External_Command_Examples;

public class ImprovedDebugConsole___External_Command_Examples : SonsMod
{
    public ImprovedDebugConsole___External_Command_Examples()
    {
    }

    protected override void OnInitializeMod()
    {
    }

    protected override void OnSdkInitialized()
    {
    }

    protected override void OnGameStart()
    {
        // It is recommended to register OnGameStart
        RegisterExampleCommands();
    }

    private void RegisterExampleCommands()
    {


        // Note: ImprovedDebugConsole listens for this specific message globally.
        // You do not need a direct reference to the mod, just use SendMessageAll!

        // The system does not prevent you from using the same name as existing commands!
        // When a name is identical it will overwrite previous registrations, so be careful to avoid conflicts with other mods or the base game.
        // If you are using harmony to change the behavior of an existing command, you can use the same name to overwrite it with your own implementation.

        // You can use a boolean to control whether the registration of each command should be logged in the console. This is helpful for debugging, but you may want to set it to false for cleaner logs in release versions of your mod.
        bool _debugRegistration = true;

        // =====================================================================
        // EXAMPLE 1: Simple Command (No Arguments)
        // =====================================================================
        SendMessageAll("RegisterAdvancedCommand",               // This always needs to be the same, this is the method name to be called.
            "ex_killall",                                       // This is the name of your command you want to register, it has to be identical with your debug command.
            "Instantly kills all enemies in the loaded area.",  // This is the description of your command, here you can explain what it does.
            null,                                               // This field is used for arguments. Here arguments are defined when they are necessary.
            null,                                               // Here a custom dictionary can be passed if you want to provide your own autocomplete suggestions for your arguments. See example 4 below.
            _debugRegistration                                  // This is a boolean that indicates whether the ImprovedDebugConsole should log the registration of this command in the console. Set it to true for debugging purposes, and false for cleaner release logs.
            );


        // =====================================================================
        // EXAMPLE 2: Built-in Toggle (On/Off Pool)
        // =====================================================================
        // 'On/Off' is a built-in pool. See ImprovedDebugConsole documentation for all built-in pools.
        SendMessageAll("RegisterAdvancedCommand", 
            "ex_flymode", 
            "Toggles player flight mode.", 
            new[] { "On/Off:On/Off" },                           // Arguments always follow the same format: "ArgumentName:PoolName". Appending a '?' to the argument name makes it optional, e.g. "State?:On/Off".
            null, 
            _debugRegistration
            );


        // =====================================================================
        // EXAMPLE 3: Standard Arguments (Required & Optional)
        // =====================================================================
        // Appending '?' makes an argument optional. 'ItemName/ID' is a built-in item pool.
        SendMessageAll("RegisterAdvancedCommand", 
            "ex_give", 
            "Gives the player a specified item.", 
            new[] { "Item:ItemName/ID", "Amount?:Integer" }, 
            null, 
            _debugRegistration
            );


        // =====================================================================
        // EXAMPLE 4: Custom Autocomplete Pool
        // =====================================================================
        // Define a custom dictionary to provide your own autocomplete suggestions.
        var myCustomPool = new Dictionary<string, string[]>
            {
                { "CustomTypeList", new[] { "cannibals", "mutants", "demons", "puffies" } }
            };

        SendMessageAll("RegisterAdvancedCommand", 
            "ex_spawnraid", 
            "Spawns a raid with a specific type.", 
            new[] { "Type:CustomTypeList" },                // Use the name of your custom pool here to link it to this argument. The first part before the colon is the argument name that will be shown in the console.
            _debugRegistration
            );


        // =====================================================================
        // EXAMPLE 5: Intentional Error (To demonstrate RLog validation)
        // =====================================================================
        // This has a missing argument name before the colon. Because logErrors is true, it will print a helpful error in the console.
        SendMessageAll("RegisterAdvancedCommand", 
            "ex_badcommand", 
            "This command is formatted poorly.", 
            new[] { ":On/Off" }, 
            null, 
            true
            );

    }

    [DebugCommand("ex_killall")]
    private void ExKillAll()
    {
        RLog.Msg("[Test Command] Executed 'ex_killall'");
    }

    [DebugCommand("ex_flymode")]
    private void ExFlyMode(string state)
    {
        RLog.Msg($"[Test Command] Executed 'ex_flymode'. State: {state}");
    }

    // Using a single string parameter here to catch the entire argument line, 
    // since the second argument is optional and parsing can vary based on user input.
    [DebugCommand("ex_give")]
    private void ExGive(string args)
    {
        RLog.Msg($"[Test Command] Executed 'ex_give'. Raw arguments received: {args}");
    }

    [DebugCommand("ex_spawnraid")]
    private void ExSpawnRaid(string type)
    {
        RLog.Msg($"[Test Command] Executed 'ex_spawnraid'. Selected type: {type}");
    }

}