using HCML.Structure.ViewModels;

namespace HCML.Structure.Calculators
{
    public abstract class BaseCriteria
    {
        protected CraneViewModel Crane;
        protected CraneMethodologyViewModel _methodology;

        public BaseCriteria(CraneViewModel crane, CraneMethodologyViewModel craneMethodology)
        {
            Crane = crane;
            _methodology = craneMethodology;
        }
    }
}