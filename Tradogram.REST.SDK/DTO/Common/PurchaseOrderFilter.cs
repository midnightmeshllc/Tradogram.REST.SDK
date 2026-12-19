
namespace Tradogram.REST.SDK.DTO.Common
{
    public class PurchaseOrderFilter : BaseFilter
    {

        /// <summary>
        /// Default is all possible statuses. Possible values are "Pending Approval", "Approval Rejected", "Pending Supplier", "Declined by Supplier", "Issued", "In Delivery", "Fully Received", "Closed", "Cancelled", "New Qoute", "Declined Qoute", "Waiting for Confirmation". 
        /// Multiple values should be comma separated. If not provided, it will default to all statuses.
        /// </summary>
        public string Status { get; set; } = "Pending Approval, Approval Rejected, Pending Supplier, Declined by Supplier, Issued, In Delivery, Fully Received, Closed, Cancelled, New Qoute, Declined Qoute, Witing for Confirmation";
        
        public FetchTypes FetchType { get; set; } = FetchTypes.Unflagged;
        public bool UpdateFetchFlag { get; set; } = false;
        public string? BuyerBranchName { get; set; } = null;

    }
}
