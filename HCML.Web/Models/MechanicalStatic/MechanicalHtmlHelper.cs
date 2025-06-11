using System.Linq;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.Models;
using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HCML.Web.Models.Pipes
{
    public sealed class MechanicalHtmlHelper
    {
        public static SelectList HSECOFFluidFlamability
        {
            get
            {
                return new SelectList(MEDropdownlist.HSECOFFluidFlamability.Select(d=> d.Item1));
            }
        }
        
        
        public static SelectList HSECOFFluidToxicity
        {
            get
            {
                return new SelectList(MEDropdownlist.HSECOFFluidToxicity.Select(d=> d.Item1));
            }
        }

        public static SelectList ComponentTypes{
            get{
                return new SelectList(MEDropdownlist.ComponentTypes);
            }
        }


        public static SelectList ComponentCategory{
            get{
                return new SelectList(MEDropdownlist.ComponentCategory);
            }
        }
        
        public static SelectList Material{
            get{
                return new SelectList(MEDropdownlist.Material);
            }
        }     
        public static SelectList ProductTypes{
            get{
                return new SelectList(MEDropdownlist.ProductTypes);
            }
        }

        public static SelectList NoOfInspection
        {

            get
            {
                return  new SelectList(MEDropdownlist.NoOfInspection);
            }
        }

        public static SelectList Effectiveness{
            get{
                return new SelectList(MEDropdownlist.Effectiveness);
            }
        }
        public static SelectList PaintingCondition{
            get{
                return new SelectList(MEDropdownlist.PaintingCondition.Select(d=> d.Key).ToArray());
            }
        }
        public static SelectList InsulationCondition{
            get{
                return new SelectList(MEDropdownlist.InsulationCondition.Select(d => d.Key).ToArray());
            }
        }
  public static SelectList InternalThinningMechanism{
            get{
                return new SelectList(MEDropdownlist.InternalThinningMechanism);
            }
        }
        public static SelectList CRMethod{
            get{
                return new SelectList(MEDropdownlist.CRMethod);
            }
        }

        public static SelectList PipeSupportQuality
        {
            get
            {
                return  new SelectList(MEDropdownlist.PipeSupportQuality);
            }
        }
    }
}