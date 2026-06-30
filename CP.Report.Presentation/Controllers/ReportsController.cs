using CP.Report.Application.Application.Reports.Queries;
using CP.Report.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CP.Report.Presentation.Controllers
{
    public class ReportsController : ApiController
    {
        public ReportsController(ISender sender) : base(sender)
        {
        }


        [HttpGet]
        [Route("reportbi")]
        public async Task<IActionResult> ImportQueueDistribute([FromQuery] ReportQuery query, CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(query, cancellationToken));
        }
    }
}
