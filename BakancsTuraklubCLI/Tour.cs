using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

    internal class Tour
    {
        public string Name { get; set; }
        public string Mountain { get; set; }
        public DateTime Date { get; set; }
        public double Length_km { get; set; }
        public int Height_m { get; set; }
        public int HeadCount { get; set; }
        public string Leader { get; set; }

        public Tour(string line)
        {
            string[] parts = line.Split(',');
            Name = parts[0];
            Mountain = parts[1];
            Date = DateTime.Parse(parts[2]);
            Length_km = double.Parse(parts[3], CultureInfo.InvariantCulture);
            Height_m = int.Parse(parts[4]);
            HeadCount = int.Parse(parts[5]);
            Leader = parts[6];
        }

        public override string ToString()
        {
            return $"\nTúra neve: {Name}, \n\tHegy neve: {Mountain}, \n\tTúra napja: {Date}, \n\t Táv: {Length_km}, \n\t Magasság: {Height_m}, \n\t Létszám: {HeadCount}, \n\t Túra vezető: {Leader}";
        }

    }
