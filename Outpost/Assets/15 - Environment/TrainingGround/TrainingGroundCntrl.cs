using SciFiArsenal;
using UnityEngine;

public class TrainingGroundCntrl : MonoBehaviour
{
    [SerializeField] private GameObject tileBasic;
    [SerializeField] private GameObject tileBlock;

    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int tileSize;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DrawFloor();
    }

    private void DrawFloor()
    {
        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                Vector3 position = new Vector3(col * tileSize, 0.0f, row * tileSize);
                GameObject tile = (Random.Range(0, 7) == 0) ? tileBlock : tileBasic;
                GameObject go = Instantiate(tile, gameObject.transform);
                go.transform.position = position;
            }
        }
    }

    private void xxxDrawFloor()
    {
        for (int row = -height/2; row <= height/2; row++)
        {
            for (int col = -width/2; col <= width/2; col++)
            { 
                Vector3 position = new Vector3(col * tileSize, 0.0f, row * tileSize);
                GameObject go = Instantiate(tileBasic, gameObject.transform);
                go.transform.position = position;
            }
        }
    }
}
