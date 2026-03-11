using lab4_rpm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_rpm.Factory
{
    public interface IComputerFactory
    {
        Computer Construct();
    }
}
