namespace esserciziStringhe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Progetto 1");

            Console.WriteLine("inserisci il tuo nome");

            string nomeUtente = Console.ReadLine();

            string pulita = nomeUtente.Trim();

            Console.WriteLine(nomeUtente.ToUpper());

            int lunghezza = pulita.Length;
            Console.WriteLine("La lunghezza e' di " + lunghezza);
        }
    }
}