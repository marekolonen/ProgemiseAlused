namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //vaja teha string array h, e, l, l, o
            //kasuta for loopi iga tähe välja printimisel

            string[] letter = { "H", "e", "l", "l", "o" };

            for (int i = 0; i < letter.Length; i++)
            {
                Console.WriteLine(letter[i]);
            }

            Console.WriteLine("--------------------------------");
            //kasutage foreachi , et saada sama tulemus

            foreach (string i in letter)
            {
                Console.WriteLine(i);
            }
        }
    }
}
