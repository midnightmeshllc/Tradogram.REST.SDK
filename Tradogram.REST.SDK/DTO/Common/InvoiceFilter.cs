
namespace Tradogram.REST.SDK.DTO.Common
{
    public class InvoiceFilter : BaseFilter
    {

        /// <summary>
        /// Any valid branch name. Many can be passed in comma separated list.
        /// </summary>
        public string? BuyerBranchName { get; set; }
        public FetchTypes FetchType { get; set; } = FetchTypes.Unflagged;
        public bool UpdateFetchFlag { get; set; } = false;

        /// <summary>
        /// Default is all possible statuses except "Not Sent". Possible values are "Pending Approval", "Declined", "Approved for Payment", "Paid", "New" or "Approval Rejected". 
        /// Multiple values should be comma separated. If not provided, it will default to all statuses.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Valid values are: Issued, In Delivery, Fully Received, Closed or Cancelled.
        /// </summary>
        public string? PoStatus { get; set; }

        /// <summary>
        /// Valid values are: PO Invoice or Non-PO Invoice
        /// </summary>
        public string? InvoiceType { get; set; }
    }
}
