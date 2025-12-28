using System;

class Program
{
    static void Main(string[] args)
    {
        // Meminta input nama
        Console.Write("Masukkan nama: ");
        string nama = Console.ReadLine();

        // Meminta input umur
        Console.Write("Masukkan umur: ");
        int umur = Convert.ToInt32(Console.ReadLine());

        // Menampilkan output
        Console.WriteLine($"Haloo {nama}, umur kamu {umur} tahun");

        Console.ReadKey(); // Supaya console tidak langsung tertutup
    }
}