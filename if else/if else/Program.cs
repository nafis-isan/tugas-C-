using System;

class Program
{
    static void Main()
    {
        int Umur;

        Console.Write("Masukkan usia: ");
        Umur = Convert.ToInt32(Console.ReadLine());

        if (Umur < 12)
        {
            Console.WriteLine(" Kamu masih anak-anak");
        }
        else if (Umur >= 12 && Umur <= 17)
        {
            Console.WriteLine("Kamu sudah Remaja");
        }
        else if (Umur >= 18 && Umur <= 59)
        {
            Console.WriteLine("Kamu sudah Dewasa");
        }
        else
        {
            Console.WriteLine("Kamu sudah Tua");
        }
        Console.ReadLine();
    }
}