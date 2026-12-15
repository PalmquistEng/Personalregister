using System;
using System.Collections.Generic;
using System.Text;

namespace Personalregister
{
    public class Employee
    {
        public string Name { get; set; }
        public double YearlySalary { get; set; }

        public override string ToString()
        {
            double monthlySalary = YearlySalary / 12;
            return $"{Name.PadRight(25)}{YearlySalary.ToString("F2").PadRight(15)}{monthlySalary.ToString("F2")}";
        }
        public string ToTableRecord(int namePadding, int salaryPadding)
        {
            double monthlySalary = YearlySalary / 12;
            return $"{Name.PadRight(namePadding)}{YearlySalary.ToString("F2").PadRight(salaryPadding)}{monthlySalary.ToString("F2")}";
        }
    }
}