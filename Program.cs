using System;

class Program
{
    static void Main()
    {
        int width, height;

        Console.Write("Введіть ширину: ");
        width = int.Parse(Console.ReadLine());

        Console.Write("Введіть висоту: ");
        height = int.Parse(Console.ReadLine());

        char[,] field = new char[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if ((i == 0 || i == height - 1) && (j == 0 || j == width - 1))
                    field[i, j] = '+';

                else if (i == 0 || i == height - 1)
                    field[i, j] = '-';
                else if (j == 0 || j == width - 1)
                    field[i, j] = '|';
                else
                    field[i, j] = ' ';
            }
        }
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
                Console.Write(field[i, j]);
            Console.WriteLine();
        }
    }
}

