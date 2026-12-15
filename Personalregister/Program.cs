namespace Personalregister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunMenu();
        }

        private static List<Employee> employeeRegister = new List<Employee>();

        private static void AddEmployee(List<Employee> employeeRegister)
        {
            Console.Write("Ange namn på anställd: ");
            string name = Console.ReadLine();

            Console.Write("Ange årslön för anställd: ");
            double salary = Convert.ToDouble(Console.ReadLine());
            
            Employee employee = new Employee { Name = name, YearlySalary = salary };
            employeeRegister.Add(employee);
        }


        private static void RunMenu()
        {
            bool exit = false;
            while (!exit)
            {
                PrintMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEmployee(employeeRegister);
                        break;
                    case "2":
                        PrintEmployeeRegister(employeeRegister);
                        break;
                    case "3":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;
                }
            }
        }


        private static void PrintMainMenu()
        {
            Console.Clear();
            Console.WriteLine("Välkommen till personalregistret");
            Console.WriteLine("1. Lägg till anställd");
            Console.WriteLine("2. Skriv ut regsistret;");
            Console.WriteLine("3. Avsluta");
            Console.Write("Välj ett alternativ: ");
        }

        private static void PrintEmployeeRegister(List<Employee> employeeRegister)
        {
            Console.Clear();
            Console.WriteLine("Personalregister:");
            foreach (var employee in employeeRegister)
            {
                Console.WriteLine(employee.ToString());
            }
            Console.WriteLine("Tryck på valfri tangent för att återgå till menyn.");
            Console.ReadKey();
        }

    }
}
