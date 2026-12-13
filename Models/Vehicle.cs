using System.Collections.Generic;
using System.IO;

namespace ROC.Models
{
    public enum VehicleType
    {
        Friendly,
        Enemy
    }

    public enum SightType
    {
        Daylight,
        Thermal,
        NightVision
    }

    public class Vehicle
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public VehicleType Type { get; set; }
        public string Description { get; set; }
        public Dictionary<SightType, string> ImagePaths { get; set; }

        public Vehicle()
        {
            ImagePaths = new Dictionary<SightType, string>();
        }

        public Vehicle(int id, string name, VehicleType type, string description)
        {
            Id = id;
            Name = name;
            Type = type;
            Description = description;
            ImagePaths = new Dictionary<SightType, string>();
        }

        public bool HasValidImages()
        {
            foreach (var kvp in ImagePaths)
            {
                if (!string.IsNullOrEmpty(kvp.Value) && File.Exists(kvp.Value))
                {
                    return true;
                }
            }
            return false;
        }

        public List<SightType> GetAvailableSightTypes()
        {
            List<SightType> availableSightTypes = new List<SightType>();
            foreach (var kvp in ImagePaths)
            {
                if (!string.IsNullOrEmpty(kvp.Value) && File.Exists(kvp.Value))
                {
                    availableSightTypes.Add(kvp.Key);
                }
            }
            return availableSightTypes;
        }
    }
}
