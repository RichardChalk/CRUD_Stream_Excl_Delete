namespace CRUD_Stream.CRUD
{
    public static class UpdateCustomer
    {
        public static void Update()
        {
            string filePath = "../../../Data/Customers.csv";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Filen finns inte.");
                Console.ReadLine();
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length <= 1)
            {
                Console.WriteLine("Inga kunder att uppdatera.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Kunder:");
            for (int i = 1; i < lines.Length; i++) // 0 är header
            {
                Console.WriteLine($"{i}: {lines[i]}");
            }

            Console.Write("\nVälj kundnummer att uppdatera: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice >= lines.Length)
            {
                Console.WriteLine("Ogiltigt kundnummer.");
                Console.ReadLine();
                return;
            }

            Console.Write("Nytt FirstName: ");
            string firstName = Console.ReadLine();

            Console.Write("Nytt SurName: ");
            string surName = Console.ReadLine();

            Console.Write("Nytt Age (lämna tomt för ingen ålder): ");
            string ageInput = Console.ReadLine();
            int? age = int.TryParse(ageInput, out int parsedAge) ? parsedAge : null;

            lines[choice] = $"{firstName};{surName};{age}";
            File.WriteAllLines(filePath, lines);

            Console.WriteLine("\nKunden är uppdaterad! Tryck ENTER för att återgå till menyn...");
            Console.ReadLine();
        }
    }
}
