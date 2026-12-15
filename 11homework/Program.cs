using System;

namespace Homework14_1
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperOrganizationAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string OrganizationName { get; }

        public DeveloperOrganizationAttribute(string developerName, string organizationName)
        {
            DeveloperName = developerName;
            OrganizationName = organizationName;
        }
    }

    [DeveloperOrganization("Анна Кузнецова", "ООО СтройПроект")]
    [DeveloperOrganization("Дмитрий Волков", "АО Архитектура")]
    public class Building
    {
        private static int _lastBuildingNumber = 0;
        private readonly int _buildingNumber;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public Building(double height, int floors, int apartments, int entrances)
        {
            _lastBuildingNumber++;
            _buildingNumber = _lastBuildingNumber;
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        public int BuildingNumber => _buildingNumber;
        public double Height => _height;
        public int Floors => _floors;
        public int Apartments => _apartments;
        public int Entrances => _entrances;

        public double FloorHeight => _floors > 0 ? _height / _floors : 0;
        public double ApartmentsPerEntrance => _entrances > 0 ? (double)_apartments / _entrances : 0;
        public double ApartmentsPerFloor => _floors > 0 ? (double)_apartments / _floors : 0;

        public override string ToString() =>
            $"Здание №{BuildingNumber}: высота {Height} м, этажей {Floors}, квартир {Apartments}, подъездов {Entrances}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Building b = new Building(25.0, 8, 80, 4);
            Console.WriteLine(b);
            Type type = typeof(Building);
            foreach (DeveloperOrganizationAttribute attr in type.GetCustomAttributes(typeof(DeveloperOrganizationAttribute), false))
                Console.WriteLine($"{attr.DeveloperName} | {attr.OrganizationName}");
        }
    }
}