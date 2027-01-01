using JetBrains.Annotations;
using SciFiArsenal;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrainingGroundCntrl : MonoBehaviour
{
    [SerializeField] private GameObject player;

    [SerializeField] private GameObject tileBasic;

    [SerializeField] private GameObject tileBlock;
    [SerializeField] private GameObject tileTurret1;
    [SerializeField] private GameObject tileTurret2;

    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int tileSize;

    private List<GameObject> tileList = new List<GameObject>();

    void Start()
    {
        StackTiles();
        DrawFloor();
    }

    private void StackTiles()
    {
        AddTile(tileBlock, 15);
        AddTile(tileTurret1, 1);
        //AddTile(tileTurret2, 1);

        int remainingTileCnt = (width * height) - tileList.Count;

        AddTile(tileBasic, remainingTileCnt);

        int n = width * height;

        for (int i = 0; i < n; i++)
        {
            int choice = Random.Range(0, n);

            GameObject temp = tileList[i];
            tileList[i] = tileList[choice];
            tileList[choice] = temp;
        }
    }

    private void AddTile(GameObject tile, int n)
    {
        for (int i = 0; i < n; i++)
        {
            tileList.Add(tile);
        }
    }

    private void DrawFloor()
    {
        for (int row = 0, tile = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++, tile++)
            {
                Vector3 position = new Vector3(col * tileSize, 0.0f, row * tileSize);
                GameObject go = Instantiate(tileList[tile], gameObject.transform);
                go.transform.position = position;

                if (go.TryGetComponent<TrackPlayerCntrl>(out TrackPlayerCntrl trackPlayerCntrl))
                {
                    trackPlayerCntrl.SetPlayer(player);
                }
            }
        }
    }
}
