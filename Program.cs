using lab4_rpm.Builder;
using lab4_rpm.Models;
using lab4_rpm.Singleton;

namespace lab4_rpm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Builder example:");

            Computer customPC = new ComputerBuilder()
                .WithCPU("Intel i5")
                .WithRAM(16)
                .WithGPU("GTX 1660")
                .WithComponent("SSD 512GB")
                .Build();

            customPC.Display();


            Console.WriteLine("Prototype example:");

            var registry = PrototypeRegistry.Instance;

            Computer gaming1 = registry.GetPrototype("gaming");
            gaming1.AdditionalComponents.Add("RGB Lighting");

            Computer gaming2 = registry.GetPrototype("gaming");

            Console.WriteLine("Modified clone:");
            gaming1.Display();

            Console.WriteLine("Original prototype:");
            gaming2.Display();


            Console.WriteLine("Singleton test:");

            var reg1 = PrototypeRegistry.Instance;
            var reg2 = PrototypeRegistry.Instance;

            Console.WriteLine(Object.ReferenceEquals(reg1, reg2));
        }
    }
}
