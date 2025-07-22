using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Proto
{
    public abstract  class InspectionActivities
    {
        [Display(Name = "Level")]
        public string Key { get; private set;}
        public string[] Activities { get; private set; }

        public InspectionActivities(string key, string[] activities)
        {
            Key = key;
            Activities = activities;
        }
         public abstract InspectionActivities GetActivities(string level);

         public InspectionActivities()
         {
             
         }
    }

    public  static class   InspectionActivitiesExtension
    {
        public static T ToBase<T>(this InspectionActivities activities) where T: InspectionActivities
        {
            return (T)activities;
        }
    }
    public interface IMatrix
    {
        Matrix GetMatrix(int pof, string cof);

        Matrix GetInterval(int pof, string cof);


    }

    public class MatrixComparer : IComparer<Matrix>
    {
        public int Compare(Matrix x, Matrix y)
        {
            if (x is null)
                return -1;
            if (y is null)
                return 1;
            if (x.Value == y.Value)
                return 0;
            else if (x.IntValue > y.IntValue)
                return 1;
            else if (x.IntValue < y.IntValue)
                return -1;

            return 0;
        }
    }
    public class Matrix : IComparable<Matrix>
    {
        public string COF { get; set; }
        public int POF { get; set; }

        public RiskRanking Ranking { get; set; }
        private int _intVal;
        public int IntValue
        {
            get => _intVal;
            set => _intVal=value;
        }
        private string _val;
        public string Value
        {
            get
            {
                if (Ranking is null)

                    return _val;
                return Ranking.Code;

            }
            set
            {
                SetRanking(value);
            }
        }

        public Matrix(string cof, int lof, RiskRanking value)
        {
            COF = cof;
            POF = lof;
            //Value = value.Code;
            Ranking = value;
            SetRanking(value.Code);
        }
        private void SetRanking(string categoryValue)
        {
            switch (categoryValue)
            {
                case "L":
                    Ranking = RiskRanking.Low;
                    _intVal = 1;
                    break;
                case "M":
                    Ranking = RiskRanking.Medium;
                    _intVal = 2;
                    break;
                case "H":
                    Ranking = RiskRanking.High;
                    _intVal = 3;
                    break;
                case "I":
                    Ranking = RiskRanking.Intolerable;
                    _intVal = 4;
                    break;
                default:
                    break;
                  //  throw new System.Exception("Category not found for Matrix Ranking.");
            }
            _val = categoryValue;

        }
        public Matrix(string cof, int lof, string value)
        {
            COF = cof;
            POF = lof;
            Value = value;
        }


        public static Matrix Default = new Matrix("E",1,RiskRanking.High);

        public int CompareTo(Matrix obj)
        {

            if (obj is null)
                return 1;
            if (IntValue == obj.IntValue)
                return 0;
            else if (IntValue > obj.IntValue)
                return 1;
            else if (IntValue < obj.IntValue)
                return -1;

            return 0;
        }
    }

    public class RiskRanking
    {
        private RiskRanking(string code, string rank, string color)
        {
            Code = code;
            Rank = rank;
            Color = color;
        }
        /// <summary>
        /// New Risk Ranking by Rank initial.
        /// </summary>
        /// <param name="rank">Rank initial  ( L,M,H,I).</param>
        /// <exception cref="Exception"></exception>
        public RiskRanking(string rank)
        {
            switch (rank.ToLower())
            {
                case "l":
                case "low":
                    SetProperty(Low);
                    break;
                case "m":
                case "medium":
                    SetProperty(Medium);
                    break;
                case "h" :
                case "high" :
                    SetProperty(High);
                    break;
                case "i":
                case "intolerable": 
                    SetProperty(Intolerable);
                    break;
                default:
                    throw new Exception($"Rank {rank} not match, has to be one of : L, M, H, I.");
                    
            }
        }

        private void SetProperty(RiskRanking r)
        {
            Code = r.Code;
            Rank = r.Rank;
            Color = r.Color;
        }
        public static readonly RiskRanking Low = new RiskRanking("L", "Low", "low_green");
        public static readonly RiskRanking Medium = new RiskRanking("M", "Medium", "high_yellow");
        public static readonly RiskRanking High = new RiskRanking("H", "High", "extreme_red");
        public static readonly RiskRanking Intolerable = new RiskRanking("I", "Intolerable", "extreme_red");

        /// <summary>
        /// Ranking Codes : L, M, H, I
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Ranking Category : Low, Medium, High ang Intolerable
        /// </summary>
        public string Rank { get; set; }
        public string Color { get; set; }

    }

    public sealed class TimeUnit { 
        public static readonly string Year = "Years";
        public static readonly string Monthly = "Monthly";
        public static readonly string Annualy = "Annualy";
        public static readonly string SemiAnnual= "Semi Annual";
        public static readonly string Quarterly = "Quarterly";
        public static readonly string Weekly = "Weekly";

        public static readonly ICollection<string> Items = new[]
        {
            Year, Monthly, Annualy, SemiAnnual, Quarterly, Weekly
        };

    }

}
