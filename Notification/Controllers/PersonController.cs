using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Notification.Data;

namespace Notification.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly DataContext _context;
        public PersonController(DataContext context)
        {
            _context = context;
        }
        [HttpGet("status")]
        public IActionResult GetPersonStatus()
        {
            var persons = _context.Persons.ToList();

            var response = persons.Select(p => {
                string regMsg = p.Registraion == "yes" ? "Registered" : "Not Registered";
                string benMsg = p.Beneficiary == "yes" ? "Beneficiary Active" : "Beneficiary Inactive";
                string fundMsg = p.FundTransfer == "yes" ? "Fund Transfer Enabled" : "Fund Transfer Disabled";

                return new
                {
                    Id = p.Id,
                    RegistrationStatus = regMsg,
                    BeneficiaryStatus = benMsg,
                    FundTransferStatus = fundMsg,
                    Message = $"{regMsg}, {benMsg}, {fundMsg}"
                };
            });

            return Ok(response);
        }


    }
}
