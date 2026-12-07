using Microsoft.AspNetCore.Mvc;
using PavelNikolaevKt_31_23.Interfaces;
using PavelNikolaevKt_31_23.Models;

namespace PavelNikolaevKt_31_23.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyService _specialtyService;
        public SpecialtiesController(ISpecialtyService specialtyService) => _specialtyService = specialtyService;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Specialty specialty, CancellationToken token)
            => Ok(await _specialtyService.AddSpecialtyAsync(specialty, token));
    }
}