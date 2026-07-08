using Application.GetAllEmpleado;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromServices] IGetAllEmpleado service
            )
        {
            var result = await service.GetAllEmpleados();
            return Ok(result);
        }
    }
}
