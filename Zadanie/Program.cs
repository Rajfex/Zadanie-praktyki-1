namespace Zadanie
{
    internal class Program
    {
        static int kilometry()
        {
            Console.Write("Podaj ile kilometrow: ");

            int kilometry = Convert.ToInt32(Console.ReadLine());
            int metry = kilometry * 1000;

            string scierzkaPliku = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(scierzkaPliku, "metry.txt")))
            {
                outputFile.WriteLine(metry);
            }

            return metry;
        }

        static void FizzBuzz()
        {
            for (int i = 0; i < 100; i++)
            {
                if (i % 3 == 0 && i % 5 == 0) 
                {
                    Console.WriteLine("FizzBuzz");
                } 
                else if(i % 3 == 0) 
                {
                    Console.WriteLine("Fizz");
                } 
                else if(i % 5 == 0) 
                {
                    Console.WriteLine("Buzz");
                } 
                else 
                {
                    Console.WriteLine(i);
                }
            }
        }

        // jesli parametr dostanie wartosc -1 ciag jest liczony z pliku, jesli inna liczbe to liczy ciag z wartosci w parametrze
        static int Fibonacci(int ile)
        {
            if(ile == -1)
            {
                string ileFibonacci = File.ReadAllText(@"c:\temp\Fibbonacci.txt");

                if (ileFibonacci != "")
                {
                    
                    return Fibonacci(Convert.ToInt32(ileFibonacci));
                }

                return 0;
            }
            else 
            { 
                if (ile <= 0)
                {
                    return 0;
                }
                if(ile == 1)
                {
                    return 1;
                }
                else
                {
                    return Fibonacci(ile - 1) + Fibonacci(ile - 2);
                }
            }


        }

        static void Main(string[] args)
        {
            Console.WriteLine(kilometry());
            Console.WriteLine("======= FizBuzz ==========");
            FizzBuzz();
            Console.WriteLine("======= Fibonacci ==========");
            Console.WriteLine(Fibonacci(-1));

        }
    }
}
