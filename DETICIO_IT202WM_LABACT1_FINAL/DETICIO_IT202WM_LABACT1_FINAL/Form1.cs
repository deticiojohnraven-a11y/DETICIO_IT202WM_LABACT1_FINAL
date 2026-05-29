using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DETICIO_IT202WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        List<ParkingSlot> slots = new List<ParkingSlot>();
        List<Vehicle> parkedVehicles = new List<Vehicle>();

        public Form1()
        {
            InitializeComponent();
            InitializeSlots();
            RefreshSlotList();
        }

        void InitializeSlots()
        {
            for (int i = 1; i <= 10; i++)
                slots.Add(new ParkingSlot(i));
        }

        void RefreshSlotList()
        {
            lstSlots.Items.Clear();
            foreach (ParkingSlot s in slots)
            {
                string status = s.IsOccupied ? "OCCUPIED - " + s.OccupiedBy : "AVAILABLE";
                lstSlots.Items.Add("Slot " + s.SlotNumber + " : " + status);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPlate.Text.Trim() == "" || txtHours.Text.Trim() == "" || cmbType.SelectedIndex == -1 || cmbSlot.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double hours;
            if (!double.TryParse(txtHours.Text, out hours) || hours <= 0)
            {
                MessageBox.Show("Please enter a valid number of hours.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int slotNum = int.Parse(cmbSlot.SelectedItem.ToString().Replace("Slot ", ""));
            ParkingSlot chosen = null;

            foreach (ParkingSlot s in slots)
            {
                if (s.SlotNumber == slotNum)
                {
                    chosen = s;
                    break;
                }
            }

            if (chosen.IsOccupied)
            {
                MessageBox.Show("That slot is already occupied. Please choose another.", "Slot Taken", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Vehicle v = new Vehicle(
                txtPlate.Text.Trim().ToUpper(),
                cmbType.SelectedItem.ToString(),
                hours,
                slotNum,
                chkDiscount.Checked
            );

            chosen.Occupy(v.PlateNumber);
            parkedVehicles.Add(v);
            RefreshSlotList();
            ShowReceipt(v);
            ClearFields();
        }

        void ShowReceipt(Vehicle v)
        {
            double baseFee = v.ComputeBaseFee();
            double overtime = v.ComputeOvertimeFee();
            double service = v.ComputeServiceCharge();
            double subtotal = baseFee + overtime + service;
            double discount = v.ComputeDiscount(subtotal);
            double total = v.ComputeTotalFee();

            string receipt = "";
            receipt += "==============================\n";
            receipt += "   SMART PARKING RECEIPT\n";
            receipt += "==============================\n";
            receipt += "Date/Time : " + v.EntryTime.ToString("MM/dd/yyyy hh:mm tt") + "\n";
            receipt += "------------------------------\n";
            receipt += "Plate No. : " + v.PlateNumber + "\n";
            receipt += "Vehicle   : " + v.VehicleType + "\n";
            receipt += "Slot No.  : " + v.SlotNumber + "\n";
            receipt += "Hours     : " + v.HoursParked + " hr(s)\n";
            receipt += "------------------------------\n";
            receipt += "Base Fee  : PHP " + baseFee.ToString("F2") + "\n";
            receipt += "Overtime  : PHP " + overtime.ToString("F2") + "\n";
            receipt += "Service   : PHP " + service.ToString("F2") + "\n";
            receipt += "Subtotal  : PHP " + subtotal.ToString("F2") + "\n";
            if (v.IsSeniorOrEmployee)
                receipt += "Discount  : PHP -" + discount.ToString("F2") + " (20%)\n";
            receipt += "------------------------------\n";
            receipt += "TOTAL DUE : PHP " + total.ToString("F2") + "\n";
            receipt += "==============================\n";
            receipt += "  Thank you for parking!\n";
            receipt += "==============================\n";

            txtReceipt.Text = receipt;
        }

        void ClearFields()
        {
            txtPlate.Text = "";
            txtHours.Text = "";
            cmbType.SelectedIndex = -1;
            chkDiscount.Checked = false;
            RefreshAvailableSlots();
        }

        void RefreshAvailableSlots()
        {
            cmbSlot.Items.Clear();
            foreach (ParkingSlot s in slots)
            {
                if (!s.IsOccupied)
                    cmbSlot.Items.Add("Slot " + s.SlotNumber);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Text = "";
            txtHours.Text = "";
            cmbType.SelectedIndex = -1;
            chkDiscount.Checked = false;
            txtReceipt.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshAvailableSlots();
        }

        private void btnVacate_Click(object sender, EventArgs e)
        {
            if (lstSlots.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a slot to vacate.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = lstSlots.SelectedItem.ToString();
            int slotNum = int.Parse(selected.Split(' ')[1]);

            foreach (ParkingSlot s in slots)
            {
                if (s.SlotNumber == slotNum && s.IsOccupied)
                {
                    s.Vacate();
                    MessageBox.Show("Slot " + slotNum + " is now available.", "Slot Vacated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshSlotList();
                    RefreshAvailableSlots();
                    return;
                }
            }

            MessageBox.Show("That slot is already empty.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
