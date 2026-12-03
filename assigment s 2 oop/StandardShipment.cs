using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_2_oop
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination):base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            
        }

    }
}
