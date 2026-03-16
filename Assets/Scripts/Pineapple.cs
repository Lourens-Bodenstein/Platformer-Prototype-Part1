using UnityEngine;

public class Pinapple : MonoBehaviour
{
    public PineappleManager pineappleManager;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        pineappleManager.ChangePineapple(1);
        Destroy(gameObject);
    }
}
