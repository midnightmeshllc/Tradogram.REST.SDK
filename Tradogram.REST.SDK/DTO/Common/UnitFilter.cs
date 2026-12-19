
namespace Tradogram.REST.SDK.DTO.Common
{
    public class UnitFilter : BaseFilter
    {

        /// <summary>
        /// No filter is applied by default. Valid values are "Length", "Weight", "Volume", "Area", "Pieces", "Time". Multiple values should be comma separated. If not provided, it will default to all unit groups.
        /// </summary>
        public string? UnitGroupName { get; set; }
    }
}
