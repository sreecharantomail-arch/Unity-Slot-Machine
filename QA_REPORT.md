# QA Report — 2D Slot Machine Game

**Project:** `C:\UnityProjects\SlotMachineGame`  
**Unity Version:** `6000.7.0f1` (2D URP)  
**Test Method:** Manual Unity Play Mode verification (12 test cases, not automated).

## Manual Test Results

| # | Test Case | Expected Result | Status |
| :-: | :--- | :--- | :-: |
| 1 | 3 Reels & 3 Visible Rows | 3 reels side-by-side, 3 symbols each, fitted inside cabinet | **PASS** (Manual) |
| 2 | Weighted Random Symbols | Symbols selected using `SymbolData.SelectionWeight` | **PASS** (Manual) |
| 3 | Staggered Reel Stopping | Reels spin and stop left-to-right with short delays | **PASS** (Manual) |
| 4 | Middle Payline Evaluation | Middle horizontal row checked across all 3 reels | **PASS** (Manual) |
| 5 | Winning Combinations | 3 matching middle symbols trigger win state | **PASS** (Manual) |
| 6 | Payout Calculations | Awards `Bet × PayoutMultiplier` | **PASS** (Manual) |
| 7 | Credit Deduction & Updates | Bet deducted on spin; credits update on win | **PASS** (Manual) |
| 8 | Bet Options (`10, 25, 50, 100`) | `BET +` / `BET -` cycle through all 4 bet values | **PASS** (Manual) |
| 9 | Insufficient Credit Handling | Prevents spinning/betting above available credits | **PASS** (Manual) |
| 10 | Controls Locked During Spin | `SPIN`, `BET +`, `BET -` disabled while reels spin | **PASS** (Manual) |
| 11 | Spin Audio & Mute Toggle | `Reel_Spin_Stop.wav.mp3` plays/fades; `SOUND: ON/OFF` works | **PASS** (Manual) |
| 12 | Console Errors | 0 compilation or runtime errors in Unity Console | **PASS** (Manual) |

