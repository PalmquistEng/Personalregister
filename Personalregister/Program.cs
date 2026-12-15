using System.Numerics;

namespace Personalregister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // RunMenu();
            TestPrintEmployeeRegister();
        }

        private static List<Employee> employeeRegister = new List<Employee>();
        private static PrintConfig printConfig = new PrintConfig();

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
                        PrintEmployeeRegister(employeeRegister, printConfig);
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

        private static void PrintEmployeeRegister(List<Employee> employeeRegister, PrintConfig config)
        {
            Console.Clear();

            PrintTableHeader(config);

            foreach (var employee in employeeRegister)
            {
                Console.WriteLine(employee.ToTableRecord(config.NamePadding, config.SalaryPadding));
            }

            PrintTableFooter(config);

            Console.WriteLine("Tryck på valfri tangent för att återgå till menyn.");
            Console.ReadKey();
        }

        private static void PrintTableHeader(PrintConfig config)
        {
            string title = "************ Personalregister ************";

            Console.WriteLine(title);
            Console.WriteLine();

            string header = "Namn".PadRight(config.NamePadding) + "Årslön".PadRight(config.SalaryPadding) + "Månadslön";
            Console.WriteLine(header);

            Console.WriteLine(new string('-', config.NumberOfDashes));
        }

        private static void PrintTableFooter(PrintConfig config)
        {
            Console.WriteLine(new string('-', config.NumberOfDashes));
        }

        private static void TestPrintEmployeeRegister()
        {
            Employee employee1 = new Employee { Name = "Alice Svensson", YearlySalary = 60000 };
            Employee employee2 = new Employee { Name = "Bob Johansson", YearlySalary = 75000 };

            List<Employee> testEmployees = new List<Employee> { employee1, employee2 };
            PrintConfig config = new PrintConfig();

            PrintEmployeeRegister(testEmployees, config);
        }

    }
}
