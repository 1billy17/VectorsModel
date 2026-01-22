namespace VectorsModel;

class Program
{
    static void Main()
    {
        Vector v1 = new Vector(3, 4);
        Vector v2 = new Vector(1, 2);
        Vector v3 = Vector.GenerateRandom(2);

        Console.WriteLine($"v1 = {v1}, |v1| = {v1.Magnitude}");
        Console.WriteLine($"v2 = {v2}");
        Console.WriteLine($"v1 + v2 = {v1 + v2}");
        Console.WriteLine($"Скалярное произведение: {v1.DotProduct(v2)}");
        Console.WriteLine($"Расстояние: {v1.DistanceTo(v2)}");

        Solver solver = new Solver();
        solver.AddVector(v1);
        solver.AddVector(v2);
        solver.AddVector(v3);

        Console.WriteLine($"Средний вектор: {solver.CalculateMean()}");
        Console.WriteLine($"Ближайший к v1: {solver.FindNearest(v1)}");
        Console.WriteLine($"Самый дальний от v1: {solver.FindFarthest(v1)}");

        solver.NormalizeAll();

        Console.WriteLine("После NormalizeAll:");
        foreach (var v in solver.Vectors)
            Console.WriteLine($"{v} | длина = {v.Magnitude}");
    }
}