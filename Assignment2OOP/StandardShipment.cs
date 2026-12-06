using Assignment1OOP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2OOP
{
    internal class StandardShipment : Shipment
    {
        /// Creates a constructor that initializes all inherited members using constructor chaining.
        public StandardShipment(Shipment s) : base(s.TrackingCode, s.Description, s.Weight, s.DeliveryFee)
        {

        }
    }
}
