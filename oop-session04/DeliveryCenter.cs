using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] shipments;
        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }


        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                else
                    return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }


        public bool AddShipment(Shipment newShipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = newShipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string searchCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == searchCode)
                {
                    shipments[i] = null;
                    return true;
                }

            }
            return false;
        }
        public void PrintAllShipments()
        {
            bool isEmpty = true;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    isEmpty = false;
                }
            }

            if (isEmpty)
            {
                Console.WriteLine("No Shipments in stock");
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        public void PrintInsuranceCosts()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is IInsurable insurable)
                {
                    Console.WriteLine($"Shipment {shipments[i].TrackingCode} Insurance Cost: {insurable.CalculateInsurance()} EGP");
                }
            }
        }

    }
}
