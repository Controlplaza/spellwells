using UnityEngine;
using UnityEngine.InputSystem;

public class InspectorCombos : MonoBehaviour
{
    [SerializeField] float maxGap = 0.4f;
   [SerializeField] private Transform SpellPosition;
    [SerializeField] private GameObject Wall;

    string sequence = "";
    float lastPress;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.iKey.wasPressedThisFrame) Press("I");
        if (kb.oKey.wasPressedThisFrame) Press("O");
        if (kb.pKey.wasPressedThisFrame) Press("P");
    }

    void Press(string key)
    {
        if (Time.time - lastPress > maxGap) sequence = "";
        lastPress = Time.time;
        sequence += key;

        if (sequence.EndsWith("IOP"))
        {
            sequence = ""; // used up, start fresh
            MudWall();
        }
    }

    void MudWall()
    {
        Debug.Log("wall creation!");
        Instantiate(Wall, SpellPosition.position, SpellPosition.rotation);
        // Add your stuff here: animation, damage, sound, effects
    }
}