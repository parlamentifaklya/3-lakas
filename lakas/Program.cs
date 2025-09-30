using System;
using System.Collections.Generic;
using System.Linq;

class Lakas
{
    private int _alapterulet;
    private int _ar;

    public Lakas(int alapterulet, int ar)
    {
        _alapterulet = alapterulet;
        _ar = ar;
    }

    public int Alapterulet { get { return _alapterulet; } }
    public int Ar { get { return _ar; } }
}

class Program
{
    static void Main(string[] args)
    {
        int lakasokSzama;
        int.TryParse(Console.ReadLine(), out lakasokSzama);
        var lakasok = Enumerable.Range(1, lakasokSzama).Select(x =>
        {
            while (true)
            {
                var line = Console.ReadLine();
                var parts = line.Split(' ');
                if (parts.Length == 2 && int.TryParse(parts[0], out int alapterulet) && int.TryParse(parts[1], out int ar))
                {
                    return new { Index = x, Lakas = new Lakas(alapterulet, ar) };
                }
                else
                {
                    throw new Exception("Invalid input format. Please enter two integers separated by a space.");
                }
            }
        }).ToDictionary(x => x.Index, x => x.Lakas);

        //1 feladat
        Console.WriteLine($"{lakasok.OrderByDescending(x => x.Value.Ar).First().Key}");

        //2 feladat
        Console.WriteLine($"{lakasok.Count(x => x.Value.Alapterulet > 100 && x.Value.Ar < 40)}");

        //3 feladat
        Console.WriteLine($"{lakasok.Select(x => x.Value.Alapterulet).Distinct().Count()}");

        //4 feladat
        List<int> NagyobbMint100(Dictionary<int, Lakas> input) => input.Where(x => x.Value.Ar > 100).Select(x => x.Key).ToList();
        Console.WriteLine(string.Join(" ", NagyobbMint100(lakasok).Count, string.Join(" ", NagyobbMint100(lakasok))));
    }

}