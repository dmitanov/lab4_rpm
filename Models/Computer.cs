using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_rpm.Models
{
    public class Computer
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string GPU { get; set; }
        public List<string> AdditionalComponents { get; set; } = new List<string>();

        public void Display()
        {
            Console.WriteLine("CPU: " + CPU);
            Console.WriteLine("RAM: " + RAM + " GB");
            Console.WriteLine("GPU: " + GPU);
            Console.WriteLine("Components: " + string.Join(", ", AdditionalComponents));
            Console.WriteLine("-----------------------");
        }

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            Computer copy = (Computer)this.MemberwiseClone();
            copy.AdditionalComponents = new List<string>(AdditionalComponents);
            return copy;
        }
    }
}
