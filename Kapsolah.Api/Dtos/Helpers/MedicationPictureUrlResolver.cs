using AutoMapper;
using Kapsolah.Core.Model.Medication;

namespace Kapsolah.Api.Dtos.Helpers
{
    public class MedicationPictureUrlResolver : IValueResolver<Medication, MedicationToReturnDto, string>
    {
        private readonly IConfiguration configuration;

        public MedicationPictureUrlResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(Medication source, MedicationToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
                return $"{configuration["ApiBaseUrl"]}/{source.PictureUrl}";
            return string.Empty;
        }
    }
}
