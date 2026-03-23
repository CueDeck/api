using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    [ExcludeFromCodeCoverage]
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ConfigureCommonMappings();
            ConfigureChannelMappings();
            ConfigureFixtureMappings();
            ConfigureModeMappings();
            ConfigureSpectacleFixtureMappings();
            ConfigureSceneMappings();
            ConfigureSequenceMappings();
            ConfigureSpectacleMappings();
            ConfigureUserMappings();
        }

        private void ConfigureCommonMappings()
        {
            CreateMap<DateTime, DateOnly>()
                .ConvertUsing(d => DateOnly.FromDateTime(d));
            
            CreateMap<DateOnly, DateTime>()
                .ConvertUsing(d => d.ToDateTime(TimeOnly.MinValue));
        }

        #region Fixture
        private void ConfigureFixtureMappings()
        {
            CreateMap<FixtureEntity, FixtureModel>()
            .ConstructUsing(src =>
                new FixtureModel(src.Id, src.Name, src.Manufacturer, src.Reference))
            .ForMember(d => d.ModeModels, o => o.MapFrom(s => s.Modes))
            .ForMember(d => d.UserModels, o => o.MapFrom(s => s.Users));

            CreateMap<FixtureModel, FixtureEntity>()
                .ForMember(d => d.Modes, o => o.MapFrom(s => s.ModeModels))
                .ForMember(d => d.Users, o => o.MapFrom(s => s.UserModels));

            CreateMap<FixtureModel, FixtureDto>()
                .ForMember(d => d.Address, o => o.Ignore())
                .AfterMap((src, dest, ctx) =>
                {
                    foreach (var mode in ctx.Mapper.Map<IEnumerable<ModeDto>>(src.ModeModels))
                        dest.Elements.Add(mode);
                });

            CreateMap<FixtureDto, FixtureModel>()
                .ConstructUsing(src =>
                    new FixtureModel(src.Id, src.Name, src.Manufacturer, src.Reference))
                .ForMember(d => d.ModeModels,
                    o => o.MapFrom(s => s.Elements.OfType<ModeDto>()));

            CreateMap<FixtureEntity, FixtureDto>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<FixtureDto>(ctx.Mapper.Map<FixtureModel>(src)));

            CreateMap<FixtureDto, FixtureEntity>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<FixtureEntity>(ctx.Mapper.Map<FixtureModel>(src)));

            CreateMap<FixtureDto, FixtureEntity>()
    .ConvertUsing((src, _, ctx) =>
        ctx.Mapper.Map<FixtureEntity>(
            ctx.Mapper.Map<FixtureModel>(src)));

            CreateMap<FixtureEntity, FixtureDto>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<FixtureDto>(
                        ctx.Mapper.Map<FixtureModel>(src)));
        }
        #endregion

        #region Mode
        private void ConfigureModeMappings()
        {
            CreateMap<ModeEntity, ModeModel>()
            .ConstructUsing(src =>
                new ModeModel(src.Id, src.Name, src.IdFixture))
            .ForMember(d => d.ChannelModels, o => o.MapFrom(s => s.Channels))
            .ForMember(d => d.FixtureModels,
                o => o.MapFrom(s => s.Fixture != null
                    ? new[] { s.Fixture }
                    : Array.Empty<FixtureEntity>()));

            CreateMap<ModeModel, ModeEntity>()
                .ForMember(d => d.Channels, o => o.MapFrom(s => s.ChannelModels));

            CreateMap<ModeModel, ModeDto>()
                .AfterMap((src, dest, ctx) =>
                {
                    foreach (var channel in ctx.Mapper.Map<IEnumerable<ChannelDto>>(src.ChannelModels))
                        dest.Elements.Add(channel);
                });

            CreateMap<ModeDto, ModeModel>()
                .ConstructUsing(src =>
                    new ModeModel(src.Id, src.Name, 0))
                .ForMember(d => d.ChannelModels,
                    o => o.MapFrom(s => s.Elements.OfType<ChannelDto>()));

            CreateMap<ModeEntity, ModeDto>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<ModeDto>(ctx.Mapper.Map<ModeModel>(src)));

            CreateMap<ModeDto, ModeEntity>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<ModeEntity>(ctx.Mapper.Map<ModeModel>(src)));
        }
        #endregion

        #region Channel
        private void ConfigureChannelMappings()
        {
            CreateMap<ChannelEntity, ChannelModel>()
            .ConstructUsing(src =>
                new ChannelModel(
                    src.Id,
                    src.Type,
                    src.IsTechnical,
                    src.NumChannel,
                    src.IdMode));

            CreateMap<ChannelModel, ChannelEntity>()
                .ForMember(d => d.NumChannel,
                    o => o.MapFrom(s => Math.Clamp(s.NumChannel, 0, 511)));

            CreateMap<ChannelModel, ChannelDto>()
                .ForMember(d => d.Value, o => o.MapFrom(s => s.NumChannel))
                .ForMember(d => d.ChannelType, o => o.MapFrom(s => s.Type.ToString()));

            CreateMap<ChannelDto, ChannelModel>()
                .ConstructUsing(src =>
                    new ChannelModel(
                        src.Id,
                        ParseChannelType(src.ChannelType),
                        src.IsTechnical,
                        src.Value,
                        0));

            CreateMap<ChannelEntity, ChannelDto>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<ChannelDto>(ctx.Mapper.Map<ChannelModel>(src)));

            CreateMap<ChannelDto, ChannelEntity>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<ChannelEntity>(ctx.Mapper.Map<ChannelModel>(src)));
        }

        private static Shared.ChannelType ParseChannelType(string? value)
        {
            return Enum.TryParse<Shared.ChannelType>(value, true, out var ct)
                ? ct
                : Shared.ChannelType.GENERIC;
        }
        #endregion

        #region Scene
        private void ConfigureSceneMappings()
        {
            CreateMap<SceneEntity, SceneModel>()
            .ConstructUsing(src =>
                new SceneModel(
                    src.Id,
                    src.Name,
                    src.Time,
                    src.FadeIn,
                    src.FadeOut,
                    src.Intensity,
                    DateOnly.FromDateTime(src.Date),
                    src.IdSpectacle))
            .ForMember(d => d.ChannelModels, o => o.MapFrom(s => s.Channels))
            .ForMember(d => d.SpectacleFixtureModels,
                o => o.MapFrom(s => s.SpectacleFixtures));

            CreateMap<SceneModel, SceneEntity>()
                .ForMember(d => d.Date,
                    o => o.MapFrom(s => s.Date.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.Channels, o => o.MapFrom(s => s.ChannelModels))
                .ForMember(d => d.SpectacleFixtures,
                    o => o.MapFrom(s => s.SpectacleFixtureModels))
                .ForMember(d => d.Spectacle, o => o.Ignore());

            CreateMap<SceneModel, SceneDto>()
                .ForMember(d => d.Date,
                    o => o.MapFrom(s => s.Date.ToDateTime(TimeOnly.MinValue)))
                .AfterMap((src, dest, ctx) =>
                {
                    foreach (var c in ctx.Mapper.Map<IEnumerable<ChannelDto>>(src.ChannelModels))
                        dest.Elements.Add(c);

                    foreach (var f in ctx.Mapper.Map<IEnumerable<FixtureDto>>(src.SpectacleFixtureModels))
                        dest.Elements.Add(f);
                });

            CreateMap<SceneDto, SceneModel>()
                .ConstructUsing(src =>
                    new SceneModel(
                        src.Id,
                        src.Name,
                        src.Time,
                        src.FadeIn,
                        src.FadeOut,
                        src.Intensity,
                        DateOnly.FromDateTime(src.Date),
                        0))
                .ForMember(d => d.ChannelModels,
                    o => o.MapFrom(s => s.Elements.OfType<ChannelDto>()))
                .ForMember(d => d.SpectacleFixtureModels,
                    o => o.MapFrom(s => s.Elements.OfType<FixtureDto>()));

            CreateMap<SceneDto, SceneEntity>()
    .ConvertUsing((src, _, ctx) =>
        ctx.Mapper.Map<SceneEntity>(
            ctx.Mapper.Map<SceneModel>(src)));

            CreateMap<SceneEntity, SceneDto>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<SceneDto>(
                        ctx.Mapper.Map<SceneModel>(src)));
        }
        #endregion

        #region Sequence
        private void ConfigureSequenceMappings()
        {
            CreateMap<SequenceEntity, SequenceModel>()
            .ConstructUsing(src =>
                new SequenceModel(
                    src.Id,
                    src.Name,
                    src.DateCreation,
                    src.DateLastModification,
                    src.SequenceSpectacles.FirstOrDefault()!.IdSpectacle))
            .ForMember(d => d.SceneModels,
                o => o.MapFrom(s => s.SequenceScenes.Select(ss => ss.Scene)));

            CreateMap<SequenceModel, SequenceEntity>()
                .ForMember(d => d.SequenceScenes,
                    o => o.MapFrom(s =>
                        s.SceneModels.Select((scene, index) =>
                            new SequenceSceneEntity
                            {
                                IdScene = scene.Id,
                                IdSequence = s.Id,
                                Classify = index
                            })));

            CreateMap<SequenceModel, SequenceDto>()
                .ForMember(d => d.CreationDate,
                    o => o.MapFrom(s => s.DateCreation.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.LastModifiedDate,
                    o => o.MapFrom(s => s.DateLastModification.ToDateTime(TimeOnly.MinValue)))
                .AfterMap((src, dest, ctx) =>
                {
                    foreach (var scene in ctx.Mapper.Map<IEnumerable<SceneDto>>(src.SceneModels))
                        dest.Elements.Add(scene);
                });

            CreateMap<SequenceDto, SequenceModel>()
                .ConstructUsing(src =>
                    new SequenceModel(
                        src.Id,
                        src.Name,
                        DateOnly.FromDateTime(src.CreationDate),
                        DateOnly.FromDateTime(src.LastModifiedDate),
                        0))
                .ForMember(d => d.SceneModels,
                    o => o.MapFrom(s => s.Elements.OfType<SceneDto>()));
            
            CreateMap<SequenceDto, SequenceEntity>()
    .ConvertUsing((src, _, ctx) =>
        ctx.Mapper.Map<SequenceEntity>(
            ctx.Mapper.Map<SequenceModel>(src)));

            CreateMap<SequenceEntity, SequenceDto>()
                .ConvertUsing((src, _, ctx) =>
                    ctx.Mapper.Map<SequenceDto>(
                        ctx.Mapper.Map<SequenceModel>(src)));
        }
        #endregion

        #region Spectacle
        private void ConfigureSpectacleMappings()
        {
            CreateMap<SpectacleEntity, SpectacleModel>()
            .ConstructUsing(src => new SpectacleModel(src.Id, src.Name))
            .ForMember(d => d.SceneModels, o => o.MapFrom(s => s.Scenes))
            .ForMember(d => d.SequenceModels,
                o => o.MapFrom(s => s.SequenceSpectacles.Select(ss => ss.Sequence)))
            .ForMember(d => d.SpectacleFixtureModels,
                o => o.MapFrom(s => s.SpectacleFixtures))
            .ForMember(d => d.UserModels, o => o.MapFrom(s => s.Users));

            CreateMap<SpectacleModel, SpectacleEntity>()
                .ForMember(d => d.Scenes, o => o.MapFrom(s => s.SceneModels))
                .ForMember(d => d.SpectacleFixtures,
                    o => o.MapFrom(s => s.SpectacleFixtureModels))
                .ForMember(d => d.SequenceSpectacles,
                    o => o.MapFrom(s =>
                        s.SequenceModels.Select((seq, index) =>
                            new SequenceSpectacleEntity
                            {
                                IdSequence = seq.Id,
                                Place = index + 1
                            })));

            CreateMap<SpectacleModel, SpectacleDto>()
                .AfterMap((src, dest, ctx) =>
                {
                    foreach (var scene in ctx.Mapper.Map<IEnumerable<SceneDto>>(src.SceneModels))
                        dest.Elements.Add(scene);

                    foreach (var seq in ctx.Mapper.Map<IEnumerable<SequenceDto>>(src.SequenceModels))
                        dest.Elements.Add(seq);

                    foreach (var fix in ctx.Mapper.Map<IEnumerable<FixtureDto>>(src.SpectacleFixtureModels))
                        dest.Elements.Add(fix);
                });

            CreateMap<SpectacleDto, SpectacleModel>()
                .ConstructUsing(src => new SpectacleModel(src.Id, src.Name))
                .ForMember(d => d.SceneModels,
                    o => o.MapFrom(s => s.Elements.OfType<SceneDto>()))
                .ForMember(d => d.SequenceModels,
                    o => o.MapFrom(s => s.Elements.OfType<SequenceDto>()))
                .ForMember(d => d.SpectacleFixtureModels,
                    o => o.MapFrom(s => s.Elements.OfType<FixtureDto>()));

            CreateMap<SpectacleDto, SpectacleEntity>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<SpectacleEntity>(ctx.Mapper.Map<SpectacleModel>(src)));

            CreateMap<SpectacleEntity, SpectacleDto>()
                .ConvertUsing((src, _, ctx) => ctx.Mapper.Map<SpectacleDto>(ctx.Mapper.Map<SpectacleModel>(src)));
        }
        #endregion

        #region SpectacleFixture
        private void ConfigureSpectacleFixtureMappings()
        {
            CreateMap<SpectacleFixtureEntity, SpectacleFixtureModel>()
                .ConstructUsing(src =>
                    new SpectacleFixtureModel(src.Id, src.Address, src.IdSpectacle, src.IdMode))
                .ForMember(d => d.ModeModels,
                    o => o.MapFrom(s => s.Mode != null
                        ? new[] { s.Mode }
                        : Array.Empty<ModeEntity>()));

            CreateMap<SpectacleFixtureModel, SpectacleFixtureEntity>()
                .ForMember(d => d.IdMode,
                    o => o.MapFrom(s =>
                        s.IdMode != 0
                            ? s.IdMode
                            : s.ModeModels.FirstOrDefault()!.Id))
                .ForMember(d => d.Mode, o => o.Ignore())
                .ForMember(d => d.Spectacle, o => o.Ignore());

            CreateMap<SpectacleFixtureModel, FixtureDto>()
                .ForMember(d => d.Address, o => o.MapFrom(s => s.Address))
                .ForMember(d => d.Name,
                    o => o.MapFrom(s =>
                        s.ModeModels.FirstOrDefault()!.FixtureModels.FirstOrDefault()!.Name))
                .ForMember(d => d.Manufacturer,
                    o => o.MapFrom(s =>
                        s.ModeModels.FirstOrDefault()!.FixtureModels.FirstOrDefault()!.Manufacturer))
                .ForMember(d => d.Reference,
                    o => o.MapFrom(s =>
                        s.ModeModels.FirstOrDefault()!.FixtureModels.FirstOrDefault()!.Reference))
                .AfterMap((src, dest, ctx) =>
                {
                    var mode = src.ModeModels.FirstOrDefault();
                    if (mode != null)
                        dest.Elements.Add(ctx.Mapper.Map<ModeDto>(mode));
                });

            CreateMap<FixtureDto, SpectacleFixtureModel>()
                .ConstructUsing(src =>
                    new SpectacleFixtureModel(src.Id, src.Address, 0, src.Id))
                .ForMember(d => d.ModeModels,
                    o => o.MapFrom(s => s.Elements.OfType<ModeDto>()));
        }
        #endregion


        #region User
        private void ConfigureUserMappings()
        {
            CreateMap<UserEntity, UserModel>()
            .ConstructUsing(src =>
                new UserModel(
                    src.Id,
                    src.Email!,
                    src.UserName!,
                    src.PasswordHash!,
                    src.IsAdmin,
                    src.UrlServer))
            .ForMember(d => d.FixtureModels, o => o.MapFrom(s => s.Fixtures));

            CreateMap<UserModel, UserEntity>()
                .ForMember(d => d.UrlServer, o => o.MapFrom(s => s.Url));

            CreateMap<UserModel, UserDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.Username))
                .ForMember(d => d.Url, o => o.MapFrom(s => s.Url))
                .ForMember(d => d.ElementDtos, o => o.MapFrom(s => s.FixtureModels));

            CreateMap<UserDto, UserModel>()
                .ConstructUsing(src =>
                    new UserModel(
                        src.Id,
                        src.Email,
                        src.UserName!,
                        string.Empty,
                        src.IsAdmin,
                        src.Url))
                .ForMember(d => d.FixtureModels,
                    o => o.MapFrom(s => s.ElementDtos.OfType<FixtureDto>()));
        }
        #endregion
    }
}