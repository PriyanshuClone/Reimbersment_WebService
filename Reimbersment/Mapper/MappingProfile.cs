using AutoMapper;
using Reimbersment.DTOs;
using Reimbersment.Models;

namespace Reimbersment.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ReimburshmentMasterDto, ReimburshmentMaster>();
            CreateMap<ReimburshmentMaster, ReimburshmentMasterDto>();

            CreateMap<ReimburshmentLimitsDto, ReimburshmentLimits>();
            CreateMap<ReimburshmentLimits, ReimburshmentLimitsDto>();

            CreateMap<ReimburshmentLimitsFieldDto, ReimburshmentLimits>();
            CreateMap<ReimburshmentLimits, ReimburshmentLimitsFieldDto>();

            CreateMap<DesignationDto, Designation>();
            CreateMap<Designation, DesignationDto>();

        }

    }
}
