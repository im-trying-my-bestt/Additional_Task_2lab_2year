using System;

namespace _1block_2lab_1sem_2year
{
    public class City
    {
        // Властивості мають такі ж назви, як ключі в cities.json (регістр не важливий)
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}