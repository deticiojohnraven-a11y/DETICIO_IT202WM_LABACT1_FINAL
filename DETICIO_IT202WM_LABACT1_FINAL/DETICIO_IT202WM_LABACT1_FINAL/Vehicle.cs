using System;

namespace DETICIO_IT202WM_LABACT1_FINAL
{
    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public double HoursParked { get; set; }
        public int SlotNumber { get; set; }
        public bool IsSeniorOrEmployee { get; set; }
        public DateTime EntryTime { get; set; }

        public Vehicle(string plate, string type, double hours, int slot, bool discount)
        {
            PlateNumber = plate;
            VehicleType = type;
            HoursParked = hours;
            SlotNumber = slot;
            IsSeniorOrEmployee = discount;
            EntryTime = DateTime.Now;
        }

        public double ComputeBaseFee()
        {
            double rate = 0;

            if (VehicleType == "Car")
                rate = 50;
            else if (VehicleType == "Motorcycle")
                rate = 30;
            else if (VehicleType == "Van")
                rate = 70;

            return rate * HoursParked;
        }

        public double ComputeOvertimeFee()
        {
            if (HoursParked <= 8)
                return 0;

            double extraHours = HoursParked - 8;
            double overtimeRate = 0;

            if (VehicleType == "Car")
                overtimeRate = 20;
            else if (VehicleType == "Motorcycle")
                overtimeRate = 15;
            else if (VehicleType == "Van")
                overtimeRate = 30;

            return extraHours * overtimeRate;
        }

        public double ComputeServiceCharge()
        {
            return 20;
        }

        public double ComputeDiscount(double total)
        {
            if (IsSeniorOrEmployee)
                return total * 0.20;
            return 0;
        }

        public double ComputeTotalFee()
        {
            double baseFee = ComputeBaseFee();
            double overtime = ComputeOvertimeFee();
            double service = ComputeServiceCharge();
            double subtotal = baseFee + overtime + service;
            double discount = ComputeDiscount(subtotal);
            return subtotal - discount;
        }
    }
}
