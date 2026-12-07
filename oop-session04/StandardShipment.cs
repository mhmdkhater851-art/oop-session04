using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string? trackingCode) : base(trackingCode)
        {

        }
        public StandardShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n StandardShipment \n");
            base.PrintShipment();
            Console.WriteLine("\n-----------------------------------------------\n");
        }
    }
}
