using lab4_rpm.Builder;
using lab4_rpm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_rpm.Factory
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel i3")
                .WithRAM(8)
                .WithGPU("Integrated")
                .WithComponent("SSD 256GB")
                .WithComponent("WiFi Adapter")
                .Build();
        }
    }
}
