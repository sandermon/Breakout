using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class GnarBricks : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject prefabeSoft; //for  health 1
    public GameObject prefabeHard; // for health 2
    public int rows, columns;
    public float xSpasing, ySpacing;
    private float widthBrickContainer, hightBrickContainer;
    private GameObject prefCreated;
    public int TotalBricks;

    public void CreateBricks()
    {


        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        
        
        // size BrickContainer
        BoxCollider2D BrickContainer = GetComponent<BoxCollider2D>();
        Vector2 sizeBrickContainer = BrickContainer.size;
        Vector2 positionBrickContainer = BrickContainer.transform.position;
        widthBrickContainer = sizeBrickContainer.x;
        hightBrickContainer = sizeBrickContainer.y;


        // size Brick
        BoxCollider2D BrickSoft = prefabeSoft.GetComponent<BoxCollider2D>();
        Vector2 sizeBrickSoft = BrickSoft.size;
        float widthBrick = sizeBrickSoft.x * prefabeSoft.transform.lossyScale.x;
        float hightBrick = sizeBrickSoft.y * prefabeSoft.transform.lossyScale.y;


        // start point for creat Bricks up-left
        xSpasing = 10;
        ySpacing = 10;
        float up_leftContainerX = positionBrickContainer.x - (widthBrickContainer / 2f);
        float up_lefContainerY = positionBrickContainer.y + (hightBrickContainer / 2f);
        float startX = up_leftContainerX + (widthBrick / 2);
        float startY = up_lefContainerY - (hightBrick / 2) - ySpacing;


        // Number of columns and rows
        rows = Mathf.FloorToInt(widthBrickContainer / (widthBrick + xSpasing));
        columns = Mathf.FloorToInt(hightBrickContainer / (hightBrick + ySpacing));


        // To center the bricks 
        float leftPadding = widthBrickContainer - (((rows - 1) * xSpasing) + (rows * widthBrick));



        // Building a network of bricks
        for (int i = 0; i < columns; i++)
        {
            float startXinColumns = startX + (leftPadding / 2);
            for (int j = 0; j < rows; j++)
            {

                int randHealth = UnityEngine.Random.Range(1, 3);
                if (randHealth == 1)
                {
                    prefCreated = prefabeSoft;
                }
                else if (randHealth == 2)
                {
                    prefCreated = prefabeHard;
                }

                Vector2 posTest = new Vector2(startXinColumns, startY);
                Instantiate(prefCreated, posTest, quaternion.identity, transform);
                startXinColumns += widthBrick + xSpasing;
                TotalBricks++;
            }

            startY -= hightBrick + ySpacing;
            

        }

    }
}
