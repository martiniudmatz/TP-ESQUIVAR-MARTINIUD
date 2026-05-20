using UnityEngine;

public class CajaMovement : MonoBehaviour
{
    public float speed;
    public float speedIncrement = 0.5f;

    void Update()
    {
        if (!GameManager.gameOver)
            transform.Translate(0, -speed * Time.deltaTime, 0);
    }

    public void IncreaseSpeed()
    {
        speed += speedIncrement;
    }
}