namespace question3.Models
{
    public record smartvehicle
    {
        public int Id { get; init; }
        public string Vin { get; init; } = string.Empty;
        public string Model { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public int Battery { get; init; }
        public double RangeKm { get; init; }
        public bool IsCharging { get; init; }
        public double Odometer { get; init; }
        public string Autonomy { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public double Firmware { get; init; }
        public bool NeedUpgrade { get; init; }
        public string Manager { get; init; } = string.Empty;
        public DateTime ServiceDate { get; init; }
        public decimal Revenue { get; init; }
    }
}
