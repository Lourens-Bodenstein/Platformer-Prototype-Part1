using Unity.VisualScripting;
using UnityEngine;

public class GoalPoint : MonoBehaviour
{
    public GameObject Panel;
    public PineappleManager pineappleManager;
    public int goalPineapple;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (pineappleManager.totalPineapple >= goalPineapple)
        {
            Panel.SetActive(true);
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (pineappleManager.totalPineapple <= goalPineapple)
        {
            Panel.SetActive(false);
        }
    }
}
