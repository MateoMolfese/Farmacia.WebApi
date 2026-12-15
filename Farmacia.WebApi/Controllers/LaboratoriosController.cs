using AutoMapper;
using Farmacia.Application;
using Farmacia.Application.Dtos.Laboratorio;
using Farmacia.Entities;
using Farmacia.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Farmacia.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LaboratoriosController : ControllerBase
    {
        private readonly ILogger<LaboratoriosController> _logger;
        private readonly IStringService _stringService;
        private readonly IApplication<Laboratorio> _laboratorio;
        private readonly IMapper _mapper;

        public LaboratoriosController(IApplication<Laboratorio> laboratorio
            , ILogger<LaboratoriosController> logger
            , IStringService stringService
            , IMapper mapper)
        {
            _laboratorio = laboratorio;
            _logger = logger;
            _stringService = stringService;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<LaboratorioResponseDto>>(_laboratorio.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
                return BadRequest();

            Laboratorio laboratorio = _laboratorio.GetById(Id.Value);
            if (laboratorio is null)
                return NotFound();

            return Ok(_mapper.Map<LaboratorioResponseDto>(laboratorio));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(LaboratorioRequestDto laboratorioRequestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var laboratorio = _mapper.Map<Laboratorio>(laboratorioRequestDto);
            _laboratorio.Save(laboratorio);
            return Ok(laboratorio.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, LaboratorioRequestDto laboratorioRequestDto)
        {
            if (!Id.HasValue)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest();

            Laboratorio laboratorioBack = _laboratorio.GetById(Id.Value);
            if (laboratorioBack is null)
                return NotFound();

            _mapper.Map(laboratorioRequestDto, laboratorioBack);
            _laboratorio.Save(laboratorioBack);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
                return BadRequest();

            Laboratorio laboratorioBack = _laboratorio.GetById(Id.Value);
            if (laboratorioBack is null)
                return NotFound();

            _laboratorio.Delete(laboratorioBack.Id);
            return Ok();
        }
    }
}
