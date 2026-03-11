using lab4_rpm.Factory;
using lab4_rpm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_rpm.Singleton
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        private Dictionary<string, Computer> prototypes;

        private PrototypeRegistry()
        {
            prototypes = new Dictionary<string, Computer>();

            prototypes["office"] = new OfficeComputerFactory().Construct();
            prototypes["gaming"] = new GamingComputerFactory().Construct();
            prototypes["home"] = new HomeComputerFactory().Construct();
        }

        public static PrototypeRegistry Instance => instance.Value;

        public Computer GetPrototype(string key)
        {
            if (prototypes.ContainsKey(key))
            {
                return prototypes[key].DeepCopy();
            }
            return null;
        }
    }
}
