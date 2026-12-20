using System;
using UnityEngine;
using VContainer.Unity;

public class Controller : IStartable, ITickable
{
    private readonly Matrix _matrix;
    private readonly Grid _grid;
    private bool _isFailed;

    public Controller(Matrix matrix, Grid grid)
    {
        _matrix = matrix;
        _grid = grid;
    }

    public void Start()
    {
        try
        {
            _matrix.LoadFromResource("TextFiles/text", _grid.ColorsCount);
            _matrix.Randomize();
            _grid.Render(_matrix);
            LogState();
        }
        catch (Exception ex)
        {
            _isFailed = true;
            Debug.LogError($"Ошибка: {ex.Message}");
        }
    }

    public void Tick()
    {
        if (_isFailed) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            _matrix.Randomize();
            _grid.Render(_matrix);
            LogState();
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            _matrix.MoveUp();
            _grid.Render(_matrix);
            LogState();
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            _matrix.MoveDown();
            _grid.Render(_matrix);
            LogState();
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            _matrix.MoveRight();
            _grid.Render(_matrix);
            LogState();
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            _matrix.MoveLeft();
            _grid.Render(_matrix);
            LogState();
        }
    }

    private void LogState()
    {
        Debug.Log($"Координаты = ({_matrix.Coord.x}, {_matrix.Coord.y})");
    }
}
