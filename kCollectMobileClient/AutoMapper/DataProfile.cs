using AutoMapper;
using ApiEntities = KCollect.Shared.DTO.Mobile.Entities;
using DbEntities = kCollectMobileClient.Database.Entities;
using AppEntities = kCollectMobileClient.Objects;
using kCollectMobileClient.Services;
using DiagramEntites = Kodys.Diagram.Data;

namespace kCollectMobileClient.AutoMapper;

internal class DataProfile : Profile
{
    public DataProfile()
    {
        AllowNullCollections = true;

        CreateMap<DateTimeOffset, DateTime>()
            .ConstructUsing(dtoffset => dtoffset.DateTime);

        #region API <-> App
        CreateMap<AppEntities.Data, ApiEntities.Data>()
            .ForMember(dst => dst.JsonObject, opt => opt.MapFrom(src => src.Json))
            .ForAllMembers(opt => opt.ExplicitExpansion());
        CreateMap<ApiEntities.Data, AppEntities.Data>()
            .ForMember(dst => dst.Json, opt => opt.MapFrom(src => src.JsonObject))
            .AfterMap((src, dst) => dst.SavedUTC = null)
            .ForAllMembers(opt => opt.ExplicitExpansion());
        CreateMap<ApiEntities.Data, AppEntities.GlobalData>()
            .ForMember(dst => dst.Json, opt => opt.MapFrom(src => src.JsonObject))
            .ForAllMembers(opt => opt.ExplicitExpansion());
        #endregion

        #region App <-> DB
        CreateMap<AppEntities.Process, DbEntities.Process>()
            .ForMember(p => p.Json, a => a.MapFrom(a => Serializator.Serialize(a.StateMachine)));
        CreateMap<DbEntities.Process, AppEntities.Process>()
            .ForMember(dst => dst.StateMachine, opt => opt.MapFrom(src => Serializator.Deserialize<DiagramEntites.StateMachine>(src.Json)));

        CreateMap<DbEntities.Process, AppEntities.ProcessMetadata>();

        CreateMap<DiagramEntites.StateMachine, DbEntities.GlobalDataDefinition>()
            .ForMember(p => p.Json, a => a.MapFrom(a => Serializator.Serialize(a)))
            .ForMember(p => p.Id, a => a.MapFrom(a => Guid.Empty))
            .AfterMap((sm, def) => def.Id = sm.Id.Id);
        CreateMap<DbEntities.GlobalDataDefinition, DiagramEntites.StateMachine>()
            .ConvertUsing(gd => Serializator.Deserialize<DiagramEntites.StateMachine>(gd.Json));
        #endregion
    }
}
