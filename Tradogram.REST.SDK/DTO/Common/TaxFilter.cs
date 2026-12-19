
namespace Tradogram.REST.SDK.DTO.Common
{
    public class TaxFilter : BaseFilter
    {

        /// <summary>
        /// Valid values are "Purchases", "Sales". No default applied.
        /// </summary>
        public string? TaxType { get; set; }
    }
}
