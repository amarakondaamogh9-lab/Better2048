using UnityEngine;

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

        grid[0, 0] = 2;
        grid[3, 1] = 64;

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
}