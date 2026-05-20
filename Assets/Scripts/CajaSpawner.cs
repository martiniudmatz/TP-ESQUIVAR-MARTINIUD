using UnityEngine;

public class CajaSpawner : MonoBehaviour
{
    int randomNumber;
    public float startYValue;
    private CajaMovement cajaMovement;

    void Start()
    {
        cajaMovement = GetComponent<CajaMovement>();
        LocateBoxAtRandomPosition();
    }

    public void LocateBoxAtRandomPosition()
    {
        // Aumentar velocidad (no en el primer spawn)
        if (cajaMovement != null)
            cajaMovement.IncreaseSpeed();

        Vector3 currentPosition = transform.position;
        randomNumber = Random.Range(0, 3);
        if      (randomNumber == 0) currentPosition.x = -2f;
        else if (randomNumber == 1) currentPosition.x =  0f;
        else if (randomNumber == 2) currentPosition.x =  2f;

        currentPosition.y = startYValue;
        transform.position = currentPosition;
    }
}