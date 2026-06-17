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

---

### 2. Dynamic Game Databases
These types populate their autocomplete lists automatically by indexing the game's internal databases when the save loads.

| ArgumentType | Data Indexed | Description |
| :--- | :--- | :--- |
| **`ItemName/ID`** | `ItemDatabaseManager` | All valid in-game items and their database IDs. |
| **`CharacterType`** | `VailActorTypeId` | Cannibals, Creepies, Animals, and Companions. |
| **`PrefabName`** | `PrefabManager` | All registered game prefabs. |
| **`WorldEventName`**| `VailWorldEvents` | Currently active search parties and dynamic events. |

---

### 3. Descriptive/Hint Types (No Autocomplete)
These types do not provide drop-down autocomplete suggestions. Instead, they format the UI cleanly to hint to the user what kind of raw data they need to type manually.

| ArgumentType | Suggested Use Case |
| :--- | :--- |
| **`String`** | Any generic text input, names, or raw strings. |
| **`Integer`** | Whole numbers (e.g., indexes, array sizes, counts). |
| **`Float`** | Decimal numbers (e.g., multipliers, speed, distance). |
| **`Count`** | Specifically hinting at a quantity of items or entities. |
| **`Amount`** | Specifically hinting at a volume or damage value. |
| **`Distance`** | Specifically hinting at a spatial radius or range. |
| **`GameObjectName`**| Hinting that the user needs to type an exact Unity Hierarchy GameObject name. |
| **`Tag`** | Hinting at a Unity Tag. |
| **`Layer`** | Hinting at a Unity Layer name or integer. |
| **`SceneName/Index`**| Hinting at a Unity Scene name or build index number. |