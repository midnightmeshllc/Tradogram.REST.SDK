
namespace Tradogram.REST.SDK.DTO.Common
{
    public class GlAccountFilter : BaseFilter
    {

        /// <summary>
        /// Controls whether the filter retrieves only active GL Accounts or all GL Accounts. If set to true, only active GL Accounts will be retrieved; if false, all GL Accounts will be retrieved. Default value is true.
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
