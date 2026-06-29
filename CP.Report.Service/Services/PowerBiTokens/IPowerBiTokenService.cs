using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Services.PowerBiTokens
{
    public interface IPowerBiTokenService
    {
        Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
    }
}
