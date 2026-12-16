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
            string input = Console.ReadLine());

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
                    Console.Write("\n");
                    double ymbermoot = 2 * Math.PI * radius;
                    Console.WriteLine("Ringi ümbermõõt on: " + ymbermoot);

                    double pindala = Math.PI * (radius * radius);
                    Console.WriteLine("Ringi pindala on: " + pindala);
                    Console.ReadKey();

                }
            }
        }
    }
}
