using CRUD_Stream.Data;
using CRUD_Stream.Display;

namespace CRUD_Stream
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreateCSV.CreateFile();

            int choice = 0;

            while (choice != 9)
            {
                Console.Clear();
                Menu.Show();
                choice = Menu.Read();
                Menu.CRUDAction(choice);
            }
        }
    }
}
