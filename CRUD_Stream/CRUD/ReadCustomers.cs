namespace CRUD_Stream.CRUD
{
    public static class ReadCustomers
    {
        public static void ShowAll()
        {
            string filePath = "../../../Data/Customers.csv";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Inga kunder hittades.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

            Console.WriteLine("\nKunder:");
            for (int i = 1; i < lines.Length; i++) // hoppa över header
            {
                Console.WriteLine($"{i}. {lines[i]}");
            }

            Console.WriteLine("\nTryck ENTER för att återgå till menyn...");
            Console.ReadLine();
        }
    }

}
