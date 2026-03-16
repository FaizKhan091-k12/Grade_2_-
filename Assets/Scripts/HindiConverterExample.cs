using UnityEngine;
using TMPro;

public class HindiConverterExample : MonoBehaviour
{
    public TMP_Text outputText;

    void Start()
    {
        string unicodeText = "नमस्ते दुनिया";

        string krutiDevText = UnicodeToKrutidev.UnicodeToKrutiDev(unicodeText);

        outputText.text = krutiDevText;
    }
}