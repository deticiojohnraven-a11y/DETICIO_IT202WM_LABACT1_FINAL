namespace DETICIO_IT202WM_LABACT1_FINAL
{
    public class ParkingSlot
    {
        public int SlotNumber { get; set; }
        public bool IsOccupied { get; set; }
        public string OccupiedBy { get; set; }

        public ParkingSlot(int number)
        {
            SlotNumber = number;
            IsOccupied = false;
            OccupiedBy = "";
        }

        public void Occupy(string plate)
        {
            IsOccupied = true;
            OccupiedBy = plate;
        }

        public void Vacate()
        {
            IsOccupied = false;
            OccupiedBy = "";
        }
    }
}
