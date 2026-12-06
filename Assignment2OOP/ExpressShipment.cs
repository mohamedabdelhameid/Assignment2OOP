using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class ExpressShipment : Shipment
    {
        Shipment s;
        private decimal extraFee;

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value > 0)
                {
                    extraFee = value;
                }
                else
                {
                    Console.WriteLine("Fee must be a positive value.");
                }
            }
        }

        public decimal EstimatedCost
        {
            get
            {
                return (s.DeliveryFee + (decimal)(s.Weight * 5) + ExtraFee);
            }
        }

        public ExpressShipment(Shipment s, decimal ExtraFee) : base(s.TrackingCode, s.Description, s.Weight, s.DeliveryFee)
        {
            this.ExtraFee = ExtraFee;
        }
        

    }
}
