using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Aims.DataPersistence;
using HCML.Data.Models;
using st=HCML.Structure.Models;

using HCML.Mechanical.Models;

namespace HCML.Web.Models
{
    public class ModelSearchResult
    {
        public string Q { get; set; }
    }
    public sealed class HCMLSystemInfomation
    {
        public static string[] AssemblyVersion = new[]{
            $"{nameof(HCML.Data)} - {Assembly.GetAssembly(typeof(AimsDb)).GetName().Version}",
            $"{nameof(HCML.Structure)} - {Assembly.GetAssembly(typeof(st.Platform)).GetName().Version}",
            $"{nameof(HCML.Pipeline)} - {Assembly.GetAssembly(typeof(Pipeline.Models.Pipeline)).GetName().Version}",
            $"{nameof(HCML.Mechanical)} - {Assembly.GetAssembly(typeof(MechanicalStatic)).GetName().Version}",
        };
    }


}