using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.ValueObjects
{
    public class Address : IEquatable<Address>
    {
        public string Street { get; private set; }
        public string City { get; private set; }
        public string Region { get; private set; }
        public string PostalCode { get; private set; }
        public string Country { get; private set; }

        public Address(string street, string city, string region, string postalCode, string country)
        {
            Street = street ?? throw new ArgumentNullException(nameof(street));
            City = city ?? throw new ArgumentNullException(nameof(city));
            Region = region ?? throw new ArgumentNullException(nameof(region));
            PostalCode = postalCode ?? throw new ArgumentNullException(nameof(postalCode));
            Country = country ?? throw new ArgumentNullException(nameof(country));
        }

        // Для Entity Framework
        private Address() { }

        public override bool Equals(object obj)
        {
            return Equals(obj as Address);
        }

        public bool Equals(Address other)
        {
            return other != null &&
                   Street == other.Street &&
                   City == other.City &&
                   Region == other.Region &&
                   PostalCode == other.PostalCode &&
                   Country == other.Country;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Street, City, Region, PostalCode, Country);
        }

        public override string ToString()
        {
            return $"{Street}, {City}, {Region}, {PostalCode}, {Country}";
        }
    }
}
