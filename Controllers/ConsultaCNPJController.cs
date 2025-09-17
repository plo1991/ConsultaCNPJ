using ConsultaCNPJ.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaCNPJ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultaCNPJController : ControllerBase
    {
        private IConsultaCNPJService consultaCNPJService;

        public ConsultaCNPJController(IConsultaCNPJService _consultaCNPJService)
        {
            consultaCNPJService = _consultaCNPJService;
        }

        [HttpGet("{cnpj}")]
        public async Task<IActionResult> ConsultaCNPJ(string cnpj)
        {
            return Ok(await consultaCNPJService.ConsultaCNPJ(cnpj));
        }
    }
}
