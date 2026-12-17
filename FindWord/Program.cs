using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Xml.Serialization;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, ksu - tähistab tundmatut tähte ");
            
            string input = Console.ReadLine();
            //WordFinder meetod on vaja välja kutsuda
            //Kui meetodil on parameeter,siis see eeldab välja kuytsumisel ka parameetrit
            //milleks antud juhul on input
            //lisaks sellel ootab ka sama andmetüübina
            WordFinder(input);
        }

        private static void WordFinder(string choice)
        {
            Regex regularExp = new Regex(@"\b" + choice.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            //See kood loob regulaaravaldise, mille abil otsitakse tekstist etteantud sõna või mustrit.
            //Otsing algab sõna piirilt ning choice.Replace("-", "\\w") asendab sidekriipsud sõnamärkidega(tähed, numbrid või alakriipsud).
            //Lisaks kasutatakse seadeid, mis muudavad regulaaravaldise korduva kasutamise kiiremaks ning tagavad, et otsing ei eristaks suuri ja väikeseid tähti.

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane//Downloads//lemmad.txt", Encoding.Default))
                {
                    int lineNumber = 0;

                    while (sr.EndOfStream ==  false)
                    {
                        string line = sr.ReadLine();
                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if(matchCollection.Count > 0)
                            {
                                lineNumber++;
                                    Console.WriteLine(lineNumber + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
            }
            catch (Exception)
            {

                throw;

            }
        }
    }
}
