using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string? trackingCode) : base(trackingCode)
        {

        }
        public StandardShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }


        public override void PrintShipment()
        {
            Console.WriteLine("\n StandardShipment \n");
            Console.WriteLine($"---Tracking Code: {TrackingCode} \n Description: {Description} \n Weight: {Weight} \n KG Delivery Fee: {DeliveryFee} \n EGP Destination: {Destination.GetFullAddress()} \n Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("\n-----------------------------------------------\n");
        }
        
        

        public string GetTrackingStatus()
        {
            if (TrackingCode != null)
            {
                return $"Shipment {TrackingCode} is Ready.";
            }
            return "No Shipment";
        }

        public decimal CalculateInsurance()
        {
            if (TrackingCode != null)
            {
                return EstimatedCost * 0.05m;
            }
            return 0m;
        }


    }
}
