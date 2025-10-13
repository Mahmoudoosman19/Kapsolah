using AutoMapper;
using Kapsolah.Api.Dtos;
using Kapsolah.Core.IRepository;
using Kapsolah.Core.Model.Medication;
using Kapsolah.Core.Specifications;
using Kapsolah.Core.Specifications.MedicationSpecifications;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kapsolah.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicationsController : ControllerBase
    {
        #region Fildes
        private readonly IGenericRepository<Medication> _medRepo;
        private readonly IMapper _mapper;

        #endregion

        #region Ctor
        public MedicationsController(IGenericRepository<Medication> repository, IMapper mapper)
        {
            _medRepo = repository;
            _mapper = mapper;
        }
        #endregion

        #region Methods
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicationToReturnDto>>> GetAllMedications()
        {
            var spec = new MedicationWithBrandAndCategorySpecs();
            var meds = await _medRepo.GetAllWithSpecAsync(spec);

            var data = _mapper.Map<IReadOnlyList<Medication>,IReadOnlyList<MedicationToReturnDto>>(meds);
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicationToReturnDto>> GetMedication(int id)
        {
            var spec = new MedicationWithBrandAndCategorySpecs(id);
            var med = await _medRepo.GetWithSpecsAsync(spec);
            if (med == null)
                return NotFound();
            var data = _mapper.Map<Medication, MedicationToReturnDto>(med);
            return Ok(data);
            
        }

      
        #endregion

    }
}
