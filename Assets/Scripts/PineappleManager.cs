using UnityEngine;
using TMPro;
public class PineappleManager : MonoBehaviour
{
    public int totalPineapple;
    public TMP_Text pineappleText;

    void Start ()
    {
        pineappleText.text = "Pineapple: " + totalPineapple;
    }

    public void ChangePineapple(int amount)
    {
        totalPineapple += amount;
        pineappleText.text = "Pineapple: " + totalPineapple;
    }
}
