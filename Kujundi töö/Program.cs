namespace Kujundid
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali kujund:");
            Console.WriteLine("1. Püramiid");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Ruut");
            Console.WriteLine("4. Trapets");
            string input = Console.ReadLine();
            if (input == "1")
                Console.WriteLine("Sisesta ridade arv: ");
            Console.WriteLine("\n\n");
            int i, j, n;
            n = Convert.ToInt32(Console.ReadLine());
            for (i = 0; i < n; i++)
            {
                for (j = 1; j <= n - i; j++)
                    Console.Write(" ");

                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");

                }
                {
                    double ymbermoot = i + j + n;
                    Console.WriteLine("Püramiidi ümbermõõt on : " + ymbermoot);
                    Console.ReadKey();

                    if (input == "2")
                        Console.WriteLine("Sisesta ristküliku kahe külje mõõdud");
                    Console.WriteLine("Pikkus");
                    double height = double.Parse(Console.ReadLine());
                    Console.WriteLine("Laius");
                    double width = double.Parse(Console.ReadLine());

                    for (int row = 1; row <= height; row++)
                    {
                        for (int column = 1; column <= width; column++)
                        {
                            string mark;
                            if (row == column || row + column <= +1)
                            {
                                mark = "*";
                            }
                            else
                            {
                                mark = "*";
                            }
                            Console.Write(mark);
                        }
                        Console.WriteLine();
                        double ymbermoot = 2 * Math.PI * radius;
                        Console.WriteLine("Ringi ümbermõõt on: " + ymbermoot);

                        double pindala = Math.PI * (radius * radius);
                        Console.WriteLine("Ringi pindala on: " + pindala);
                        Console.ReadKey();

                        if (input == "3")
                        {

                        }
                    }
                }
            }
        }
    }
}

