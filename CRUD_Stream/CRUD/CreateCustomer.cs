namespace CRUD_Stream.CRUD
{
    public static class CreateCustomer
    {
        public static void Add()
        {
            Console.Write("First name: ");
            string firstName = Console.ReadLine();

            Console.Write("Surname: ");
            string surName = Console.ReadLine();

            Console.Write("Age (optional): ");
            string ageInput = Console.ReadLine();
            int? age = int.TryParse(ageInput, out int parsedAge) ? parsedAge : null;

            using (StreamWriter writer = new StreamWriter("../../../Data/Customers.csv", true))
            {
                writer.WriteLine($"{firstName};{surName};{age}");
            }
        }
    }
}
