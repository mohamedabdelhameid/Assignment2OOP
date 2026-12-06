using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class InternationalShipment : Shipment
    {

        Shipment s;
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry { 
            get
            {
                return destinationCountry;
            }
            set
            {
                if(!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0 )
                {
                    customsFee = value;
                }
            }
        }


        public decimal EstimatedCost
        {
            get
            {
                return (s.DeliveryFee + (decimal)(s.Weight * 5) + CustomsFee);
            }
        }
        public InternationalShipment(Shipment s, string destinationCountry, decimal customsFee) : base(s.TrackingCode, s.Description, s.Weight, s.DeliveryFee)
        {
            this.DestinationCountry = destinationCountry;
            this.CustomsFee = customsFee;
        }


    }
}
