using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class Board : MonoBehaviour
{
    public Tile tilePrefab;
    public Transform gridParent;
    public int size = 4;
    public TextMeshProUGUI scoreText;

    int[,] grid;
    Tile[,] tiles;
    int score;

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

    void Update()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
        {
            MoveLeft();
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
        {
            MoveRight();
        }
        else if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
        {
            MoveUp();
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
        {
            MoveDown();
        }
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

        scoreText.text = "Score: " + score;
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
                score += numbers[i] * 2;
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

    void MoveLeft()
    {
        bool changed = false;

        for (int y = 0; y < size; y++)
        {
            int[] row = new int[size];
            for (int x = 0; x < size; x++)
            {
                row[x] = grid [x, y];
            }

            int[] result = SlideLine(row);

            for (int x = 0; x < size; x++)
            {
                if (grid[x, y] != result[x])
                {
                    changed = true;
                }
                grid[x, y] = result[x];
            }
        }

        if (changed)
        {
            SpawnTile();
            Refresh();
        }
    }

    void MoveRight()
    {
        bool changed = false;

        for (int y = 0; y < size; y++)
        {
            int[] row = new int[size];
            for (int x = 0; x < size; x++)
            {
                row[x] = grid[size - 1 - x, y];
            }

            int[] result = SlideLine(row);

            for (int x = 0; x < size; x++)
            {
                if (grid[size - 1 - x, y] != result[x])
                {
                    changed = true;
                }
                grid[size - 1 - x, y] = result[x];
            }
        }

        if (changed)
        {
            SpawnTile();
            Refresh();
        }
    }

    void MoveUp()
    {
        bool changed = false;

        for (int x = 0; x < size; x++)
        {
            int[] column = new int[size];
            for (int y = 0; y < size; y++)
            {
                column[y] = grid[x, y];
            }

            int[] result = SlideLine(column);

            for (int y = 0; y < size; y++)
            {
                if (grid[x, y] != result[y])
                {
                    changed = true;
                }
                grid[x, y] = result[y];
            }
        }

        if (changed)
        {
            SpawnTile();
            Refresh();
        }
    }

    void MoveDown()
    {
        bool changed = false;

        for (int x = 0; x < size; x++)
        {
            int[] column = new int[size];
            for (int y = 0; y < size; y++)
            {
                column[y] = grid[x, size - 1 - y];
            }

            int[] result = SlideLine(column);

            for (int y = 0; y < size; y++)
            {
                if (grid[x, size - 1 - y] != result[y])
                {
                    changed = true;
                }
                grid[x, size - 1 - y] = result[y];
            }
        }

        if (changed)
        {
            SpawnTile();
            Refresh();
        }
    }
}