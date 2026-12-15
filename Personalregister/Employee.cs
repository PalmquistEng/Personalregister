using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister
{
    public class Employee
    {
        public Employee() { }
        public Employee(int id, string name, decimal yearlySalary)
        {
            Id = id;
            Name = name;
            YearlySalary = yearlySalary;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal YearlySalary { get; set; }

        public override string ToString()
        {
            decimal monthlySalary = YearlySalary / 12;
            return $"{Name}\t{YearlySalary.ToString("F2")}\t{monthlySalary.ToString("F2")}";
        }
        public string ToTableString(int namePadding, int salaryPadding)
        {
            decimal monthlySalary = YearlySalary / 12;
            return $"{Name.PadRight(namePadding)}{YearlySalary.ToString("F2").PadRight(salaryPadding)}{monthlySalary.ToString("F2")}";
        }
    }
}