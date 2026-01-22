using System;
using System.Collections.Generic;
using System.Linq;

namespace VectorsModel;

public class Solver
{
    private readonly List<Vector> _vectors = new();

    public void AddVector(Vector vector)
    {
        if (vector == null)
            throw new ArgumentNullException(nameof(vector));

        if (_vectors.Count > 0 &&
            vector.Dimension != _vectors[0].Dimension)
            throw new InvalidOperationException("Размерность вектора не совпадает с коллекцией.");

        _vectors.Add(vector);
    }

    public Vector CalculateMean()
    {
        EnsureNotEmpty();

        int dim = _vectors[0].Dimension;
        double[] sum = new double[dim];

        foreach (var v in _vectors)
            for (int i = 0; i < dim; i++)
                sum[i] += v[i];

        return new Vector(sum.Select(x => x / _vectors.Count).ToArray());
    }

    public Vector FindNearest(Vector target)
    {
        EnsureNotEmpty();
        return _vectors.OrderBy(v => v.DistanceTo(target)).First();
    }

    public Vector FindFarthest(Vector target)
    {
        EnsureNotEmpty();
        return _vectors.OrderByDescending(v => v.DistanceTo(target)).First();
    }

    public void NormalizeAll()
    {
        EnsureNotEmpty();

        for (int i = 0; i < _vectors.Count; i++)
            _vectors[i] = _vectors[i].Normalize();
    }

    private void EnsureNotEmpty()
    {
        if (_vectors.Count == 0)
            throw new InvalidOperationException("Коллекция векторов пуста.");
    }

    public IEnumerable<Vector> Vectors => _vectors.AsReadOnly();
}