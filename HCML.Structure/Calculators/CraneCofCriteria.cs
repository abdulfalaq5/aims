using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Serilog;
using System;
using System.Linq;

namespace HCML.Structure.Calculators
{

    public sealed class CraneCofCriteria : BaseCriteria,ICraneCofCriteria
    {
        private readonly ILogger logger;

        public CraneCofCriteria(CraneViewModel crane, CraneMethodologyViewModel craneMethodology) : base(crane,craneMethodology)
        {
            logger= Log.ForContext<CraneCofCriteria>();
        }
        private string CofScore
        {
            get
            {
                string[] scores = new[] { People.Item2, AssetProduction.Item2, Environment.Item2, Reputation.Item2 };
                return scores.Min();
            }
        }
        public CraneMethodologyScoreViewModel Score
        {
            get
            {


                var res = _methodology.CraneMethodologyScore.FirstOrDefault(
                    d => d.AssesmentType == RBIAssesmentType.COF
                         && d.BinLetter == CofScore);
                if (res != null)
                {
                    logger.Information($"Cof Score:{CofScore}, Cof Description:{ res.Description}");
                    return res;
                }
                logger.Error($" Methodology score not found for Score :{CofScore} and AssesmentType :{RBIAssesmentType.COF}.");
                return CraneMethodologyScoreViewModel.Init().FirstOrDefault(d => d.AssesmentType == RBIAssesmentType.COF);
            }
        }

        public Tuple<string, string> People
        {
            get
            {
                if (Crane.UseAsPersonalTransfer)
                    return Tuple.Create(CraneCofCategory.MassiveEffect, "A");
                else
                    return Tuple.Create(CraneCofCategory.SlightEffect, "E");
            }
        }

        public static Tuple<string, string> GetPeople(bool UseAsPersonalTransfer)
        {
            if (UseAsPersonalTransfer)
                return Tuple.Create(CraneCofCategory.MassiveEffect, "A");
            else
                return Tuple.Create(CraneCofCategory.SlightEffect, "E");

        }

        public static Tuple<string, string> GetAssetProduction(decimal Price)
        {
            Tuple<string, string> res;
            if (Price <= 10000M)
                res = Tuple.Create<string, string>(CraneCofCategory.SlightDamage, "E");
            else if (Price > 10000M && Price <= 100000M)
                res = Tuple.Create(CraneCofCategory.MinorDamage, "D");
            else if (Price > 100000 && Price <= 500000M)
                res = Tuple.Create(CraneCofCategory.LocalDamage, "C");
            else if (Price > 500000 && Price <= 10000000)
                res = Tuple.Create(CraneCofCategory.MajorDamage, "B");
            else if (Price > 10000000)
                res = Tuple.Create(CraneCofCategory.MassiveDamage, "A");
            else
                res = Tuple.Create(string.Empty, string.Empty);
            return res;
        }
        public Tuple<string, string> AssetProduction
        {
            get
            {
                // =IF(C51<10000,"Slight damage",IF(AND(C51>10000,C51<=100000),"Minor Damage",IF(AND(C51>100000,C51<=500000),"Local Damage",IF(AND(C51>500000,C51<=10000000),"MajorDamage",IF(C51>10000000,"Massive Damage")))))
                //=IF(C51<10000,"E",IF(AND(C51>10000,C51<=100000),"D",IF(AND(C51>100000,C51<=500000),"C",IF(AND(C51>500000,C51<=10000000),"B",IF(C51>10000000,"A")))))
                Tuple<string, string> res;
                if (Crane.Price <= 10000M)
                    res = Tuple.Create<string, string>("Slight Damage", "E");
                else if (Crane.Price > 10000M && Crane.Price <= 100000M)
                    res = Tuple.Create("Minor Damage", "D");
                else if (Crane.Price > 100000 && Crane.Price <= 500000M)
                    res = Tuple.Create("Local Damage", "C");
                else if (Crane.Price > 500000 && Crane.Price <= 10000000)
                    res = Tuple.Create("Major Damage", "B");
                else if (Crane.Price > 10000000)
                    res = Tuple.Create("Massive Damage", "A");
                else
                    res = Tuple.Create(string.Empty, string.Empty);
                return res;
            }
        }

        public Tuple<string, string> Environment
        {
            get
            {
                string category;
                var empty = Tuple.Create(string.Empty, string.Empty);
                if (string.IsNullOrEmpty(Crane.EnvironmentDesc))
                    return empty;
                if (CraneCofCategory.Categories.TryGetValue(Crane.EnvironmentDesc, out category))
                    return Tuple.Create(Crane.EnvironmentDesc, category);
                return empty;
            }
        }

        public Tuple<string, string> Reputation
        {
            get
            {
                string category;
                var empty = Tuple.Create(string.Empty, string.Empty);
                if (string.IsNullOrEmpty(Crane.EnvironmentDesc))
                    return empty;
                if (CraneCofCategory.Categories.TryGetValue(Crane.ReputationDesc, out category))
                    return Tuple.Create(Crane.ReputationDesc, category);
                return empty;
            }
        }
    }
}