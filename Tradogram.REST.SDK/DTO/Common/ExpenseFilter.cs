
namespace Tradogram.REST.SDK.DTO.Common
{
    public class ExpenseFilter : BaseFilter
    {

        /// <summary>
        /// Defaults to all possible statuses except "Rejected". Possible values are "Pending Approval", "Fully Received", or "Closed". 
        /// Multiple values should be comma separated. If not provided, it will default to all statuses.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Any valid branch name. Many can be passed in comma separated list.
        /// </summary>
        public string? BuyerBranchName { get; set; }
        public FetchTypes FetchType { get; set; } = FetchTypes.Unflagged;
        public bool UpdateFetchFlag { get; set; } = false;
    }
}
