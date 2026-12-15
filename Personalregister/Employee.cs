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
            return $"Namn: {Name}, Årslön: {YearlySalary}, Månadslön: {monthlySalary}";
        }
    }
}