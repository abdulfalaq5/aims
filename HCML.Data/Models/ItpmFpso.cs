using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.Models
{
    public class ItpmFpso
    {
        public ItpmFpso()
        {
        }

        public ItpmFpso( string month, int year, int compliance, int allPm)
        {
            Month = month;
            Year = year;
            Compliance = compliance;
            AllPm = allPm;
            DateStamp = DateTime.Parse($"{Year}-{month}-01");
        }

        [Key]
        public int ID { get;set;}

        [MaxLength(150)]
        public string Month { get;set;}

        //[MaxLength(150)]
        public int Year { get; set; }

        //[MaxLength(150)]
        public int Compliance { get; set; }

        public int AllPm { get; set; }

        public DateTime DateStamp { get;set;}
        public void SetDate()
        {
            DateStamp = DateTime.Parse($"{Year}-{Month}-01");
        }
    }

    public sealed class ItpmAllAsset
    {
        public ItpmAllAsset()
        {

        }
        public ItpmAllAsset(string month, int year, int compliance, int allPm)
        {
            Month = month;
            Year = year;
            Compliance = compliance;
            AllPm = allPm;
            DateStamp = DateTime.Parse($"{Year}-{month}-01");
        }

        [Key]
        public int ID { get; set; }

        [MaxLength(150)]
        public string Month { get; set; }

        //[MaxLength(150)]
        public int Year { get; set; }

        //[MaxLength(150)]
        public int Compliance { get; set; }

        public int AllPm { get; set; }

        public DateTime DateStamp { get; set; }

        public void SetDate()
        {
            DateStamp = DateTime.Parse($"{Year}-{Month}-01");
        }
    }
}