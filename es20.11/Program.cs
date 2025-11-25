namespace es20._11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string NomeFileLettura;
            Console.WriteLine("Inserire il path del file da cui prendere i dati");
            NomeFileLettura = Console.ReadLine();
            while (!File.Exists(NomeFileLettura))
            {
                Console.WriteLine("File non trovato, reinserire il path del file da cui prendere i dati");
                NomeFileLettura = Console.ReadLine();
            }
            Console.WriteLine("inserire il nome del File in cui si vuole scrivere");
            string NomeFileScrittura = Console.ReadLine();
            while (string.IsNullOrEmpty(NomeFileScrittura))
            {
                Console.WriteLine("Nome file non valido, reinserire il nome del File in cui si vuole scrivere");
                NomeFileScrittura = Console.ReadLine();
            }
            StreamWriter sw = new StreamWriter(NomeFileScrittura);
            string[] righe = File.ReadAllLines(NomeFileLettura);

            foreach (string riga in righe)
            {
                int somma = 0;
                string[] n = riga.Split(',');
                foreach (string numero in n)
                {
                    if (int.TryParse(numero, out int num))
                    {
                        somma += num;
                    }
                }
                sw.WriteLine(somma);
            }
            sw.Close();
        }
    }
}
