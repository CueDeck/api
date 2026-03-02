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
            ConfigureFixtureMapping();
        }

        #region Channel Mapping
        private void ConfigureChannelMapping()
        {
            CreateMap<ChannelEntity, ChannelModel>()
                .ForMember(dest => dest.ModeModels, opt => opt.MapFrom(src => src.Mode))
                .ForMember(dest => dest.SceneModels, opt => opt.MapFrom(src => src.Scenes));
                //.ForMember(dest => dest., opt => opt.MapFrom(src => src.SpectacleFixtures));

            CreateMap<ChannelModel, ChannelDto>()
                .ForMember(dest => dest.ChannelType, opt => opt.MapFrom(src => src.Type.ToString()));
        }
        #endregion

        #region Mode Mapping
        private void ConfigureModeMapping()
        {
            CreateMap<ModeEntity, ModeModel>();
        }
        #endregion

        #region Fixture Mapping
        private void ConfigureFixtureMapping()
        {
            CreateMap<FixtureEntity, FixtureModel>()
                .ForMember(dest => dest.ModeModels, opt => opt.MapFrom(src => src.Modes));

            CreateMap<FixtureModel, FixtureDto>()
                .ForMember(dest => dest.Elements, opt => opt.MapFrom(src => src.ModeModels));
        }
        #endregion
    }
}
