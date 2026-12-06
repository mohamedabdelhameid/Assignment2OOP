using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Assignment1OOP
{
    internal class DeliveryCenter
    {
        
        private Shipment[] shipments;
        private string centerName;


        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public string CenterName
        {
            get
            {
                return centerName;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    centerName = value;
                }
            }
        }


        public Shipment this[int index]
        {
            
            get
            {
                if (index >= 0 && index < 10)
                    return shipments[index];
                else
                    return default;
            }
            set
            {
                if (index >= 0 && index < 10)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    Console.WriteLine("Shipment added successfully.");
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(Shipment shipment , string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    Console.WriteLine("Shipment removed successfully.");

                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine(shipments[i].ToString());
                }
            }
        }
    }
}
