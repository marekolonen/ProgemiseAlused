using System.Reflection;

namespace Kujundid_2
{
    internal class Program
    {
        static void Main(string[] args)
            
        {
            Console.WriteLine("Vali kujund:");
            Console.WriteLine("1. Ring");
            Console.WriteLine("2. Ristkülik");
            Console.WriteLine("3. Romb");
            Console.WriteLine("4. Risttahukas");


            string valik = Console.ReadLine();

            if (valik == "1")
            {
                Ring();
            }
            else if (valik == "2")
            {
                Ristkylik();
            }
            else if (valik == "3")
            {
                Romb();
            }
            else if (valik == "4")
            {
                Risttahukas();
            }
            else
            {
                Console.WriteLine("Vale valik!");
            }

            static void Ring()
            {
                Console.WriteLine("Ring");
                Console.Write("Sisesta ringi raadius (r): ");

                double r = Convert.ToDouble(Console.ReadLine());

                //ei osand teha

                double ymbermoot = 2 * Math.PI * r;
                Console.WriteLine("Ringi ümbermõõt on: " + ymbermoot);

                double pindala = Math.PI * (r * r);
                Console.WriteLine("Ringi pindala on: " + pindala);
            }

            static void Ristkylik()
            {
                
                Console.WriteLine("Ristkülik");
                Console.Write("Sisesta laius (a)");
                Console.Write("Sisesta kõrgus (b)");


                double laius = Convert.ToDouble(Console.ReadLine());
                double kõrgus = Convert.ToDouble(Console.ReadLine());

                for (int i = 0; i < kõrgus; i++)
                {
                for (int j = 0; j < laius; j++)

                    Console.WriteLine();

                    Console.Write("*");

                }
                double ümbermoot = laius * kõrgus;
                double pindala = 2 * (laius + kõrgus);

                Console.WriteLine("Ümbermõõt on: " + ümbermoot);
                Console.WriteLine("Pindala on: " + pindala);
            }
            static void Romb()
            {
                Console.WriteLine("Romb");
                Console.Write("Sisesta rombi külg:");
                double külg = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("------------------------------------");
                Console.WriteLine("\n\n");
                int i, j, r;

                Console.WriteLine("Sisesta ridade arv: ");
                r = Convert.ToInt32(Console.ReadLine());

                for (i = 0; i <= r; i++)
                {
                for (j = 1; j <= r - i; j++)
                        Console.Write(" ");

                for (j = 1; j <= 2 * i - 1; j++)
                    Console.Write("*");
                    Console.WriteLine();

                    Console.Write("\n");
                }
                {
                    for (i = r - 1; i >= 1; i--)
                    
                    for (j = 1; j <= r - i; j++)
                         Console.Write(" ");

                    for (j = 1; j <= 2 * i - 1; j++)
                        Console.Write("*");
                        Console.WriteLine();

                        Console.Write("\n");
                    }
                        double ymbermoot = 4 * külg;
                        Console.WriteLine("Ümbermõõt on: " + ymbermoot);
                    }
                    static void Risttahukas()
                    {
                        Console.WriteLine("Risttahukas");
                        Console.Write("Sisesta pikkus: ");
                        Console.Write("Sisesat laius: ");
                        Console.Write("Sisesta kõrgus: ");

                        double pikkus = Convert.ToDouble(Console.ReadLine());
                        double laius = Convert.ToDouble(Console.ReadLine());
                        double kõrgus = Convert.ToDouble(Console.ReadLine());

                        double ruumala = pikkus * laius * kõrgus;
                        double täispindala = 2 * (pikkus * laius + pikkus * kõrgus + laius * kõrgus);

                        Console.WriteLine("Ruumala on: " + ruumala);
                        Console.WriteLine("Täispindala on: " + täispindala);


                    }
                }
            }
        }
