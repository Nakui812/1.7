internal class Program
    {
        static int contatore = 0;
        static object lockContatore = new object();

        static void IncrementaTanteVolte()
        {
            for (int i = 0; i < 10_000_000; i++)
            {
                lock (lockContatore)
                    contatore++;
            }
        }

        static void Main()
        {
            contatore = 0;
            var t1 = new Thread(IncrementaTanteVolte);
            var t2 = new Thread(IncrementaTanteVolte);
            t1.Start(); t2.Start();
            t1.Join(); t2.Join();
            Console.WriteLine($"Contatore: {contatore}");
        }
    }
