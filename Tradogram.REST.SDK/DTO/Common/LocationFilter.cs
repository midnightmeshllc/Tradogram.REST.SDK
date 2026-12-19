
namespace Tradogram.REST.SDK.DTO.Common
{
    public class LocationFilter : BaseFilter
    {

        /// <summary>
        /// Any valid branch name. Many can be passed in comma separated list.
        /// </summary>
        public string? BranchName { get; set; }
    }
}
