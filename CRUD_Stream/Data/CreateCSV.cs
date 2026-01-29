namespace CRUD_Stream.Data
{
    public static class CreateCSV
    {
        public static void CreateFile()
        {
            string filePath = "../../../Data/Customers.csv";

            if (!File.Exists(filePath))
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("FirstName;SurName;Age");
                }
            }
        }
    }
}
