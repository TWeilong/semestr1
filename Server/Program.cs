using SW.Data;

namespace SW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var connectionString =
            "Host=localhost;Port=5432;Database=SWCards;Username=postgres;Password=170824";

            var cardRepository = new CardRepository(connectionString);

            var http = new Http();
            http.Start(cardRepository);
        }
    }
}