using AutoMapper;
using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    // Centralized AutoMapper profile for Entity <-> Model <-> DTO conversions.
    // Conventions used:
    // - Prefer mapping via Model when possible to avoid duplicate logic.
    // - Use ReverseMap() where the mapping is symmetrical.
    // - Use explicit ForMember / Ignore for name differences or missing properties.
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Enum mappings between different enum types (Entities <-> Model)
            CreateMap<Entities.ChannelType, Model.ChannelType>().ConvertUsing(src => (Model.ChannelType)src);
            CreateMap<Model.ChannelType, Entities.ChannelType>().ConvertUsing(src => (Entities.ChannelType)src);

            CreateMap<DateTime, DateOnly>()
                .ConvertUsing(d => DateOnly.FromDateTime(d));

            CreateMap<DateOnly, DateTime>()
                .ConvertUsing(d => d.ToDateTime(TimeOnly.MinValue));

            ConfigureFixtureMappings();
            ConfigureModeMappings();
            ConfigureChannelMappings();
            ConfigureSceneMappings();
            ConfigureSequenceMappings();
            ConfigureSpectacleMappings();
            ConfigureUserMappings();

            // Lightweight mapping for join / relation DTOs
            CreateMap<SequenceSceneEntity, SequenceSceneDto>()
                // Entity.Id <-> DTO.IdSequenceScene
                .ForMember(d => d.IdSequenceScene, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.Scene, opt => opt.MapFrom(s => s.Scene));
            CreateMap<SequenceSceneDto, SequenceSceneEntity>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.IdSequenceScene))
                .ForMember(d => d.Scene, opt => opt.MapFrom(s => s.Scene));
        }
        
        private static Model.ChannelType ParseChannelType(string? value)
        {
            return Enum.TryParse<Model.ChannelType>(value, true, out var ct)
                ? ct
                : Model.ChannelType.GENERIC;
        }

        #region Fixture
        private void ConfigureFixtureMappings()
        {
            // Entity <-> Model
            CreateMap<FixtureEntity, FixtureModel>()
                .ForMember(d => d.ModeModels, opt => opt.MapFrom(s => s.Modes))
                .ForMember(d => d.UserModels, opt => opt.MapFrom(s => s.Users))
                .ReverseMap()
                .ForMember(d => d.Modes, opt => opt.MapFrom(s => s.ModeModels))
                .ForMember(d => d.Users, opt => opt.MapFrom(s => s.UserModels));

            // Model <-> DTO
            CreateMap<FixtureModel, FixtureDto>()
                // DTO.Address exists only on DTO: ignore when mapping from Model
                .ForMember(d => d.Address, opt => opt.Ignore())
                .ForMember(d => d.Elements, opt => opt.MapFrom(m => m.ModeModels))
                .AfterMap((m, d, ctx) =>
                {
                    foreach (var mode in ctx.Mapper.Map<IEnumerable<ModeDto>>(m.ModeModels))
                        d.Elements.Add(mode);
                })
                .ReverseMap()
                .ForMember(m => m.ModeModels, opt => opt.MapFrom(d => d.Elements.OfType<ModeDto>()));

            // Entity <-> DTO via Model to keep logic single-source
            CreateMap<FixtureEntity, FixtureDto>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<FixtureDto>(ctx.Mapper.Map<FixtureModel>(src)));
            CreateMap<FixtureDto, FixtureEntity>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<FixtureEntity>(ctx.Mapper.Map<FixtureModel>(src)));
        }
        #endregion

        #region Mode
        private void ConfigureModeMappings()
        {
            CreateMap<ModeEntity, ModeModel>()
                .ForMember(d => d.ChannelModels, opt => opt.MapFrom(s => s.Channels))
                .ForMember(d => d.SpectacleFixtureModels, opt => opt.MapFrom(s => s.SpectacleFixtures))
                .ForMember(d => d.FixtureModels, opt => opt.MapFrom(s => new[] { s.Fixture }))
                .ReverseMap()
                .ForMember(d => d.Channels, opt => opt.MapFrom(m => m.ChannelModels))
                .ForMember(d => d.SpectacleFixtures, opt => opt.MapFrom(m => m.SpectacleFixtureModels))
                .ForMember(d => d.Fixture, opt => opt.MapFrom(m => m.FixtureModels.FirstOrDefault()));

            CreateMap<ModeModel, ModeDto>()
                .ForMember(d => d.Elements, opt => opt.MapFrom(m => m.ChannelModels))
                .ReverseMap()
                .ForMember(m => m.ChannelModels, opt => opt.MapFrom(d => d.Elements.OfType<ChannelDto>()));

            // Entity <-> DTO via Model
            CreateMap<ModeEntity, ModeDto>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<ModeDto>(ctx.Mapper.Map<ModeModel>(src)));
            CreateMap<ModeDto, ModeEntity>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<ModeEntity>(ctx.Mapper.Map<ModeModel>(src)));
        }
        #endregion

        #region Channel
        private void ConfigureChannelMappings()
        {
            // Entity <-> Model (use constructor-like mapping behavior by mapping fields)
            CreateMap<ChannelEntity, ChannelModel>()
                .ForMember(d => d.Type, opt => opt.MapFrom(s => (Model.ChannelType)s.Type))
                .ForMember(d => d.NumChannel, opt => opt.MapFrom(s => s.NumChannel))
                .ReverseMap()
                .ForMember(d => d.Type, opt => opt.MapFrom(m => (Entities.ChannelType)m.Type))
                .ForMember(d => d.NumChannel, opt => opt.MapFrom(m => Math.Clamp(m.NumChannel, 0, 511)));

            // Model <-> DTO (string enum representation + value <-> NumChannel)
            CreateMap<ChannelModel, ChannelDto>()
                .ForMember(d => d.Value, opt => opt.MapFrom(m => m.NumChannel))
                .ForMember(d => d.ChannelType, opt => opt.MapFrom(m => m.Type.ToString()))
                .ForMember(d => d.IsTechnical, opt => opt.MapFrom(m => m.IsTechnical))
                .ReverseMap()
                .ForMember(m => m.NumChannel, opt => opt.MapFrom(d => Math.Clamp(d.Value, 0, 511)))
                .ForMember(m => m.Type, opt => opt.MapFrom(d => ParseChannelType(d.ChannelType)))
                .ForMember(m => m.IdMode, opt => opt.Ignore());
            // Entity <-> DTO via Model
            CreateMap<ChannelEntity, ChannelDto>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<ChannelDto>(ctx.Mapper.Map<ChannelModel>(src)));

            CreateMap<ChannelDto, ChannelEntity>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<ChannelEntity>(ctx.Mapper.Map<ChannelModel>(src)));
        }
        #endregion

        #region Scene
        private void ConfigureSceneMappings()
        {
            // Entity <-> Model: DateTime <-> DateOnly conversion
            CreateMap<SceneEntity, SceneModel>()
                .ForMember(d => d.Date, opt => opt.MapFrom(s => DateOnly.FromDateTime(s.Date)))
                .ForMember(d => d.ChannelModels, opt => opt.MapFrom(s => s.Channels))
                .ForMember(d => d.SpectacleFixtureModels, opt => opt.MapFrom(s => s.SpectacleFixtures))
                .ReverseMap()
                .ForMember(e => e.Date, opt => opt.MapFrom(m => m.Date.ToDateTime(TimeOnly.MinValue)));

            // Model <-> DTO: DateOnly <-> DateTime and Elements composition
            CreateMap<SceneModel, SceneDto>()
                .ForMember(d => d.Date, opt => opt.MapFrom(m => m.Date.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.Time, opt => opt.MapFrom(m => m.Time))
                .ForMember(d => d.FadeIn, opt => opt.MapFrom(m => m.FadeIn))
                .ForMember(d => d.FadeOut, opt => opt.MapFrom(m => m.FadeOut))
                .ForMember(d => d.Intensity, opt => opt.MapFrom(m => m.Intensity))
                .AfterMap((m, d, ctx) =>
                {
                    foreach (var c in ctx.Mapper.Map<IEnumerable<ChannelDto>>(m.ChannelModels)) d.Elements.Add(c);
                    foreach (var f in ctx.Mapper.Map<IEnumerable<FixtureDto>>(m.SpectacleFixtureModels)) d.Elements.Add(f);
                })
                .ReverseMap()
                .ForMember(m => m.ChannelModels, opt => opt.MapFrom(d => d.Elements.OfType<ChannelDto>()))
                .ForMember(m => m.SpectacleFixtureModels, opt => opt.MapFrom(d => d.Elements.OfType<FixtureDto>()));

            // Entity <-> DTO via Model
            CreateMap<SceneEntity, SceneDto>()
                .ConvertUsing((s, _, ctx) => ctx.Mapper.Map<SceneDto>(ctx.Mapper.Map<SceneModel>(s)));
            CreateMap<SceneDto, SceneEntity>()
                .ForMember(e => e.Id, opt => opt.Ignore())
                .ConvertUsing((d, _, ctx) => ctx.Mapper.Map<SceneEntity>(ctx.Mapper.Map<SceneModel>(d)));
        }
        #endregion

        #region Sequence
        private void ConfigureSequenceMappings()
        {
            // Entity <-> Model
            CreateMap<SequenceEntity, SequenceModel>()
                .ForMember(m => m.SceneModels, opt => opt.MapFrom(e => e.SequenceScenes.Select(ss => ss.Scene)))
                .ReverseMap();

            // Model <-> DTO: DateOnly <-> DateTime and scene elements
            CreateMap<SequenceModel, SequenceDto>()
                .ForMember(d => d.CreationDate, opt => opt.MapFrom(m => m.DateCreation.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.LastModifiedDate, opt => opt.MapFrom(m => m.DateLastModification.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.Elements, opt => opt.MapFrom(m => m.SceneModels))
                .ReverseMap()
                .ForMember(m => m.SceneModels, opt => opt.MapFrom(d => d.Elements.OfType<SceneDto>()));

            // Entity <-> DTO via Model
            CreateMap<SequenceEntity, SequenceDto>()
                .ConvertUsing((s, _, ctx) => ctx.Mapper.Map<SequenceDto>(ctx.Mapper.Map<SequenceModel>(s)));
            CreateMap<SequenceDto, SequenceEntity>()
                .ForMember(e => e.Id, opt => opt.Ignore())
                .ConvertUsing((d, _, ctx) => ctx.Mapper.Map<SequenceEntity>(ctx.Mapper.Map<SequenceModel>(d)));
        }
        #endregion

        #region Spectacle
        private void ConfigureSpectacleMappings()
        {
            CreateMap<SpectacleEntity, SpectacleModel>()
                .ForMember(m => m.SceneModels, opt => opt.MapFrom(e => e.Scenes))
                .ForMember(m => m.SequenceModels, opt => opt.MapFrom(e => e.SequenceSpectacles.Select(ss => ss.Sequence)))
                .ForMember(m => m.SpectacleFixtureModels, opt => opt.MapFrom(e => e.SpectacleFixtures))
                .ReverseMap();

            CreateMap<SpectacleModel, SpectacleDto>()
                .ForMember(d => d.Elements, opt => opt.Ignore())
                .AfterMap((m, d, ctx) =>
                {
                    foreach (var s in ctx.Mapper.Map<IEnumerable<SceneDto>>(m.SceneModels)) d.Elements.Add(s);
                    foreach (var s in ctx.Mapper.Map<IEnumerable<SequenceDto>>(m.SequenceModels)) d.Elements.Add(s);
                    foreach (var f in ctx.Mapper.Map<IEnumerable<FixtureDto>>(m.SpectacleFixtureModels)) d.Elements.Add(f);
                })
                .ReverseMap()
                .ForMember(m => m.SceneModels, opt => opt.MapFrom(d => d.Elements.OfType<SceneDto>()))
                .ForMember(m => m.SequenceModels, opt => opt.MapFrom(d => d.Elements.OfType<SequenceDto>()))
                .ForMember(m => m.SpectacleFixtureModels, opt => opt.MapFrom(d => d.Elements.OfType<FixtureDto>()));

            // Entity <-> DTO via Model
            CreateMap<SpectacleEntity, SpectacleDto>()
                .ConvertUsing((s, _, ctx) => ctx.Mapper.Map<SpectacleDto>(ctx.Mapper.Map<SpectacleModel>(s)));
            CreateMap<SpectacleDto, SpectacleEntity>()
                .ForMember(e => e.Id, opt => opt.Ignore())
                .ConvertUsing((d, _, ctx) => ctx.Mapper.Map<SpectacleEntity>(ctx.Mapper.Map<SpectacleModel>(d)));
        }
        #endregion

        #region User
        private void ConfigureUserMappings()
        {
            // IdentityUser<long> derived entity -> Model
            CreateMap<UserEntity, UserModel>()
                .ForMember(m => m.Url, opt => opt.MapFrom(e => e.UrlServer))
                .ForMember(m => m.Username, opt => opt.MapFrom(e => e.UserName))
                .ForMember(m => m.FixtureModels, opt => opt.MapFrom(e => e.Fixtures))
                .ForMember(m => m.SpectacleModels, opt => opt.MapFrom(e => e.Spectacles))
                .ReverseMap()
                .ForMember(e => e.UrlServer, opt => opt.MapFrom(m => m.Url))
                .ForMember(e => e.UserName, opt => opt.MapFrom(m => m.Username))
                .ForMember(e => e.Fixtures, opt => opt.MapFrom(m => m.FixtureModels))
                .ForMember(e => e.Spectacles, opt => opt.MapFrom(m => m.SpectacleModels));

            // Model <-> DTO
            CreateMap<UserModel, UserDto>()
                .ForMember(d => d.UserName, opt => opt.MapFrom(m => m.Username))
                .ForMember(d => d.Url, opt => opt.MapFrom(m => m.Url))
                .ForMember(d => d.ElementDtos, opt => opt.MapFrom(m => m.FixtureModels))
                // Do not project password to DTO
                .ForMember(d => d.Email, opt => opt.MapFrom(m => m.Email))
                .ReverseMap()
                .ForMember(m => m.Username, opt => opt.MapFrom(d => d.UserName))
                .ForMember(m => m.FixtureModels, opt => opt.MapFrom(d => d.ElementDtos))
                // DTO doesn't carry password; do not overwrite Model.Password when mapping back
                .ForMember(m => m.Password, opt => opt.Condition((_, _, _) => false));

            // Entity <-> DTO via Model
            CreateMap<UserEntity, UserDto>()
                .ConvertUsing((s, _, ctx) => ctx.Mapper.Map<UserDto>(ctx.Mapper.Map<UserModel>(s)));
            CreateMap<UserDto, UserEntity>()
                .ConvertUsing((d, _, ctx) => ctx.Mapper.Map<UserEntity>(ctx.Mapper.Map<UserModel>(d)));
        }
        #endregion
    }
}