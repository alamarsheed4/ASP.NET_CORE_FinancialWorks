using Microsoft.AspNetCore.Mvc;

namespace FinancialWorks.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class FinancialController : ControllerBase
    {

        [HttpGet(Name ="GetCompanyDetails")]
        public IActionResult GetComapnyData()
        {
            return Ok("Total Revenue in 2026 : $234553");
        }
    }
}
