using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Buttonhighlight : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private string separator = " + ";

    // Editable in the Inspector
    [SerializeField] private Key[] excludedKeys = { Key.W, Key.A, Key.S, Key.D, Key.Space };

    private readonly StringBuilder builder = new StringBuilder();

    private void Update()
    {
        builder.Clear();
        Keyboard keyboard = Keyboard.current;

        // Null when no keyboard is connected
        if (keyboard != null)
        {
            foreach (var key in keyboard.allKeys)
            {
                if (key == null || !key.isPressed) continue;

                if (Array.IndexOf(excludedKeys, key.keyCode) >= 0) continue;

                if (builder.Length > 0) builder.Append(separator);

                // displayName follows the player's keyboard layout (e.g. AZERTY)
                builder.Append(key.displayName);
            }
        }

        label.SetText(builder);
    }
}
