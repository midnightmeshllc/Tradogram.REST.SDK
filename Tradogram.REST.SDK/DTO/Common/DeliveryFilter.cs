
namespace Tradogram.REST.SDK.DTO.Common
{
    public class DeliveryFilter : BaseFilter
    {

        /// <summary>
        /// Defaults to include all Statuses. Possible values are "In Delivery", "Fully Received" or "Closed". 
        /// Multiple values should be comma separated. If not provided, it will default to all statuses.
        /// </summary>
        public string Status { get; set; }
        public FetchTypes FetchType { get; set; } = FetchTypes.Unflagged;
        public bool UpdateFetchFlag { get; set; } = false;

        /// <summary>
        /// Any valid branch name. Many can be passed in comma separated list.
        /// </summary>
        public string? BuyerBranchName { get; set; }
    }
}
