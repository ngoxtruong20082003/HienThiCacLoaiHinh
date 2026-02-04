using System.Drawing;
using System.Runtime.InteropServices;

namespace HienThiCacLoaiHinh
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("_________MENU_________");
                Console.WriteLine("1.Print the rectangle");
                Console.WriteLine("2.Print the square triangle");
                Console.WriteLine("3.Print isosceles triangle");
                Console.WriteLine("4.Exit");
                Console.WriteLine("______________________");
                Console.Write("Enter your choice: ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Rectangle();
                        break;
                    case 2:
                        SquareTriangle();
                        break;
                    case 3:
                        IsoscelesTriangle();
                        break;
                    case 4:
                        Console.WriteLine("Exit");
                        break;

                    default:
                        Console.WriteLine("No choice");
                        break;
                }


            }
            while (choice != 4);
        }

        static void Rectangle()
        {
            Console.WriteLine("Nhap chieu rong: ");
            int w = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap chieu dai: ");
            int h = int.Parse(Console.ReadLine());

            for (int i = 1; i <= h; i++)
            {
                for (int j = 1; j <= w; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        static void SquareTriangle()
        {
            Console.WriteLine("Nhap chieu dai: ");
            int h = int.Parse(Console.ReadLine());

            int choice;
            Console.WriteLine("1.top-left,");
            Console.WriteLine("2.top-right");
            Console.WriteLine("3.botton-left");
            Console.WriteLine("4.botton-right");
            Console.WriteLine("Nhap lua chon: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Top-left:");
                    for (int i = h; i >= 1; i--)
                    {
                        for (int j = 1; j <= i; j++)
                            Console.Write("* ");
                        Console.WriteLine();
                    }
                    break;
                case 2:
                    Console.WriteLine("Top-right:");
                    for (int i = h; i >= 1; i--)
                    {
                        for (int j = 1; j <= h - i; j++)
                            Console.Write("  ");
                        for (int j = 1; j <= i; j++)
                            Console.Write("* ");
                        Console.WriteLine();
                    }
                    break;
                case 3:
                    Console.WriteLine("Bottom-left:");
                    for (int i = 1; i <= h; i++)
                    {
                        for (int j = 1; j <= i; j++)
                            Console.Write("* ");
                        Console.WriteLine();
                    }
                    break;
                case 4:
                    Console.WriteLine("Bottom-right:");
                    for (int i = 1; i <= h; i++)
                    {
                        for (int j = 1; j <= h - i; j++)
                            Console.Write("  ");
                        for (int j = 1; j <= i; j++)
                            Console.Write("* ");
                        Console.WriteLine();
                    }
                    break;
            }

        }

        static void IsoscelesTriangle()
        {
            Console.Write("Nhap chieu dai: ");
            int h = int.Parse(Console.ReadLine());

            for (int i = 1; i <= h; i++)
            {

                for (int j = 1; j <= h - i; j++)
                    Console.Write("  ");


                for (int j = 1; j <= 2 * i - 1; j++)
                    Console.Write("* ");

                Console.WriteLine();
            }
        }
    }
}
