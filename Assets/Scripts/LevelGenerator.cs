using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject redBrick;
    public GameObject blueBrick;
    public GameObject purpleBrick;
    public GameObject greyBrick;

    public int rows = 6;
    public int columns = 11;

    public float startY = 3.5f;
    public float gapX = 1.5f;
    public float gapY = 0.7f;

    public void GenerateLevel(int level)
    {
        int brickChance = 55 + level;

        if (brickChance > 85)
        {
            brickChance = 85;
        }

        int halfColumns = (columns + 1) / 2;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < halfColumns; column++)
            {
                int chance = Random.Range(0, 100);

                if (chance < brickChance)
                {
                    CreateBrick(row, column, level);

                    int mirrorColumn = columns - column - 1;

                    if (mirrorColumn != column)
                    {
                        CreateBrick(row, mirrorColumn, level);
                    }
                }
            }
        }
    }

    void CreateBrick(int row, int column, int level)
    {
        float totalWidth = (columns - 1) * gapX;
        float startX = -totalWidth / 2;

        float x = startX + column * gapX;
        float y = startY - row * gapY;

        Vector2 position = new Vector2(x, y);

        GameObject selectedBrick = ChooseBrick(level);

        Instantiate(selectedBrick, position, Quaternion.identity);
    }

    GameObject ChooseBrick(int level)
    {
        int randomBrick = Random.Range(0, 100);

        if (level <= 10)
        {
            return redBrick;
        }

        if (level <= 20)
        {
            if (randomBrick < 65)
            {
                return redBrick;
            }
            else
            {
                return blueBrick;
            }
        }

        if (level <= 30)
        {
            if (randomBrick < 40)
            {
                return redBrick;
            }
            else if (randomBrick < 75)
            {
                return blueBrick;
            }
            else
            {
                return purpleBrick;
            }
        }

        if (randomBrick < 25)
        {
            return redBrick;
        }
        else if (randomBrick < 55)
        {
            return blueBrick;
        }
        else if (randomBrick < 95)
        {
            return purpleBrick;
        }
        else
        {
            return greyBrick;
        }
    }
}