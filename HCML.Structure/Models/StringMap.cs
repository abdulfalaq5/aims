using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class StringMap
    {
        public int ID { get;set;}

        [MaxLength(350)]
        public string ObjectName { get; set; }

        [MaxLength(350)]
        public string AttributeName { get; set; }

        [MaxLength(350)]
        public string AttributeValue { get; set; }

        public int Value { get; set; }


    }
}