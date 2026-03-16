using System;

namespace HCML.Utility
{
    public class ConversionUtility
    {
        public const decimal boe_per_mmscfd = 172.00M;
        public const decimal MT_per_Kips = 0.4536m;

        public static decimal MMSCFD_TO_BOE(decimal mmscfd)
        {
            return mmscfd * boe_per_mmscfd;
        }
        public static decimal Kips_TO_MT(decimal kips)
        {
            return kips * MT_per_Kips;
        }

        public static decimal Fabrication_Loss_MT(decimal totalWeight_MT, decimal fabrication_cost = 15000M)
        {
            return totalWeight_MT * fabrication_cost;
        }

        //private static decimal GetOriginalWeight(Platform platform)
        //{
        //    var OriginalPlatformWeight = platform.TopsideWeight + platform.SubStructreWeight + platform.PileWeight + platform.EquipmentWeight;
        //    return OriginalPlatformWeight;
        //}
        //public static decimal GetOriginalWeightMT(Platform platform)
        //{
        //    var OriginalPlatformWeight = GetOriginalWeight(platform);
        //    var OriginalPlatformWeightMT = Kips_TO_MT(OriginalPlatformWeight);
        //    return OriginalPlatformWeightMT;
        //}
    }
}