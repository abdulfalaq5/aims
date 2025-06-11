using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using HCML.Mechanical.Constant;

namespace HCML.Mechanical.Calculator
{

    public class CrackingPofCalculation : IPofCalculation
    {
        public CrackingPofCalculation(MechanicalComponentViewModel componentViewModel, string crackingEffect=null)
        {
            _componentViewModel = componentViewModel;
            _crackingEffect=crackingEffect;
        }

        private MechanicalComponentViewModel _componentViewModel;//{  set;  get; }
        public void SetComponentViewModel(MechanicalComponentViewModel model)
        {
            _componentViewModel = model;
        }

        public decimal ArtRbiDateVal => ArtRbiDate();

        public decimal ArtPlanDateVal => ArtPlanDate();

        [Display(Name = "Total DF Cracking (RBI Date)")]
        public decimal TotalDfRbiDateVal => TotalDfRbiDate();

        [Display(Name = "Total DF Cracking (Plan Date)")]
        public decimal TotalDfPlanDateVal => TotalDfPlanDate();
        
        [Display(Name = "Total DF Cracking (Plan Date with Inspection)")]
        public decimal TotalDfPlanDateWithInspectionVal => TotalDfPlanDateWithInspection();
        private string _crackingEffect;
        public string CrackingEffect
        {
            get
            {
                if(_crackingEffect is null)
                    return _componentViewModel.Cracking_InspectionEffectiveness + _componentViewModel.Cracking_NoofInspection;
                return _crackingEffect;
            }
            private set { _crackingEffect = value; }
        }
        public decimal AgeSinceLastInspection
        {
            get
            {
                if (_componentViewModel.Cracking_LastInspectionDate.HasValue)
                {
                    decimal res = decimal.Parse((_componentViewModel.RBIDate.Value - _componentViewModel.Cracking_LastInspectionDate.Value).TotalDays.ToString(CultureInfo.CurrentCulture),
                        NumberStyles.Float, CultureInfo.CurrentCulture) / 365M;
                    return res;
                }
                return 0M;
            }
        }
        #region HIC_SOHIC
        public decimal DfHicSohic
        {
            get
            {
                CrackingDf df1 = CrackingArtDf.CrackingDfs.FirstOrDefault(d => d.SVI.Equals(SviHicSohic));
                if (df1 != null)
                    return df1.GetValue(df1, CrackingEffect);

                return 0;
            }
        }
        public int SviHicSohic
        {
            get
            {
                if (HicSusceptibility == "HIGH")
                    return 100;
                else if (HicSusceptibility == "MEDIUM")
                    return 10;
                else if (HicSusceptibility == "LOW")
                    return 1;
                else
                    return 0;
            }
        }
        public string HicSusceptibility
        {
            get
            {
                string res = "NONE";
                //=IF(I6="CS",IF(L6="NO",VLOOKUP(BU6,'Dropdown List'!$AZ$23:$BB$26,MATCH(R6,'Dropdown List'!$AZ$23:$BB$23,0),FALSE),VLOOKUP(BU6,'Dropdown List'!$AZ$29:$BB$32,MATCH(R6,'Dropdown List'!$AZ$29:$BB$29,0),FALSE)),"NONE")
                if (_componentViewModel.MaterialSpec == MaterialSpec.CS)
                {
                    HicSohicSusceptibility susceptibility;
                    if (_componentViewModel.PWHT == false)
                    {
                        susceptibility = MEDropdownlist.HicSohicSusceptibilitiesNonPwht.FirstOrDefault(d => d.EnvironmentSeverity == EnvironmentalSeverity);
                    }
                    else
                        susceptibility = MEDropdownlist.HicSohicSusceptibilitiesPwht.FirstOrDefault(d => d.EnvironmentSeverity == EnvironmentalSeverity);

                    if (susceptibility != null)
                    {
                        if (_componentViewModel.Weld == "Seamless")
                            res = susceptibility.Seamless;
                        else if (_componentViewModel.Weld == "ERW")
                            res = susceptibility.Erw;
                        else
                            res = "";
                    }
                }
                else
                    res = "NONE";
                return res;
            }
        }
        #endregion

        #region SSC
        public decimal DfSsc
        {
            get
            {
                //=VLOOKUP(BW6,'Inspection ART-DF Table'!$A$21:$Z$29,MATCH($BL6,'Inspection ART-DF Table'!$A$21:$Z$21,0),FALSE)
                CrackingDf df1 = CrackingArtDf.CrackingDfs.FirstOrDefault(d => d.SVI.Equals(SviSsc));
                if (df1 != null)
                    return df1.GetValue(df1, CrackingEffect);

                return 0;
            }
        }
        public int SviSsc
        {
            get
            {
                if (SscSusceptibility == "HIGH")
                    return 100;
                else if (SscSusceptibility == "MEDIUM")
                    return 10;
                else if (SscSusceptibility == "LOW")
                    return 1;
                else return 0;
            }
        }
        public string SscSusceptibility
        {
            get
            {
                string res = "NONE";
                //=IF(I6="CS",IF(L6="NO",VLOOKUP(BU6,'Dropdown List'!$AZ$9:$BC$12,MATCH(Q6,'Dropdown List'!$AZ$9:$BC$9,-1),FALSE),
                //    VLOOKUP(BU6,'Dropdown List'!$AZ$16:$BC$19,MATCH(Q6,'Dropdown List'!$AZ$9:$BC$9,-1),FALSE)),"NONE")
                if (_componentViewModel.MaterialSpec == MaterialSpec.CS)
                {
                    SSCSusceptibility envSeverity;
                    if (_componentViewModel.PWHT == false)
                    {
                        envSeverity = MEDropdownlist.SSCSusceptibilitiesNonPwht.FirstOrDefault(d => d.EnvironmentSeverity == EnvironmentalSeverity);
                        // VLOOKUP(BU6, 'Dropdown List'!$AZ$9:$BC$12, MATCH(Q6, 'Dropdown List'!$AZ$9:$BC$9, -1), FALSE)
                    }
                    else
                    {
                        envSeverity = MEDropdownlist.SSCSusceptibilitiesPwht.FirstOrDefault(d => d.EnvironmentSeverity == EnvironmentalSeverity);
                        // VLOOKUP(BU6,'Dropdown List'!$AZ$16:$BC$19,MATCH(Q6,'Dropdown List'!$AZ$9:$BC$9,-1),FALSE))
                    }
                    if (envSeverity != null)
                    {
                        if (_componentViewModel.Hardness <= 199M)
                            res = envSeverity.BrinnelHardness199;
                        else if (_componentViewModel.Hardness <= 237M)
                            res = envSeverity.BrinnelHardness237;
                        else
                            res = envSeverity.BrinnelHardnessMax;
                    }
                }
                else
                    res = "NONE";
                return res;
            }
        }

        public string EnvironmentalSeverity
        {
            get
            {
                //=VLOOKUP(P6,'Dropdown List'!$AZ$3:$BE$5,MATCH(N6,'Dropdown List'!$AZ$3:$BE$3,-1),TRUE)
                var envSeverity = MEDropdownlist.EnvironmentalSeverities.FirstOrDefault(d =>
                    d.PhMin < _componentViewModel.pH && d.PhMax > _componentViewModel.pH);
                var h2S = _componentViewModel.FluidHmbData.H2S;
                if (envSeverity != null)
                {
                    string res = string.Empty;
                    
                    if (h2S <= 100M)
                        res= envSeverity.H100;
                     if (h2S <= 1M)
                        res= envSeverity.H1;
                    if (h2S <= 0.1M)
                        res= envSeverity.H01;
                     if (h2S <= 0.005M)
                        res= envSeverity.H0005;

                     return res;
                }

                return "";
            }
        }
        #endregion

        #region ExternalClscc


        public decimal DfExternalClscc
        {
            get
            {
                //=VLOOKUP(BS6,'Inspection ART-DF Table'!$A$21:$Z$29,MATCH($BL6,'Inspection ART-DF Table'!$A$21:$Z$21,0),FALSE)
                decimal res = 0;
                CrackingDf crackings = CrackingArtDf.CrackingDfs.FirstOrDefault(d => d.SVI.Equals(SviExternalClscc));
                if (crackings != null)
                    res = crackings.GetValue(crackings, CrackingEffect);
                return res;
            }
        }

        public int SviExternalClscc
        {
            get
            {
                int res = 0;
                if (ExternalClsccSusceptibility == "HIGH")
                    res = 5000;
                else if (ExternalClsccSusceptibility == "MEDIUM")
                    res = 500;
                else if (ExternalClsccSusceptibility == "LOW")
                    res = 50;
                return res;
            }
        }
        public string ExternalClsccSusceptibility
        {
            get
            {
                //=IF(I6="SS",VLOOKUP(M6,'Dropdown List'!$AS$12:$AV$16,MATCH(J6,'Dropdown List'!AS12:AV12,0),TRUE),"NONE")
                if (_componentViewModel.MaterialSpec == MaterialSpec.SS)
                {
                    var clstatus = MEDropdownlist.ExternalCLSCCSusceptibilities.FirstOrDefault(d => d.TOpMin < _componentViewModel.OperatingTemperature
                    && d.TOpMax > _componentViewModel.OperatingTemperature);
                    if (clstatus != null)
                    {
                        if (_componentViewModel.Insulation)
                            return clstatus.YES;

                        return clstatus.NO;
                    }

                    return "NONE";
                }
                else
                    return "NONE";
            }
        }
        #endregion

        #region InternalClscc
        public string InternalClsccSusceptibility

        {
            get
            {
                //=IF(V6="NO","NONE",IF(I6="SS",VLOOKUP(M6,'Dropdown List'!$AS$3:$AX$8,MATCH(O6,'Dropdown List'!AS3:AX3,-1),TRUE),"NONE"))
                if (_componentViewModel.Cracking == false)
                {
                    return "NONE";
                }
                else if (_componentViewModel.MaterialSpec == MaterialSpec.SS)
                {
                    var clstatus = MEDropdownlist.InternalCLSCCSusceptibilities.FirstOrDefault(d => d.TOpMin < _componentViewModel.OperatingTemperature
                    && d.TOpMax > _componentViewModel.OperatingTemperature);
                    if (clstatus != null)
                    {
                        if (_componentViewModel.ClContent < 10)
                            return clstatus.Chloride10;
                        else if (_componentViewModel.ClContent > 10 && _componentViewModel.ClContent < 100)
                            return clstatus.Chloride100;
                        else if (_componentViewModel.ClContent > 100 && _componentViewModel.ClContent < 1000)
                            return clstatus.Chloride1000;
                        else if (_componentViewModel.ClContent > 1000)
                            return clstatus.ChlorideMax;

                        return clstatus.ChlorideMax;
                    }

                    return "NONE";
                }
                else
                    return "NONE";
            }
        }
        public int SviInternalClscc
        {
            //=IF(BO6="HIGH",5000,IF(BO6="MEDIUM",500,IF(BO6="LOW",50,0)))
            get
            {
                int res = 0;
                if (InternalClsccSusceptibility == "HIGH")
                    res = 5000;
                else if (InternalClsccSusceptibility == "MEDIUM")
                    res = 500;
                else if (InternalClsccSusceptibility == "LOW")
                    res = 50;
                return res;
            }
        }
        [Display(Name = "DF Internal CLSCC")]
        public decimal DfInternalClscc
        {
            //=VLOOKUP(BP6,'Inspection ART-DF Table'!$A$21:$Z$29,MATCH($BL6,'Inspection ART-DF Table'!$A$21:$Z$21,0),FALSE)
            get
            {
                decimal res = 0;
                //string ef
                CrackingDf crackings = CrackingArtDf.CrackingDfs.FirstOrDefault(d => d.SVI.Equals(SviInternalClscc));
                if (crackings != null)
                    res = crackings.GetValue(crackings, CrackingEffect);
                return res;
            }
        }
        #endregion

        public decimal ArtPlanDate()
        {
            return 0;
            //throw new NotImplementedException();
        }

        public decimal ArtRbiDate()
        {
            return 0;
            //throw new NotImplementedException();
        }

        private decimal TotalDfPlanDateWithInspection()
        {

            //=MIN(CC158,VLOOKUP(MAX(BP158,BS158,BW158,BZ158),'Inspection ART-DF Table'!$A$21:$Z$29,MATCH($CO158,'Inspection ART-DF Table'!$A$21:$Z$21,0),FALSE)*(MAX(IF(CO158="E0",20,20-'5. Inspection Assessment'!AH158),1)^1.1))
            decimal output = 0;
            var lookup =  new[] { SviInternalClscc,SviExternalClscc,SviSsc,SviHicSohic };
            
            var inspectionEff = $"{_componentViewModel.Cracking_Min_InspectionEffectiveness}{_componentViewModel.Cracking_Min_NoOfInspection}";
            var artPlanDate = lookup.Max();
            decimal dfVal = 0;
            CrackingDf crackings = CrackingArtDf.CrackingDfs.FirstOrDefault(d => d.SVI.Equals(artPlanDate));
            if (crackings != null)
                dfVal = crackings.GetValue(crackings, inspectionEff);
            
            // var inspectionDfs= InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artPlanDate < d.ArtMax && artPlanDate >= d.ArtMin);
            // var dfVal = inspectionDfs.GetValue(inspectionDfs, inspectionEff );
            //
            List<decimal> pengalih = new List<decimal>();
            if (inspectionEff == "E0")
            {
                pengalih.Add(20M);
            }
            else
            {
                pengalih.Add(20- (_componentViewModel.InspectionAssessment!=null ? _componentViewModel.InspectionAssessment.TargetDate.Year:2019));
            }
            pengalih.Add(1M);
            var art =decimal.ToDouble(dfVal)  * Math.Pow( decimal.ToDouble( pengalih.Max()),1.1);
            
            
            var df = new[] { decimal.Parse(art.ToString()), TotalDfPlanDateVal };
            output = df.Min();
            return output;
        }
        private decimal TotalDfPlanDate()
        {
            decimal setage = 0;
            if (CrackingEffect == "E0")
                setage = 20M;
            else
                setage = AgeSinceLastInspection;
            decimal[] ages = new[] { setage, 1 };
            decimal[] dfs = new[] { DfInternalClscc, DfExternalClscc, DfSsc, DfHicSohic };
            decimal dmx = dfs.Max();
            double res = decimal.ToDouble(dmx) * (Math.Pow(decimal.ToDouble(ages.Max()), 1.1));
            decimal output = decimal.Parse(res.ToString(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture);

            return output;

        }

        private decimal TotalDfRbiDate()
        {
            decimal setage = 0;
            if (CrackingEffect == "E0")
                setage = decimal.Parse(_componentViewModel.ComponentAge, CultureInfo.CurrentCulture);
            else
                setage = AgeSinceLastInspection;

            decimal[] ages = new[] { 1M, setage };
            decimal[] dfs = new[] { DfSsc, DfHicSohic,DfExternalClscc,  DfInternalClscc};
            var agemax = ages.Max();
            var dfmax = dfs.Max();
            double res = decimal.ToDouble(dfmax) * (Math.Pow(decimal.ToDouble(agemax), 1.1));
            decimal output = decimal.Parse(res.ToString(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture);
            return output;
        }
    }
}