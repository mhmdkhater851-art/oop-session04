using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal abstract class Shipment
    {
        private string? trackingCode;
        private string? description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        #region CTOR
        public Shipment(string? trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = default;
        }
        public Shipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }
        #endregion

        #region Property
        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public string? TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }
        public string? Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }

            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

            }
        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;

            }

        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"---Tracking Code: {TrackingCode} \n Description: {Description} \n Weight: {Weight} \n KG Delivery Fee: {DeliveryFee} \n EGP Destination: {Destination.GetFullAddress()} \n Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
            return weight;
        }
        public decimal UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
            return weight;
        }
        #endregion
    }
}
