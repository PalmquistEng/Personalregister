using System.Numerics;
using System.Runtime.CompilerServices;

namespace Personalregister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Menu menu = new Menu(employeeRegister, printConfig);
            //menu.RunMenu();
            TestPrintEmployeeRegister();
        }

        private static List<Employee> employeeRegister = new List<Employee>();
        private static PrintConfig printConfig = new PrintConfig();



        private static void TestPrintEmployeeRegister()
        {
            Employee employee1 = new Employee { Name = "Alice Svensson", YearlySalary = 60000 };
            Employee employee2 = new Employee { Name = "Bob Johansson", YearlySalary = 75000 };
            Employee employee3 = new Employee { Name = "Charlie Andersson", YearlySalary = 90000 };

            List<Employee> testEmployees = new List<Employee> { employee1, employee2, employee3 };
            PrintConfig config = new PrintConfig();

            Menu.PrintEmployeeRegister(testEmployees, config);
        }

    }
}
