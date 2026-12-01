namespace Завдання_1
{
    class Building
    {
        public string Address;
        public int Floors;

        public Building(string address, int floors)
        {
            Address = address;
            Floors = floors;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("Building");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Floors: {Floors}");
        }
    }

    class EducationalBuilding : Building
    {
        public int Classrooms;

        public EducationalBuilding(string address, int floors, int classrooms) : base(address, floors)
        {
            Classrooms = classrooms;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("Educational building");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Floors: {Floors}");
            Console.WriteLine($"Classrooms: {Classrooms}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Building[] buildings =
        {
            new Building("Central Street 10", 5),
            new EducationalBuilding("School Street 15", 4, 30),
            new EducationalBuilding("University Street 7", 6, 45)
        };

            foreach (Building building in buildings)
            {
                building.ShowInfo();
                Console.WriteLine("--------------------");
            }
        }
    }
}
