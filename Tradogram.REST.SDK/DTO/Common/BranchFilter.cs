
namespace Tradogram.REST.SDK.DTO.Common
{
    public class BranchFilter : BaseFilter
    {

        /// <summary>
        /// Any valid branch name. Many can be passed in comma separated list.
        /// </summary>
        public string? BranchName { get; set; }
    }
}
