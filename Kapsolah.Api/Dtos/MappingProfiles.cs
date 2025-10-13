using AutoMapper;
using Kapsolah.Core.Model.Medication;

namespace Kapsolah.Api.Dtos
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Medication, MedicationToReturnDto>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.Category, o => o.MapFrom(s => s.Category.Name));
           
        }
    }
}
