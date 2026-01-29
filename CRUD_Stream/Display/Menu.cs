using CRUD_Stream.CRUD;

namespace CRUD_Stream.Display
{
    public static class Menu
    {
        public static void Show()
        {
            Console.WriteLine("1: Create a customer");
            Console.WriteLine("2: Read ALL customers");
            Console.WriteLine("3: Edit a customer");
            Console.WriteLine("4: Delete a customer");
            Console.WriteLine("9: Exit");
        }

        public static int Read()
        {
            Console.Write("Välj ett alternativ: ");
            return int.Parse(Console.ReadLine());
        }

        public static void CRUDAction(int menuChoice)
        {
            switch (menuChoice)
            {
                case 1:
                    CreateCustomer.Add();
                    break;

                case 2:
                    ReadCustomers.ShowAll();
                    break;
                case 3:
                    UpdateCustomer.Update();
                    break;

                case 9:
                    Console.WriteLine("Programmet avslutas...");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    break;
            }
        }
    }
}
