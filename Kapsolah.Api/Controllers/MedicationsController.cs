using AutoMapper;
using Kapsolah.Api.Dtos;
using Kapsolah.Api.Dtos.Helpers;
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
        //private readonly IGenericRepository<Medication> _medRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        #endregion

        #region Ctor
        public MedicationsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
          
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        #endregion

        #region Methods
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pagination<MedicationToReturnDto>>>> GetAllMedications([FromQuery]MedicationSpecificationsParams medParams)
        {
            var spec = new MedicationWithBrandAndCategorySpecs(medParams);
            var meds = await _unitOfWork.Repository<Medication>().GetAllWithSpecAsync(spec);

            var countSpec = new MedicationWithFiltersForCountSpecs(medParams);
            var count= await _unitOfWork.Repository<Medication>().GetCount(countSpec);

            var data = _mapper.Map<IReadOnlyList<Medication>,IReadOnlyList<MedicationToReturnDto>>(meds);

            return Ok(new Pagination<MedicationToReturnDto>(medParams.PageIndex,medParams.PageSize,count,data));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicationToReturnDto>> GetMedication(int id)
        {
            var spec = new MedicationWithBrandAndCategorySpecs(id);
            var med = await _unitOfWork.Repository<Medication>().GetWithSpecsAsync(spec);
            if (med == null)
                return NotFound();
            var data = _mapper.Map<Medication, MedicationToReturnDto>(med);
            return Ok(data);
            
        }

      
        #endregion

    }
}
