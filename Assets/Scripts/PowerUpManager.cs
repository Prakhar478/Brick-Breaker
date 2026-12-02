using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public GameObject multiBallPowerUp;
    public GameObject bigPaddlePowerUp;
    public GameObject magnetPowerUp;
    public GameObject bottomBarPowerUp;

    public void DropPowerUp(Vector2 position)
    {
        int chance = Random.Range(0, 100);

        if (chance < 15)
        {
            int randomPower = Random.Range(1, 5);

            if (randomPower == 1)
            {
                Instantiate(multiBallPowerUp, position, Quaternion.identity);
            }
            else if (randomPower == 2)
            {
                Instantiate(bigPaddlePowerUp, position, Quaternion.identity);
            }
            else if (randomPower == 3)
            {
                Instantiate(magnetPowerUp, position, Quaternion.identity);
            }
            else
            {
                Instantiate(bottomBarPowerUp, position, Quaternion.identity);
            }
        }
    }
}