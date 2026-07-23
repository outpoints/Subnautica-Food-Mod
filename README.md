# Nitrox No Food Decay

A small, Nautilus-free BepInEx 5 plugin for **Subnautica 1**. It prevents every `Eatable` item from decomposing and restores an item's original food and water values, including items that had already started to rot.

The mod uses only APIs already supplied by Subnautica and BepInEx/Harmony. It does not add items, recipes, prefabs, network messages, or a Nautilus dependency.

## Compatibility

- Subnautica 1, 2025 Patch (game build 82304)
- BepInEx 5.4.21 or newer; Tobey's BepInEx Pack is recommended
- Nitrox 1.8.x

Nitrox treats third-party BepInEx mods as experimental. Install the exact same mod version on every player joining the session. The dedicated Nitrox server does not need this client plugin.

## Installation

1. Install and run [Tobey's BepInEx Pack for Subnautica](https://github.com/toebeann/BepInEx.Subnautica) once.
2. Remove any other no-food-decay plugin so the same game methods are not patched twice.
3. Extract `NitroxNoFoodDecay-1.0.0.zip` into `<Subnautica>\BepInEx`.
4. Confirm the DLL is at `<Subnautica>\BepInEx\plugins\NitroxNoFoodDecay\NitroxNoFoodDecay.dll`.
5. Repeat the installation for every Nitrox player, then launch multiplayer through Nitrox.

On startup, `BepInEx\LogOutput.log` should contain:

```text
Nitrox No Food Decay 1.0.0 loaded. Food decay is disabled.
```

Nautilus is not required and should not be installed for this mod.

## What is patched

- `Eatable.Awake`: disables decomposition as soon as an edible item initializes.
- `Eatable.GetFoodValue` and `Eatable.GetWaterValue`: return the item's original values without decay.
- `Eatable.SetDecomposes`: prevents game code from turning decomposition back on.
- `Eatable.IsRotten`: reports the item as not rotten.

Non-food despawn rules and player hunger/thirst rates are unchanged.

## Building

Install a current .NET SDK, then run:

```powershell
.\scripts\build.ps1
```

The build uses public compile-time reference packages for BepInEx, HarmonyX, Unity 2019.4, and Subnautica build 82304. These dependencies are not bundled into the finished mod. The package is written to `dist\NitroxNoFoodDecay-1.0.0.zip`.

## License

[MIT](LICENSE)
