using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Caja"))
        {
            GameManager.TriggerGameOver();
            Destroy(col.gameObject);
            Destroy(gameObject);
        }
    }
}