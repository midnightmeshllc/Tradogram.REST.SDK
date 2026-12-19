
namespace Tradogram.REST.SDK.DTO.Common
{
    public class ItemFilter : BaseFilter
    {

        /// <summary>
        /// Any valid Branch Name. If not provided, it will default to null and suppliers from all branches will be returned.
        /// </summary>
        public string? BranchName { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsCompanyWide { get; set; }
    }
}
