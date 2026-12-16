# 2D Slot Machine Game (Unity 6)

A lightweight, responsive 2D casino-style Slot Machine game built with **Unity 6 (`6000.7.0f1`)**, **2D URP**, **C#**, and **uGUI / TextMeshPro**.

## Features
- **3×3 Reel Matrix:** Three vertical reels with three visible rows each, clipped cleanly via `RectMask2D`.
- **Weighted Random Symbol Generation:** `SymbolData` ScriptableObjects with configurable `SelectionWeight` and `PayoutMultiplier`.
- **Staggered Reel Spinning:** Coroutine-based reel animations with staggered left-to-right stopping and zero `Update()` loops.
- **Betting & Economy:** Cycle bets (`10`, `25`, `50`, `100`), credit deduction on spin, insufficient-credit protection, and animated credit count-up on wins.
- **Middle Payline & Status Display:** Subtle gold-bordered middle payline highlight with win pulse, plus a compact `SPIN RESULT` status panel.
- **Audio:** Mechanical reel spin audio (`Reel_Spin_Stop.wav.mp3`) with smooth fade-out and a `SOUND: ON / OFF` toggle.

## Controls & Gameplay
- **BET - / BET +:** Decrease or increase your current bet (`10`, `25`, `50`, `100`), capped by available credits.
- **SPIN:** Deducts the current bet, spins all three reels, and evaluates the middle horizontal payline. Matching all 3 middle-row symbols awards `Bet × PayoutMultiplier`.
- **SOUND: ON / OFF:** Mutes or unmutes all game audio.

## Technologies
- **Engine:** Unity 6 (`6000.7.0f1`)
- **Render Pipeline:** Universal Render Pipeline (URP) 2D
- **UI:** uGUI + TextMeshPro
- **Language:** C#

## Project Structure
```text
Assets/
├── Audio/              # Reel_Spin_Stop.wav.mp3
├── Prefabs/            # Reel, SymbolSlot, SlotMachinePanel, UIButton
├── Scenes/             # SampleScene.unity
├── ScriptableObjects/  # SlotMachineConfig.asset, Symbol_1..4.asset
├── Scripts/
│   ├── Audio/          # SlotMachineAudioManager.cs
│   ├── Core/           # SlotMachineController.cs
│   ├── Data/           # SymbolData.cs, SlotMachineConfig.cs
│   ├── Editor/         # SlotMachineUISetup.cs, SlotMachineAssetIntegrator.cs, SlotMachineGameplaySetup.cs
│   ├── Reels/          # ReelController.cs
│   └── UI/             # SlotMachineUI.cs, ReelView.cs, SymbolSlotView.cs
└── Sprites/SlotMachine/# Supplied casino artwork & RoundedButton.png
```

## How to Open & Run
1. Open `C:\UnityProjects\SlotMachineGame` in **Unity Hub** using **Unity 6 (`6000.7.0f1`)**.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press **Play** in the Unity Editor.

## WebGL Build Instructions
1. Open **File → Build Profiles** (or **Build Settings**).
2. Select **WebGL** and ensure `Assets/Scenes/SampleScene.unity` is in the scene list.
3. Click **Build And Run** (or **Build** to output to a folder for hosting).

## Screenshots
- *[Placeholder: Add gameplay screenshot here]*
- *[Placeholder: Add win state screenshot here]*

## Credits & Acknowledgements
- Supplied slot machine artwork and symbol sprites (`Slot_Machine.zip`).
- Sound effect sourced from Pixabay (`Reel_Spin_Stop.wav.mp3`).

