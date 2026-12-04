using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Tile : MonoBehaviour
{
    public Image background;
    public TextMeshProUGUI numberText;

    public void SetValue(int value)
    {
        if (value == 0)
        {
            numberText.text = "";
            background.color = new Color(0.25f, 0.25f, 0.3f);
        }
        else
        {
            numberText.text = value.ToString();
            background.color = Color.Lerp(Color.white, Color.red, Mathf.Log(value) / Mathf.Log(2048));
        }
    }
}