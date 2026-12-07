using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
           if(shipment!=null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
            else
            {
                Console.WriteLine("No Shipment");
            }
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()} EGP");
            }
            else
            {
                Console.WriteLine("No Shipment");
            }
        }

    }
}
