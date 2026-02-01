using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.ValueObjects
{
    public class Coordinate : IEquatable<Coordinate>
    {
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }

        public Coordinate(double latitude, double longitude)
        {
            if (latitude < -90 || latitude > 90)
                throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90");

            if (longitude < -180 || longitude > 180)
                throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180");

            Latitude = latitude;
            Longitude = longitude;
        }

        // Для Entity Framework
        private Coordinate() { }

        public override bool Equals(object obj)
        {
            return Equals(obj as Coordinate);
        }

        public bool Equals(Coordinate other)
        {
            return other != null &&
                   Latitude == other.Latitude &&
                   Longitude == other.Longitude;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Latitude, Longitude);
        }

        public override string ToString()
        {
            return $"Lat: {Latitude}, Long: {Longitude}";
        }

        // Метод для расчета расстояния между двумя точками (упрощенный)
        public double CalculateDistance(Coordinate other)
        {
            var dLat = (other.Latitude - Latitude) * (Math.PI / 180.0);
            var dLon = (other.Longitude - Longitude) * (Math.PI / 180.0);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(Latitude * (Math.PI / 180.0)) *
                    Math.Cos(other.Latitude * (Math.PI / 180.0)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            // Радиус Земли в километрах
            const double earthRadius = 6371;

            return earthRadius * c;
        }
    }
}
