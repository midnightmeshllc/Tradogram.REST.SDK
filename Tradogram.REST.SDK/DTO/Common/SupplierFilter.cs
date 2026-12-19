

namespace Tradogram.REST.SDK.DTO.Common
{
    public class SupplierFilter : BaseFilter
    {
        /// <summary>
        /// Default value is "Pending Approval, Active, Inactive". Possible values are "Pending Approval", "Active", "Inactive". 
        /// Multiple values should be comma separated. If not provided, it will default to all three statuses.
        /// </summary>
        public string? Status { get; set; } = "Pending Approval, Active, Inactive";

        /// <summary>
        /// Any valid Branch Name. If not provided, it will default to null and suppliers from all branches will be returned.
        /// </summary>
        public string? BranchName { get; set; } = null;
    }
}
