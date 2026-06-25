## Command Registration System for the Improved Debug Console Mod for Sons of the Forest

This repository contains example code and documentation for registering custom commands to the Improved Debug Console mod.

## Command Registration Reference

When broadcasting a command registration, you pass an array of argument strings. These strings dictate both the UI label and the autocomplete pool used when a player types your command.

### Formatting Syntax

Arguments must be passed as strings using the following syntax: `"[ArgName]:[ArgumentType]"`

* **`ArgName`**: The label shown to the player in the UI (e.g., `Target`, `Amount`, `Radius`).
* **`ArgumentType`**: The underlying data pool used for autocomplete (must match one of the types below).
* **`?` (Optional Flag)**: Append a question mark to the `ArgName` to mark it as optional. 

**Examples:**
* `"Target:CharacterType"` → Required argument, UI shows `<Target>`, autocompletes AI characters.
* `"Amount?:Integer"` → Optional argument, UI shows `[Amount]`, no autocomplete pool (just hints at a number).
* `"State:On/Off"` → Required argument, UI shows `<State>`, autocompletes `on` and `off`.

For consistency it is generally recommended that if a default keyword pool is used the Argument Name should be identical to the Argument Type
**Examples:**
* `"On/Off:On/Off"` → UI shows `<On/Off>`, autocompletes for On/Off.
* `"Season:Season"` → UI shows `<Season>`, autocompletes for the types of season.
All base game commands follow this pattern.

---

### 1. Static Keyword Pools
These types use hardcoded lists of strings to provide exact autocomplete suggestions for specific game states or toggles.

| ArgumentType | Autocomplete Suggestions Provided | Description |
| :--- | :--- | :--- |
| **`On/Off`** | `on`, `off` | Standard boolean toggle. |
| **`StatName`** | `Health`, `Stamina`, `Energy`, `Hunger`, `Thirst`, `Fullness`, `Sanity`, `BatteryCharge`, `Rest` | Player vitals and stats. |
| **`WeatherType`** | `light`, `medium`, `heavy`, `cloud`, `sunny`, `clear`, `stop`, `none`, `block` | Weather states and overrides. |
| **`Season`** | `spring`, `summer`, `autumn`, `fall`, `winter`, `snow` | In-game seasons. |
| **`Difficulty`** | `peaceful`, `normal`, `hard`, `hardsurvival` | Game difficulty settings. |
| **`GameMode`** | `standard`, `mod`, `creative` | Core game modes. |
| **`VirginiaState`**| `combat`, `friend`, `enemy` | Virginia sentiment presets. |
| **`TreeState`** | `clear`, `damage`, `destroy` | Tree cutting/breaking states. |
| **`SpeakerMode`** | `def`, `stereo`, `2`, `dolby`, `5.1`, `7.1`, `atmos`, `7.1.4` | FMOD audio speaker modes. |
| **`TryCatchMode`** | `try`, `notry` | WorkScheduler try-catch toggles. |
| **`AnimShowType`** | `states`, `clips`, `on`, `off` | AI Animation overlay states. |
| **`RadarType`** | `on`, `type`, `verbose`, `fish`, `off` | AI Radar overlay states. |
| **`True/False`** | `true`, `false` | Standard boolean values. |
| **`Intensity/Off`** | `off`, `stop`, `0,1`, `0,5`, `1,0` | Wind intensity overrides. (Float) |
| **`Float/Off`** | `off`, `0,5`, `2,0` | Multiplier overrides. (Float) |
| **`CloudProfile`** | `random`, `idle`, `growingclouds`, `reducingclouds`, `raining` | Sky and cloud profiles. |
| **`LODType`** | `Trees`, `SmallTree`, `Bush`, `SmallBush`, `Rocks`, `SmallRocks`, `Plant`, `Moss`, `PickUps`, `BuiltStructure`, `CaveEntrance`, `MediumCave`, `SmallCave`, `Cliffs` | LOD settings categories. |
| **`PostProcessType`** | `ContactShadows`, `MicroShadowing`, `ScreenSpaceReflection`, `ChromaticAberration`, `ScreenSpaceAmbientOcclusion` | Post-processing volume components. |
| **`WorldObjectState`**| `Default`, `Cleared`, `Damaged`, `Destroyed`, `Burning` | Physical states for world objects. |

---

### 2. Dynamic Game Databases
These types populate their autocomplete lists automatically by indexing the game's internal databases when the save loads.

| ArgumentType | Data Indexed | Description |
| :--- | :--- | :--- |
| **`ItemName/ID`** | `ItemDatabaseManager` | All valid in-game items and their database IDs. |
| **`CharacterType`** | `VailActorTypeId` | Cannibals, Creepies, Animals, and Companions. |
| **`PrefabName`** | `PrefabManager` | All registered game prefabs. |
| **`WorldEventName`**| `VailWorldEvents` | Currently active search parties and dynamic events. |
| **`GotoPoint/Coordinates/GameObject`**| `GameObject Hierarchy` | Pre-defined goto points found in the active scene. |

---

### 3. Descriptive/Hint Types (No Autocomplete)
These types do not provide drop-down autocomplete suggestions. Instead, they format the UI cleanly to hint to the user what kind of raw data they need to type manually.

| ArgumentType | Suggested Use Case |
| :--- | :--- |
| **`Float`** | Decimal numbers (e.g., multipliers, speed). |
| **`Count`** | Specifically hinting at a quantity of items or entities. |
| **`Amount`** | Specifically hinting at a volume or damage value. |
| **`Distance`** | Specifically hinting at a spatial radius or range. (Float) |
| **`Damage`** | Specifically hinting at a damage value. (Float) |
| **`Lifetime`** | Specifically hinting at a duration or lifetime. (Float) |
| **`Force`** | Specifically hinting at a physical force magnitude. (Float) |
| **`GameObjectName`**| Hinting that the user needs to type an exact Unity Hierarchy GameObject name. |
| **`Tag`** | Hinting at a Unity Tag. |
| **`Layer`** | Hinting at a Unity Layer name or integer. |
| **`SceneName/Index`**| Hinting at a Unity Scene name or build index number. |

**Note on Float Correction:**
Arguments classified under the internal float type pool (`Float`, `Distance`, `Damage`, `Lifetime`, `Force`, `Intensity/Off`, `Float/Off`) benefit from automatic float formatting correction. If a float is formatted incorrectly by the user, the engine will automatically parse and fix it during execution.

---

### 4. How Registration and Implementation Works

External mods integrate with the Improved Debug Console by broadcasting a global message using RedLoader's `SendMessageAll` during `OnGameStart()`. You do not need a direct assembly reference to the console mod.

You must pass the method name `"RegisterAdvancedCommand"` followed by five parameters:

1. **`CommandName`** (`string`): Must exactly match your `[DebugCommand("name")]` attribute. Using an existing game or mod command name will overwrite it, allowing you to replace standard behaviors.
2. **`Description`** (`string`): The text explaining what your command, which will be shown below the command input line.
3. **`Arguments`** (`string[]`): An array of argument definitions using the `"ArgName:PoolName"` syntax (append `?` to `ArgName` for optional arguments). Pass `null` if the command requires no parameters.
4. **`CustomPools`** (`Dictionary<string, string[]>`): A dictionary to provide your own autocomplete string arrays. Pass `null` if utilizing built-in pools or standard hint types.
5. **`LogRegistration`** (`bool`): Set to `true` to print success or error validation logs in the console during development, or `false` for silent registration in release builds.

**You are always required to pass all 5 arguments**

**Implementation Reference:**

[ImprovedDebugConsole - External Command Examples.cs](https://github.com/laserman120/ImprovedDebugConsole-External-Command-Examples/blob/main/ImprovedDebugConsole%20-%20External%20Command%20Examples.cs)
