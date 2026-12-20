using System;
using System.Linq;
using UnityEngine;

public class Matrix
{
    private int[,] _bigMatrix;
    private readonly int[,] _smallMatrix = new int[3, 3];
    private Vector2Int _coord;
    private readonly System.Random _random = new System.Random();

    public Vector2Int Coord => _coord;

    public int GetCellValue(int row, int col)
    {
        return _smallMatrix[row, col];
    }

    public void LoadFromResource(string resourcePath, int maxColorsCount)
    {
        TextAsset ta = Resources.Load<TextAsset>(resourcePath);

        var lines = ta.text
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .ToArray();

        int rows = lines.Length;
        int cols = lines[0].Length;

        //Блок проверки всех ошибок входного файла:
        for (int r = 0; r < rows; r++)
        {
            if (lines[r].Length != cols)
                throw new FormatException($"Матрица не прямоугольная! Строка {r + 1} имеет длину {lines[r].Length}, ожидалось {cols}.");

            for (int c = 0; c < cols; c++)
            {
                int color = lines[r][c] - '0';
                if (color < 1 || color > maxColorsCount)
                    throw new FormatException($"Недопустимый символ '{lines[r][c]}' в строке {r + 1}, столбце {c + 1}. Разрешены цифры от 1 до {maxColorsCount}.");
            }
        }

        _bigMatrix = new int[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = lines[r][c];
                _bigMatrix[r, c] = ch - '0';
            }
        }
    }

    public void Randomize()
    {
        int x = _random.Next(0, Height);
        int y = _random.Next(0, Width);
        _coord = new Vector2Int(x, y);

        int h = Height;
        int w = Width;

        _smallMatrix[0, 0] = _bigMatrix[x, y];
        _smallMatrix[0, 1] = _bigMatrix[x, (y + 1) % w];
        _smallMatrix[0, 2] = _bigMatrix[x, (y + 2) % w];

        _smallMatrix[1, 0] = _bigMatrix[(x + 1) % h, y];
        _smallMatrix[2, 0] = _bigMatrix[(x + 2) % h, y];

        _smallMatrix[1, 1] = _bigMatrix[(x + 1) % h, (y + 1) % w];
        _smallMatrix[2, 1] = _bigMatrix[(x + 2) % h, (y + 1) % w];

        _smallMatrix[1, 2] = _bigMatrix[(x + 1) % h, (y + 2) % w];
        _smallMatrix[2, 2] = _bigMatrix[(x + 2) % h, (y + 2) % w];
    }

    // Вверх - W
    public void MoveUp()
    {
        int x = _coord.x;
        int y = _coord.y;

        int t0 = _smallMatrix[1, 0];
        int t1 = _smallMatrix[1, 1];
        int t2 = _smallMatrix[1, 2];

        _smallMatrix[1, 0] = _smallMatrix[0, 0];
        _smallMatrix[1, 1] = _smallMatrix[0, 1];
        _smallMatrix[1, 2] = _smallMatrix[0, 2];

        _smallMatrix[2, 0] = t0;
        _smallMatrix[2, 1] = t1;
        _smallMatrix[2, 2] = t2;

        int h = Height;
        int w = Width;

        int nx = Mod(x - 1, h);

        _smallMatrix[0, 0] = _bigMatrix[nx, y];
        _smallMatrix[0, 1] = _bigMatrix[nx, (y + 1) % w];
        _smallMatrix[0, 2] = _bigMatrix[nx, (y + 2) % w];

        _coord = new Vector2Int(nx, y);
    }

    // Вниз - S
    public void MoveDown()
    {
        int x = _coord.x;
        int y = _coord.y;

        int t0 = _smallMatrix[1, 0];
        int t1 = _smallMatrix[1, 1];
        int t2 = _smallMatrix[1, 2];

        _smallMatrix[1, 0] = _smallMatrix[2, 0];
        _smallMatrix[1, 1] = _smallMatrix[2, 1];
        _smallMatrix[1, 2] = _smallMatrix[2, 2];

        _smallMatrix[0, 0] = t0;
        _smallMatrix[0, 1] = t1;
        _smallMatrix[0, 2] = t2;

        int h = Height;
        int w = Width;

        int bottomX = (x + 3) % h;

        _smallMatrix[2, 0] = _bigMatrix[bottomX, y];
        _smallMatrix[2, 1] = _bigMatrix[bottomX, (y + 1) % w];
        _smallMatrix[2, 2] = _bigMatrix[bottomX, (y + 2) % w];

        int nx = (x + 1) % h;
        _coord = new Vector2Int(nx, y);
    }

    // Вправо - D
    public void MoveRight()
    {
        int x = _coord.x;
        int y = _coord.y;

        int t0 = _smallMatrix[0, 1];
        int t1 = _smallMatrix[1, 1];
        int t2 = _smallMatrix[2, 1];

        _smallMatrix[0, 1] = _smallMatrix[0, 2];
        _smallMatrix[1, 1] = _smallMatrix[1, 2];
        _smallMatrix[2, 1] = _smallMatrix[2, 2];

        _smallMatrix[0, 0] = t0;
        _smallMatrix[1, 0] = t1;
        _smallMatrix[2, 0] = t2;

        int h = Height;
        int w = Width;

        int rightY = (y + 3) % w;

        _smallMatrix[0, 2] = _bigMatrix[x, rightY];
        _smallMatrix[1, 2] = _bigMatrix[(x + 1) % h, rightY];
        _smallMatrix[2, 2] = _bigMatrix[(x + 2) % h, rightY];

        int ny = (y + 1) % w;
        _coord = new Vector2Int(x, ny);
    }

    // Влево - A
    public void MoveLeft()
    {
        int x = _coord.x;
        int y = _coord.y;

        int t0 = _smallMatrix[0, 1];
        int t1 = _smallMatrix[1, 1];
        int t2 = _smallMatrix[2, 1];

        _smallMatrix[0, 1] = _smallMatrix[0, 0];
        _smallMatrix[1, 1] = _smallMatrix[1, 0];
        _smallMatrix[2, 1] = _smallMatrix[2, 0];

        _smallMatrix[0, 2] = t0;
        _smallMatrix[1, 2] = t1;
        _smallMatrix[2, 2] = t2;

        int h = Height;
        int w = Width;

        int leftY = Mod(y - 1, w);

        _smallMatrix[0, 0] = _bigMatrix[x, leftY];
        _smallMatrix[1, 0] = _bigMatrix[(x + 1) % h, leftY];
        _smallMatrix[2, 0] = _bigMatrix[(x + 2) % h, leftY];

        _coord = new Vector2Int(x, leftY);
    }

    private int Height => _bigMatrix.GetLength(0);
    private int Width => _bigMatrix.GetLength(1);
    private static int Mod(int a, int m) => ((a % m) + m) % m;
}
