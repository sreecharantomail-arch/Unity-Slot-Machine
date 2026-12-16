# 2D Slot Machine Game (Unity 6)

A lightweight, responsive 2D casino-style Slot Machine game built with **Unity 6 (`6000.7.0f1`)**, **2D URP**, **C#**, and **uGUI / TextMeshPro**. Designed with clean separation between `ScriptableObject` data, UI presentation, reel coroutines, and audio management.

**Repository:** https://github.com/sreecharantomail-arch/Unity-Slot-Machine

---

## Screenshots / Gameplay Preview

| Main Casino Interface | Reels Spinning | Spin Result |
| :---: | :---: | :---: |
| ![Main Interface](Assets/Documentation/Screenshots/main_interface.png) | ![Reels Spinning](Assets/Documentation/Screenshots/reels_spinning.png) | ![Spin Result](Assets/Documentation/Screenshots/winning_combination.png) |
| *Main slot machine interface (`CREDITS: 1000`, `BET: 10`, `SOUND: ON`)* | *Reels spinning (`REELS SPINNING...`, controls locked)* | *Post-spin result evaluation (`Symbol 4 \| Symbol 3 \| Symbol 4`)* |

---

## Game Features
- **3×3 Reel Matrix:** Three vertical reels with three visible rows each, clipped cleanly via `RectMask2D` inside the casino cabinet.
- **Weighted Random Symbol Generation:** `SymbolData` ScriptableObjects with configurable `SelectionWeight` and `PayoutMultiplier`.
- **Staggered Reel Spinning:** Coroutine-based reel animations with staggered left-to-right stopping and zero `Update()` loops.
- **Betting & Economy:** Cycle bets (`10`, `25`, `50`, `100`), credit deduction on spin, insufficient-credit protection, and animated credit count-up on wins.
- **Middle Payline & Status Display:** Gold-bordered middle payline highlight with win pulse, plus a compact `SPIN RESULT` status panel.
- **Audio:** Mechanical reel spin audio (`Reel_Spin_Stop.wav.mp3`) with smooth fade-out and a `SOUND: ON / OFF` toggle.

## Gameplay Instructions
1. Use **BET -** / **BET +** to select your wager (`10`, `25`, `50`, or `100`).
2. Click **SPIN** to deduct the current bet, spin all three reels, and evaluates the middle horizontal payline.
3. Wait for all three reels to stop from left to right.
4. If all three middle-row symbols match, you win **Bet × Symbol PayoutMultiplier**.
5. Use **SOUND: ON / OFF** in the top-right corner to mute or unmute game audio.

## Betting & Payouts
- **Starting Credits:** `1000`
- **Available Bets:** `10`, `25`, `50`, `100` (capped by available credits)
- **Payline:** Middle horizontal row across all 3 reels
- **Payout Formula:** `CurrentBet × MatchedSymbol.PayoutMultiplier`

## Technologies Used
| Component | Technology |
| :--- | :--- |
| Engine | Unity 6 (`6000.7.0f1`) |
| Render Pipeline | Universal Render Pipeline (URP) 2D |
| UI & Typography | uGUI + TextMeshPro |
| Language | C# |
| Audio | Unity `AudioSource` / `AudioListener` |

## Unity Project Structure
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

## Installation & Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/sreecharantomail-arch/Unity-Slot-Machine.git
   ```
2. Open the project folder in **Unity Hub** using **Unity 6 (`6000.7.0f1`)**.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

## WebGL Build
A playable WebGL build is included in [`WebGL-Build/`](WebGL-Build/):
- `WebGL-Build/index.html`
- `WebGL-Build/Build/`
- `WebGL-Build/TemplateData/`

### Running the WebGL Build
- **Local Server:** Serve `WebGL-Build/` with any static HTTP server (e.g. `npx serve WebGL-Build` or `python -m http.server`) and open `index.html` in your browser.
- **Rebuild in Unity:** Open **File → Build Profiles**, select **WebGL**, ensure `Assets/Scenes/SampleScene.unity` is included, and click **Build And Run**.

## QA Testing Summary
- **12 / 12** manual Unity Play Mode QA tests passed (reels, weighted RNG, staggered stopping, middle payline, payouts, bet limits, insufficient credits, control locking, audio, and 0 Console errors). See [QA_REPORT.md](QA_REPORT.md) for the full breakdown.

## Credits & Acknowledgements
- Supplied slot machine artwork and symbol sprites (`Slot_Machine.zip`).
- Sound effect sourced from Pixabay (`Reel_Spin_Stop.wav.mp3`).
