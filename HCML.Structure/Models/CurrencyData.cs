using HCML.Proto.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class
        CurrencyData : IAudited
    {
        public int ID { get; set; }
        //public decimal USDVal { get; set; }
        //public decimal OilPriceVal { get; set; }
        //public decimal FabricationLossUSDPerMT { get; set; }
        //public DateTime CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }

    }
}