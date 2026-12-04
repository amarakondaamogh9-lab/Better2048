using UnityEngine;
using System.Collections.Generic;

public class Board : MonoBehaviour
{
    public Tile tilePrefab;
    public Transform gridParent;
    public int size = 4;

    int[,] grid;
    Tile[,] tiles;

    void Start()
    {
        grid = new int[size, size];
        tiles = new Tile[size, size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                tiles[x, y] = Instantiate(tilePrefab, gridParent);
            }
        }

        SpawnTile();
        SpawnTile();

        Refresh();
    }

    void Refresh()
    {
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                tiles[x, y].SetValue(grid[x, y]);
            }
        }
    }

    void SpawnTile()
    {
        List<Vector2Int> empty = new List<Vector2Int>();

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (grid[x, y] == 0)
                {
                    empty.Add(new Vector2Int(x,y));
                }
            }
        }

        if (empty.Count == 0)
        {
            return;
        }

        Vector2Int cell = empty[Random.Range(0, empty.Count)];

        if (Random.value < 0.9f)
        {
            grid[cell.x, cell.y] = 2;
        }
        else
        {
            grid[cell.x, cell.y] = 4;
        }
    }
}