using System;

namespace HCML.Proto.Base
{
    public interface IAudited
    {
        DateTime? CreatedOn { get; set; }
        string CreatedBy { get; set; }

        DateTime? ModifiedOn { get; set; }
        string ModifiedBy { get; set; }
    }
}
