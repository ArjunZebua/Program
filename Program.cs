using System;

class Program
{
    static void Main()
    {
        Console.Write("Masukkan kalimat: ");
        string input = Console.ReadLine().ToUpper();

        int countA = 0, countI = 0, countR = 0, countT = 0, countK = 0, countJ = 0, countN = 0;

        foreach (char c in input)
        {
            switch (c)
            {
                case 'A': countA++; break;
                case 'I': countI++; break;
                case 'R': countR++; break;
                case 'T': countT++; break;
                case 'K': countK++; break;
                case 'J': countJ++; break;
                case 'N': countN++; break;
            }
        }

        string hasil = $"A{countA}I{countI}R{countR}T{countT}K{countK}J{countJ}NFOMG";
        Console.WriteLine(hasil);
    }
}
