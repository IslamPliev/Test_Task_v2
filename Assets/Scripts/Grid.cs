using System.Linq;
using UnityEngine;

public class Grid : MonoBehaviour
{
    [SerializeField] private Material[] _colours;

    public int ColorsCount => _colours != null ? _colours.Length : 0;

    private readonly Renderer[,] _cubeR = new Renderer[3, 3];
    private bool _isInitialized;

    public void Render(Matrix matrix)
    {
        if (!_isInitialized)
        {
            CacheCubeRenderers();
        }

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                int value = matrix.GetCellValue(r, c);
                _cubeR[r, c].material = _colours[value - 1];
            }
        }
    }

    private void CacheCubeRenderers()
    {
        var cubes = transform.Cast<Transform>()
            .Select(t => new { t, r = t.GetComponent<Renderer>() })
            .Where(x => x.r != null)
            .ToArray();

        float minY = cubes.Min(c => c.t.localPosition.y);
        float maxY = cubes.Max(c => c.t.localPosition.y);
        float minZ = cubes.Min(c => c.t.localPosition.z);
        float maxZ = cubes.Max(c => c.t.localPosition.z);

        bool gridUsesZ = (maxZ - minZ) > (maxY - minY);

        float[] xs = cubes.Select(c => c.t.localPosition.x)
                          .OrderBy(v => v)
                          .DistinctByRounded()
                          .ToArray();

        float[] rs = cubes.Select(c => gridUsesZ ? c.t.localPosition.z : c.t.localPosition.y)
                          .OrderByDescending(v => v)
                          .DistinctByRounded()
                          .ToArray();

        foreach (var c in cubes)
        {
            float x = c.t.localPosition.x;
            float rowAxis = gridUsesZ ? c.t.localPosition.z : c.t.localPosition.y;

            int col = IndexOfNearest(xs, x);
            int row = IndexOfNearest(rs, rowAxis);

            _cubeR[row, col] = c.r;
        }

        _isInitialized = true;
    }

    private static int IndexOfNearest(float[] arr, float value)
    {
        int best = -1;
        float bestD = float.MaxValue;
        for (int i = 0; i < arr.Length; i++)
        {
            float d = Mathf.Abs(arr[i] - value);
            if (d < bestD) { bestD = d; best = i; }
        }
        return best;
    }
}

public static class DistinctRoundedExt
{
    public static float[] DistinctByRounded(this IOrderedEnumerable<float> seq, float step = 0.01f)
    {
        return seq.Select(v => Mathf.Round(v / step) * step).Distinct().ToArray();
    }
}
