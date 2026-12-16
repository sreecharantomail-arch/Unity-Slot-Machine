# Project Overview — 2D Slot Machine Game

## Architecture
The project follows a lightweight, decoupled MVC-style architecture tailored for **Unity 6 (`6000.7.0f1`)** and **2D URP**:

- **Data Layer (`Assets/Scripts/Data/`):**
  - `SymbolData`: `ScriptableObject` defining `SymbolId`, `DisplayName`, `Sprite`, `SelectionWeight`, and `PayoutMultiplier`.
  - `SlotMachineConfig`: `ScriptableObject` defining `ReelCount`, `VisibleRows`, `SpinDuration`, `AvailableBets`, and `Paylines`.
- **Controller Layer (`Assets/Scripts/Core/` & `Assets/Scripts/Reels/`):**
  - `SlotMachineController`: Manages credits, bet cycling, spin locking, staggered reel coroutines, and middle-payline evaluation.
  - `ReelController`: Handles weighted random symbol selection and coroutine-based vertical reel spinning.
- **View Layer (`Assets/Scripts/UI/`):**
  - `SlotMachineUI`: Manages HUD cards (`Credits`, `Bet`, `Last Win`), `SpinResultPanel`, `MiddlePayline` pulse, credit count-up animation, and `SOUND: ON/OFF` toggle.
  - `ReelView` & `SymbolSlotView`: Lightweight uGUI display components.
- **Audio Layer (`Assets/Scripts/Audio/`):**
  - `SlotMachineAudioManager`: Two-`AudioSource` setup for looping spin audio with `0.15s` fade-out and one-shot SFX.

## Performance Considerations
- Zero `Update()` loops in runtime scripts; all animations and reel spins use coroutines.
- `RectMask2D` clipping and 9-sliced UI sprites (`RoundedButton.png`) keep draw calls and memory usage low.
