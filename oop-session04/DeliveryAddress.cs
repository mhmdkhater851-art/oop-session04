using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    public struct DeliveryAddress
    {
        private string? city;
        private string? street;
        private int buildingnumber;

        public DeliveryAddress(string city, string street, int buildingnumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingnumber;
        }

        public string? City
        {
            get { return city; }
            set { city = value; }
        }

        public string? Street
        {
            get { return street; }
            set { street = value; }
        }

        public int BuildingNumber
        {
            get { return buildingnumber; }
            set { buildingnumber = value; }
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }

    }
}
