using System.Collections.Generic;

namespace ROC.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<int> VehicleIds { get; set; }

        public Unit()
        {
            VehicleIds = new List<int>();
        }

        public Unit(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
            VehicleIds = new List<int>();
        }
    }
}