using AutoMapper;
using LAB11_OsmarAE.Application.DTOs;
using LAB11_OsmarAE.Domain.Entities;

namespace LAB11_OsmarAE.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        
        CreateMap<Response, ResponseDto>();
        
        CreateMap<Ticket, TicketDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Ticket, TicketDetailsDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        
    }
}