using System;

namespace Homework13_2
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

        public override string ToString() =>
            $"Здание №{BuildingNumber}: высота {Height} м, этажей {Floors}, квартир {Apartments}, подъездов {Entrances}";
    }

    public class BuildingCollection
    {
        private readonly Building[] _buildings = new Building[10];

        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= _buildings.Length)
                    throw new IndexOutOfRangeException();
                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= _buildings.Length)
                    throw new IndexOutOfRangeException();
                _buildings[index] = value;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BuildingCollection collection = new BuildingCollection();
            collection[0] = new Building(15.0, 5, 50, 2);
            collection[1] = new Building(45.0, 15, 150, 5);
            Console.WriteLine(collection[0]);
            Console.WriteLine(collection[1]);
            Console.WriteLine(collection[2] != null ? collection[2].ToString() : "не задано");
        }
    }
}