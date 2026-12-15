using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister
{
    public class Menu
    {
        public Menu(List<Employee> employeeRegister, PrintConfig printConfig)
        {
            Menu.employeeRegister = employeeRegister;
            Menu.printConfig = printConfig;
        }

        public static List<Employee> employeeRegister { get; set; }
        public static PrintConfig printConfig { get; set; }

        private static void AddEmployee(List<Employee> employeeRegister)
        {
            Console.Write("Ange namn på anställd: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Namnet kan inte vara tomt. Försök igen.");
                AddEmployee(employeeRegister);
                return;
            }

            Console.Write($"Ange årslön för {name}: ");
            string salaryInput = Console.ReadLine();

            if (!decimal.TryParse(salaryInput, out decimal salary))
            {
                Console.WriteLine("Ogiltig inmatning för årslön. Försök igen.");
                AddEmployee(employeeRegister);
                return;
            }
            int id = employeeRegister.Count + 1; // This can be improved to ensure unique IDs

            Employee employee = new Employee(id, name, salary);
            employeeRegister.Add(employee);
        }


        public void RunMenu()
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

        public static void PrintEmployeeRegister(List<Employee> employeeRegister, PrintConfig config)
        {
            Console.Clear();

            PrintTableHeader(config);

            foreach (var employee in employeeRegister)
            {
                Console.WriteLine(employee.ToTableString(config.NamePadding, config.SalaryPadding));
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

            string header = "Namn".PadRight(config.NamePadding) + "Årslön (kr)".PadRight(config.SalaryPadding) + "Månadslön (kr)";
            Console.WriteLine(header);

            Console.WriteLine(new string('-', config.NumberOfDashes));
        }

        private static void PrintTableFooter(PrintConfig config)
        {
            Console.WriteLine(new string('-', config.NumberOfDashes));
        }
    }
}
