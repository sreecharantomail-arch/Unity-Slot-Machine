using System.Collections.Generic;
using UnityEngine;

namespace SlotMachine.UI
{
    /// <summary>
    /// UI container for a single vertical reel, holding its visible symbol slots.
    /// </summary>
    public class ReelView : MonoBehaviour
    {
        [Tooltip("Ordered list of visible symbol slots from top to bottom.")]
        [SerializeField] private List<SymbolSlotView> symbolSlots = new List<SymbolSlotView>();

        public IReadOnlyList<SymbolSlotView> SymbolSlots => symbolSlots;

        public void SetSlots(List<SymbolSlotView> slots)
        {
            symbolSlots = slots ?? new List<SymbolSlotView>();
        }
    }
}

