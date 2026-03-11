using lab4_rpm.Builder;
using lab4_rpm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_rpm.Factory
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 5")
                .WithRAM(16)
                .WithGPU("Integrated")
                .WithComponent("SSD 512GB")
                .WithComponent("Bluetooth")
                .Build();
        }
    }
}
