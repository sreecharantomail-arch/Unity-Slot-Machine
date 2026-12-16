using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.UI
{
    /// <summary>
    /// Lightweight UI view representing a single visible symbol slot on a reel.
    /// </summary>
    public class SymbolSlotView : MonoBehaviour
    {
        [Tooltip("Image component used to display the symbol sprite.")]
        [SerializeField] private Image symbolImage;

        [Tooltip("Optional fallback label shown when no sprite is assigned.")]
        [SerializeField] private TMP_Text fallbackLabel;

        public void SetVisual(Sprite sprite, Color tint, string label = "")
        {
            if (symbolImage != null)
            {
                symbolImage.sprite = sprite;
                symbolImage.color = tint;
            }

            if (fallbackLabel != null)
            {
                fallbackLabel.text = label;
                fallbackLabel.gameObject.SetActive(sprite == null && !string.IsNullOrEmpty(label));
            }
        }
    }
}

