namespace Tradogram.REST.SDK.DTO.Common
{
    /// <summary>
    /// Base class for "Get" endpoint responses that may include pagination metadata.
    /// These properties are only populated by the API when pagination is enabled on the request
    /// (see <see cref="Request.PaginateResultsRequest"/>); otherwise they remain at their default values.
    /// </summary>
    public class PaginatedResponse
    {
        public int Page { get; set; } = 0;
        public int PerPage { get; set; } = 0;
        public int TotalRecords { get; set; } = 0;
        public bool HasMorePages { get; set; } = false;
    }
}
