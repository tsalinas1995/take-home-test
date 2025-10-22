using AutoMapper;
using Fundo.Applications.Domain.Entities;
using Fundo.Applications.WebApi.Dto;

namespace Fundo.Applications.WebApi.Mappers
{
    public class LoanMapper : Profile
    {
        public LoanMapper()
        {
            CreateMap<Loan, LoanDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.ApplicantName, opt => opt.MapFrom(src => src.Applicant != null ? src.Applicant.Name : string.Empty));
        }
    }
}
