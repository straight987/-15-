namespace Завдання_2
{
    class DigitalDevice
    {
        public string Brand;
        public string Model;

        public DigitalDevice(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("Digital device");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
        }
    }

    class MobilePhone : DigitalDevice
    {
        public int Storage;

        public MobilePhone(string brand, string model, int storage) : base(brand, model)
        {
            Storage = storage;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Mobile phone");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Storage: {Storage} GB");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            DigitalDevice[] devices =
        {
            new DigitalDevice("Samsung", "Smart TV"),
            new MobilePhone("Apple", "iPhone 15", 128),
            new MobilePhone("Samsung", "Galaxy S24", 256)
        };

            foreach (DigitalDevice device in devices)
            {
                device.ShowInfo();
                Console.WriteLine("--------------------");
            }
        }
    }
}
