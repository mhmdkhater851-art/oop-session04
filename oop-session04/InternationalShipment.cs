using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string? destinationcountry;
        private decimal customsfee;

        public InternationalShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry, decimal customsfee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationcountry;
            CustomsFee = customsfee;
        }

        public string? DestinationCountry
        {
            get { return destinationcountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationcountry = value;
                }
                else
                {
                    throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.", nameof(value));
                }
            }
        }

        public decimal CustomsFee
        {
            get { return customsfee; }
            set
            {
                if (value >= 0)
                {
                    customsfee = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "CustomsFee must be greater than or equal to 0.");
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n InternationalShipment \n");
            Console.WriteLine($"---Tracking Code: {TrackingCode} \n Description: {Description} \n Weight: {Weight} \n KG Delivery Fee: {DeliveryFee} \n EGP Destination: {Destination.GetFullAddress()} \n Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($" DestinationCountry: {DestinationCountry} \n CustomsFee: {CustomsFee} EGP");
            Console.WriteLine("\n-----------------------------------------------\n");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {DestinationCountry}: Fee = {CustomsFee} EGP");
        }
        public string GetTrackingStatus()
        {
            if (TrackingCode != null)
            {
                return $"Shipment {TrackingCode}has been Delivered.";
            }
            return "No Shipment";
        }

        public decimal CalculateInsurance()
        {
            if (TrackingCode != null)
            {
                return EstimatedCost * 0.12m;
            }
            return 0m;
        }

    }
}
