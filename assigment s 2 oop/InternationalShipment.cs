using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_2_oop
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        public string DestinationCountry { 
            get { return destinationCountry; }
            set { 
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("DestinationCountry cannot be null, empty, or whitespace.");
                }
                destinationCountry = value;
            }
        }
        private decimal customsFee;
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0) { customsFee = value; }
            }
        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }

        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal customsFee , string destinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
    }
}
