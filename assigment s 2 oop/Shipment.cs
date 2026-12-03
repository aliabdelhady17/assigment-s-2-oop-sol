using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_2_oop
{
    internal class Shipment
    {
        #region variables
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        #endregion

        #region prop
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrEmpty(value))
                    trackingCode = value;
            }


        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public  virtual decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }
        #endregion

        #region construtors
        public Shipment(string TrackingCode)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
            this.TrackingCode = TrackingCode;

        }
        public Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
        {
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;

        }
        #endregion

        #region methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode : {TrackingCode} , Description : {Description}, Weight : {Weight}, DeliveryFee {DeliveryFee}, Destination : {Destination.GetFullAddress()}, EstimatedCost : {EstimatedCost} ");
        }
        #endregion
    }
}
