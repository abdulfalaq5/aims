using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HCML.Structure.ViewModels
{

    public class AnomalyPriority
    {
        public string Color { get; set; }
        public string Value { get; set; }

        public static AnomalyPriority Red = new AnomalyPriority { Value = "Critical", Color = "Red" };
        public static AnomalyPriority Orange = new AnomalyPriority { Value = "High", Color = "Orange" };
        public static AnomalyPriority Yellow = new AnomalyPriority { Value = "Medium", Color = "Yellow" };
        public static AnomalyPriority Green = new AnomalyPriority { Value = "Low", Color = "Green" };

        public static AnomalyPriority[] items = new[] { Red, Orange, Yellow, Green };

        public static string GetColor(string value)
        {
            var result = items.FirstOrDefault(d => d.Value == value);
            if (result == null)
                return string.Empty;
            return result.Color;
        }
    }
}
