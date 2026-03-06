using AutoMapper;
using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ConfigureChannelMapping();
            ConfigureModeMapping();
            ConfigureFixtureMapping();
            ConfigureSpectacleFixtureMapping();
            ConfigureSceneMapping();
            ConfigureSequenceMapping();
            ConfigureSpectacleMapping();
            ConfigureUserMapping();
        }

        #region Channel Mapping
        private void ConfigureChannelMapping()
        {
            CreateMap<ChannelEntity, ChannelModel>()
                .ConstructUsing(src => new ChannelModel(src.Id, (Model.ChannelType)src.Type, src.IsTechnical, src.NumChannel, src.IdMode))
                .ReverseMap();

            CreateMap<ChannelModel, ChannelDto>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.NumChannel))
                .ForMember(dest => dest.ChannelType, opt => opt.MapFrom(src => src.Type.ToString()))
                .ReverseMap()
                .ConstructUsing(src => new ChannelModel(src.Id, Model.ChannelType.GENERIC, src.IsTechnical, src.Value, 0))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => Enum.Parse<Model.ChannelType>(src.ChannelType ?? "GENERIC", true)));
        }
        #endregion

        #region Mode Mapping
        private void ConfigureModeMapping()
        {
            CreateMap<ModeEntity, ModeModel>()
                .ForMember(dest => dest.ChannelModels, opt => opt.MapFrom(src => src.Channels))
                .ForMember(dest => dest.FixtureModels, opt => opt.MapFrom(src => src.Fixture != null ? new List<FixtureEntity> { src.Fixture } : null))
                .ReverseMap()
                .ForMember(dest => dest.Channels, opt => opt.MapFrom(src => src.ChannelModels));

            CreateMap<ModeModel, ModeDto>()
                .ForMember(dest => dest.Elements, opt => opt.MapFrom(src => src.ChannelModels))
                .ReverseMap()
                .ForMember(dest => dest.ChannelModels, opt => opt.MapFrom(src => src.Elements.OfType<ChannelDto>()));
        }
        #endregion

        #region Fixture Mapping
        private void ConfigureFixtureMapping()
        {
            CreateMap<FixtureEntity, FixtureModel>()
                .ForMember(dest => dest.ModeModels, opt => opt.MapFrom(src => src.Modes))
                .ReverseMap()
                .ForMember(dest => dest.Modes, opt => opt.MapFrom(src => src.ModeModels));

            CreateMap<FixtureModel, FixtureDto>()
                .ForMember(dest => dest.Elements, opt => opt.MapFrom(src => src.ModeModels))
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.ModeModels, opt => opt.MapFrom(src => src.Elements.OfType<ModeDto>()));
        }
        #endregion

        #region Spectacle Fixture Mapping
        private void ConfigureSpectacleFixtureMapping()
        {
            CreateMap<SpectacleFixtureEntity, SpectacleFixtureModel>()
                .ForMember(dest => dest.ModeModels, opt => opt.MapFrom(src => src.Mode != null ? new List<ModeEntity> { src.Mode } : null))
                .ReverseMap();

            CreateMap<SpectacleFixtureModel, FixtureDto>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.Elements, opt => opt.MapFrom(src => src.ModeModels))
                .AfterMap((src, dest) => {
                    var mode = src.ModeModels?.FirstOrDefault();
                    var fixture = mode?.FixtureModels?.FirstOrDefault();
                    if (fixture != null)
                    {
                        dest.Name = fixture.Name;
                        dest.Manufacturer = fixture.Manufacturer;
                        dest.Reference = fixture.Reference;
                    }
                });
        }
        #endregion

        #region Scene Mapping
        private void ConfigureSceneMapping()
        {
            CreateMap<SceneEntity, SceneModel>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.Date)))
                .ForMember(dest => dest.ChannelModels, opt => opt.MapFrom(src => src.Channels))
                .ForMember(dest => dest.SpectacleFixtureModels, opt => opt.MapFrom(src => src.SpectacleFixtures))
                .ReverseMap()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToDateTime(TimeOnly.MinValue)));

            CreateMap<SceneModel, SceneDto>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToDateTime(TimeOnly.MinValue)))
                .AfterMap((src, dest, context) => {
                    if (src.ChannelModels != null)
                        foreach (var c in src.ChannelModels) dest.Elements.Add(context.Mapper.Map<ChannelDto>(c));
                    if (src.SpectacleFixtureModels != null)
                        foreach (var f in src.SpectacleFixtureModels) dest.Elements.Add(context.Mapper.Map<FixtureDto>(f));
                });
        }
        #endregion

        #region Sequence Mapping
        private void ConfigureSequenceMapping()
        {
            CreateMap<SequenceEntity, SequenceModel>()
                .ForMember(dest => dest.SceneModels, opt => opt.MapFrom(src => src.SequenceScenes.Select(ss => ss.Scene)))
                .ReverseMap();

            CreateMap<SequenceModel, SequenceDto>()
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.DateCreation.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.LastModifiedDate, opt => opt.MapFrom(src => src.DateLastModification.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Elements, opt => opt.MapFrom(src => src.SceneModels))
                .ReverseMap();
        }
        #endregion

        #region Spectacle Mapping
        private void ConfigureSpectacleMapping()
        {
            CreateMap<SpectacleEntity, SpectacleModel>()
                .ForMember(dest => dest.SceneModels, opt => opt.MapFrom(src => src.Scenes))
                .ForMember(dest => dest.SequenceModels, opt => opt.MapFrom(src => src.SequenceSpectacles.Select(ss => ss.Sequence)))
                .ForMember(dest => dest.SpectacleFixtureModels, opt => opt.MapFrom(src => src.SpectacleFixtures))
                .ReverseMap();

            CreateMap<SpectacleModel, SpectacleDto>()
                .AfterMap((src, dest, context) => {
                    if (src.SceneModels != null)
                        foreach (var s in src.SceneModels) dest.Elements.Add(context.Mapper.Map<SceneDto>(s));
                    if (src.SequenceModels != null)
                        foreach (var q in src.SequenceModels) dest.Elements.Add(context.Mapper.Map<SequenceDto>(q));
                    if (src.SpectacleFixtureModels != null)
                        foreach (var f in src.SpectacleFixtureModels) dest.Elements.Add(context.Mapper.Map<FixtureDto>(f));
                });
        }
        #endregion

        #region User Mapping
        private void ConfigureUserMapping()
        {
            CreateMap<UserEntity, UserModel>()
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.UrlServer))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName))
                .ReverseMap();

            CreateMap<UserModel, UserDto>()
                .ForMember(dest => dest.ElementDtos, opt => opt.MapFrom(src => src.FixtureModels))
                .ReverseMap();
        }
        #endregion
    }
}