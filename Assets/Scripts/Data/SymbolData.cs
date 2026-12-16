using UnityEngine;

namespace SlotMachine.Data
{
    /// <summary>
    /// Defines a single slot machine symbol, its visual representation,
    /// weighted random selection probability, and payout multiplier.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSymbolData", menuName = "Slot Machine/Symbol Data", order = 1)]
    public class SymbolData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique identifier for this symbol (e.g., 'cherry', 'seven', 'bar').")]
        [SerializeField] private string symbolId = "symbol";

        [Tooltip("Human-readable name shown in UI or debug logs.")]
        [SerializeField] private string displayName = "New Symbol";

        [Header("Visuals")]
        [Tooltip("2D sprite displayed on the slot machine reels.")]
        [SerializeField] private Sprite sprite;

        [Header("Gameplay & Economy")]
        [Tooltip("Relative probability weight used when randomly selecting symbols. Higher = more common.")]
        [Min(1)]
        [SerializeField] private int selectionWeight = 10;

        [Tooltip("Multiplier applied to the current bet when this symbol forms a winning payline.")]
        [Min(0)]
        [SerializeField] private int payoutMultiplier = 5;

        public string SymbolId => symbolId;
        public string DisplayName => displayName;
        public Sprite Sprite => sprite;
        public int SelectionWeight => selectionWeight;
        public int PayoutMultiplier => payoutMultiplier;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(symbolId))
            {
                symbolId = name.ToLowerInvariant().Replace(" ", "_");
            }
            else
            {
                symbolId = symbolId.Trim();
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = name;
            }
            else
            {
                displayName = displayName.Trim();
            }

            if (selectionWeight < 1)
            {
                selectionWeight = 1;
            }

            if (payoutMultiplier < 0)
            {
                payoutMultiplier = 0;
            }
        }
    }
}

