
namespace Tradogram.REST.SDK.DTO.Common
{
    public class RequisitionFilter : BaseFilter
    {

        /// <summary>
        /// Default value is "Pending Approval, Rejected, Open, Closed, Fulfilled, Cancelled". Possible values are "Pending Approval", "Rejected", "Open", "Closed", "Fulfilled", "Cancelled".
        /// Multiple values should be comma separated. If not provided, it will default to all six statuses.
        /// </summary>
        public string Status { get; set; } = "Pending Approval, Rejected, Open, Closed, Fulfilled, Cancelled";
        public FetchTypes FetchType { get; set; } = FetchTypes.Unflagged;
        public bool UpdateFetchFlag { get; set; } = false;
        public string? BuyerBranchName { get; set; } = null;

    }
}
