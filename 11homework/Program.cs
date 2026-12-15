using System;

namespace Homework13_1
{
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
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        public int BuildingNumber => _buildingNumber;

        public double Height
        {
            get => _height;
            set
            {
                if (value < 0) throw new ArgumentException();
                _height = value;
            }
        }

        public int Floors
        {
            get => _floors;
            set
            {
                if (value < 0) throw new ArgumentException();
                _floors = value;
            }
        }

        public int Apartments
        {
            get => _apartments;
            set
            {
                if (value < 0) throw new ArgumentException();
                _apartments = value;
            }
        }

        public int Entrances
        {
            get => _entrances;
            set
            {
                if (value < 0) throw new ArgumentException();
                _entrances = value;
            }
        }

        public double FloorHeight => Floors > 0 ? Height / Floors : 0;
        public double ApartmentsPerEntrance => Entrances > 0 ? (double)Apartments / Entrances : 0;
        public double ApartmentsPerFloor => Floors > 0 ? (double)Apartments / Floors : 0;

        public override string ToString() =>
            $"Здание №{BuildingNumber}: высота {Height} м, этажей {Floors}, квартир {Apartments}, подъездов {Entrances}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Building b1 = new Building(30.5, 10, 100, 4);
            Building b2 = new Building(45.0, 15, 150, 5);
            Console.WriteLine(b1);
            Console.WriteLine(b2);
            Console.WriteLine($"Высота этажа: {b1.FloorHeight:F2}");
            Console.WriteLine($"Квартир в подъезде: {b1.ApartmentsPerEntrance:F2}");
            Console.WriteLine($"Квартир на этаже: {b1.ApartmentsPerFloor:F2}");
        }
    }
}