using lab4_rpm.Builder;
using lab4_rpm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_rpm.Factory
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel i7")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4080")
                .WithComponent("SSD 1TB")
                .WithComponent("Liquid Cooling")
                .Build();
        }
    }
}
