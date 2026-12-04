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

        Debug.Log(string.Join(", ", SlideLine(new int[] { 2, 0, 2, 4 })));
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

    int[] SlideLine(int [] line)
    {
        List<int> numbers = new List<int>();

        foreach (int n in line)
        {
            if (n != 0)
            {
                numbers.Add(n);
            }
        }

        List<int> result = new List<int>();

        for (int i = 0; i < numbers.Count; i++)
        {
            if (i + 1 < numbers.Count && numbers[i] == numbers[i + 1])
            {
                result.Add(numbers[i] * 2);
                i++;
            }
            else
            {
                result.Add(numbers[i]);
            }
        }

        while (result.Count < size)
        {
            result.Add(0);
        }

        return result.ToArray();
    }
}