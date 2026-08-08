
namespace question3.Models
{
    using System.Collections.Generic;
    public class Vehiclesearch
    {
        public String? city {  get; init; }
        public string? Status { get; init; }
        public bool? LowBattOnly { get; init; }
        public int? MinBatt { get; init; }

        public IEnumerable<smartvehicle> Results { get; init; } = new List<smartvehicle>();
    }
}

