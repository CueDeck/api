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

            CreateMap<ChannelEntity, ChannelDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<ChannelDto>(context.Mapper.Map<ChannelModel>(src)));

            CreateMap<ChannelDto, ChannelEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<ChannelEntity>(context.Mapper.Map<ChannelModel>(src)));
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

            CreateMap<ModeEntity, ModeDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<ModeDto>(context.Mapper.Map<ModeModel>(src)));

            CreateMap<ModeDto, ModeEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<ModeEntity>(context.Mapper.Map<ModeModel>(src)));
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

            CreateMap<FixtureEntity, FixtureDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<FixtureDto>(context.Mapper.Map<FixtureModel>(src)));

            CreateMap<FixtureDto, FixtureEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<FixtureEntity>(context.Mapper.Map<FixtureModel>(src)));
        }
        #endregion

        #region Spectacle Fixture Mapping
        private void ConfigureSpectacleFixtureMapping()
        {
            CreateMap<UserEntity, UserModel>()
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.UrlServer))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName))
                .ReverseMap()
                .ForMember(dest => dest.UrlServer, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username));

            CreateMap<UserModel, UserDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.ElementDtos, opt => opt.MapFrom(src => src.FixtureModels))
                .ReverseMap()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.FixtureModels, opt => opt.MapFrom(src => src.ElementDtos));

            CreateMap<UserEntity, UserDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<UserDto>(context.Mapper.Map<UserModel>(src)));

            CreateMap<UserDto, UserEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<UserEntity>(context.Mapper.Map<UserModel>(src)));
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

            CreateMap<SceneEntity, SceneDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<SceneDto>(context.Mapper.Map<SceneModel>(src)));

            CreateMap<SceneDto, SceneEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<SceneEntity>(context.Mapper.Map<SceneModel>(src)));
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

            CreateMap<SequenceEntity, SequenceDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<SequenceDto>(context.Mapper.Map<SequenceModel>(src)));

            CreateMap<SequenceDto, SequenceEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<SequenceEntity>(context.Mapper.Map<SequenceModel>(src)));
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

            CreateMap<SpectacleEntity, SpectacleDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<SpectacleDto>(context.Mapper.Map<SpectacleModel>(src)));

            CreateMap<SpectacleDto, SpectacleEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<SpectacleEntity>(context.Mapper.Map<SpectacleModel>(src)));
        }
        #endregion

        #region User Mapping
        private void ConfigureUserMapping()
        {
            CreateMap<UserEntity, UserModel>()
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.UrlServer))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName))
                .ReverseMap()
                .ForMember(dest => dest.UrlServer, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username));

            CreateMap<UserModel, UserDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.ElementDtos, opt => opt.MapFrom(src => src.FixtureModels))
                .ReverseMap()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Url, opt => opt.MapFrom(src => src.Url))
                .ForMember(dest => dest.FixtureModels, opt => opt.MapFrom(src => src.ElementDtos));

            CreateMap<UserEntity, UserDto>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<UserDto>(context.Mapper.Map<UserModel>(src)));

            CreateMap<UserDto, UserEntity>()
                .ConvertUsing((src, dest, context) => context.Mapper.Map<UserEntity>(context.Mapper.Map<UserModel>(src)));
        }
        #endregion
    }
}