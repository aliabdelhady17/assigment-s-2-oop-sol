using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_2_oop
{
    internal class ExpressShipment : Shipment
    {

        private decimal extraFee;
        public decimal ExtraFee 
        {
            get{
                return extraFee;
            }
            set{
                if (value >= 0) { extraFee = value; }
            } 
        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + ExtraFee; } }

        public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination , decimal ExtraFee) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.ExtraFee = ExtraFee;
            
        }





    }
}
