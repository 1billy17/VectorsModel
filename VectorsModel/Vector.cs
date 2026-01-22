using System;
using System.Linq;

namespace VectorsModel;

public sealed class Vector
{
    private readonly double[] _coordinates;

    public int Dimension => _coordinates.Length;

    public double this[int index]
    {
        get
        {
            if (index < 0 || index >= Dimension)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _coordinates[index];
        }
    }

    public double Magnitude => Math.Sqrt(_coordinates.Sum(x => x * x));

    public Vector(params double[] coordinates)
    {
        if (coordinates == null || coordinates.Length == 0)
            throw new ArgumentException("Вектор должен содержать хотя бы одну координату.");

        _coordinates = coordinates.ToArray();
    }
    

    public static Vector operator +(Vector a, Vector b)
    {
        CheckDimensions(a, b);
        return new Vector(a._coordinates.Select((x, i) => x + b._coordinates[i]).ToArray());
    }

    public static Vector operator -(Vector a, Vector b)
    {
        CheckDimensions(a, b);
        return new Vector(a._coordinates.Select((x, i) => x - b._coordinates[i]).ToArray());
    }

    public static Vector operator *(Vector v, double scalar)
    {
        return new Vector(v._coordinates.Select(x => x * scalar).ToArray());
    }

    public static Vector operator *(double scalar, Vector v) => v * scalar;
    

    public double DotProduct(Vector other)
    {
        CheckDimensions(this, other);
        return _coordinates.Select((x, i) => x * other._coordinates[i]).Sum();
    }

    public double DistanceTo(Vector other)
    {
        CheckDimensions(this, other);
        return Math.Sqrt(_coordinates.Select((x, i) => Math.Pow(x - other._coordinates[i], 2)).Sum());
    }

    public Vector Normalize()
    {
        double mag = Magnitude;
        if (mag == 0)
            throw new InvalidOperationException("Нельзя нормализовать нулевой вектор.");

        return this * (1.0 / mag);
    }

    public static Vector GenerateRandom(int dimension, double min = -10, double max = 10)
    {
        if (dimension <= 0)
            throw new ArgumentOutOfRangeException(nameof(dimension));

        var rnd = new Random();
        var data = new double[dimension];

        for (int i = 0; i < dimension; i++)
            data[i] = rnd.NextDouble() * (max - min) + min;

        return new Vector(data);
    }

    private static void CheckDimensions(Vector a, Vector b)
    {
        if (a.Dimension != b.Dimension)
            throw new InvalidOperationException("Размерности векторов не совпадают.");
    }

    public override string ToString() => $"({string.Join(", ", _coordinates)})";
}