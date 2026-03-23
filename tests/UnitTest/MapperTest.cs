using DTO;
using Entities;
using Model;
using RegieMaster.Services.Mappers;
using Xunit;

namespace UnitTest
{
    public class MapperTest
    {
        // ChannelMapper
        [Fact] public void ChannelMapper_ToDto_Entity_ReturnsNull() => Assert.Null(ChannelMapper.ToDto((ChannelEntity)null!));
        [Fact] public void ChannelMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(ChannelMapper.ToEntity((ChannelDto)null!));
        [Fact] public void ChannelMapper_ToDto_Model_ReturnsNull() => Assert.Null(ChannelMapper.ToDto((ChannelModel)null!));
        [Fact] public void ChannelMapper_ToEntity_Model_ReturnsNull() => Assert.Null(ChannelMapper.ToEntity((ChannelModel)null!));
        [Fact] public void ChannelMapper_ToModel_Entity_ReturnsNull() => Assert.Null(ChannelMapper.ToModel((ChannelEntity)null!));
        [Fact] public void ChannelMapper_ToModel_Dto_ReturnsNull() => Assert.Null(ChannelMapper.ToModel((ChannelDto)null!));

        // FixtureMapper
        [Fact] public void FixtureMapper_ToDto_Entity_ReturnsNull() => Assert.Null(FixtureMapper.ToDto((FixtureEntity)null!));
        [Fact] public void FixtureMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(FixtureMapper.ToEntity((FixtureDto)null!));
        [Fact] public void FixtureMapper_ToDto_Model_ReturnsNull() => Assert.Null(FixtureMapper.ToDto((FixtureModel)null!));
        [Fact] public void FixtureMapper_ToEntity_Model_ReturnsNull() => Assert.Null(FixtureMapper.ToEntity((FixtureModel)null!));
        [Fact] public void FixtureMapper_ToModel_Entity_ReturnsNull() => Assert.Null(FixtureMapper.ToModel((FixtureEntity)null!));
        [Fact] public void FixtureMapper_ToModel_Dto_ReturnsNull() => Assert.Null(FixtureMapper.ToModel((FixtureDto)null!));

        // ModeMapper
        [Fact] public void ModeMapper_ToDto_Entity_ReturnsNull() => Assert.Null(ModeMapper.ToDto((ModeEntity)null!));
        [Fact] public void ModeMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(ModeMapper.ToEntity((ModeDto)null!));
        [Fact] public void ModeMapper_ToDto_Model_ReturnsNull() => Assert.Null(ModeMapper.ToDto((ModeModel)null!));
        [Fact] public void ModeMapper_ToEntity_Model_ReturnsNull() => Assert.Null(ModeMapper.ToEntity((ModeModel)null!));
        [Fact] public void ModeMapper_ToModel_Entity_ReturnsNull() => Assert.Null(ModeMapper.ToModel((ModeEntity)null!));
        [Fact] public void ModeMapper_ToModel_Dto_ReturnsNull() => Assert.Null(ModeMapper.ToModel((ModeDto)null!));

        // SceneMapper
        [Fact] public void SceneMapper_ToDto_Entity_ReturnsNull() => Assert.Null(SceneMapper.ToDto((SceneEntity)null!));
        [Fact] public void SceneMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(SceneMapper.ToEntity((SceneDto)null!));
        [Fact] public void SceneMapper_ToDto_Model_ReturnsNull() => Assert.Null(SceneMapper.ToDto((SceneModel)null!));
        [Fact] public void SceneMapper_ToEntity_Model_ReturnsNull() => Assert.Null(SceneMapper.ToEntity((SceneModel)null!));
        [Fact] public void SceneMapper_ToModel_Entity_ReturnsNull() => Assert.Null(SceneMapper.ToModel((SceneEntity)null!));
        [Fact] public void SceneMapper_ToModel_Dto_ReturnsNull() => Assert.Null(SceneMapper.ToModel((SceneDto)null!));

        // SequenceMapper
        [Fact] public void SequenceMapper_ToDto_Entity_ReturnsNull() => Assert.Null(SequenceMapper.ToDto((SequenceEntity)null!));
        [Fact] public void SequenceMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(SequenceMapper.ToEntity((SequenceDto)null!));
        [Fact] public void SequenceMapper_ToDto_Model_ReturnsNull() => Assert.Null(SequenceMapper.ToDto((SequenceModel)null!));
        [Fact] public void SequenceMapper_ToEntity_Model_ReturnsNull() => Assert.Null(SequenceMapper.ToEntity((SequenceModel)null!));
        [Fact] public void SequenceMapper_ToModel_Entity_ReturnsNull() => Assert.Null(SequenceMapper.ToModel((SequenceEntity)null!));
        [Fact] public void SequenceMapper_ToModel_Dto_ReturnsNull() => Assert.Null(SequenceMapper.ToModel((SequenceDto)null!));

        // SpectacleFixtureMapper
        [Fact] public void SpectacleFixtureMapper_ToModel_Entity_ReturnsNull() => Assert.Null(SpectacleFixtureMapper.ToModel((SpectacleFixtureEntity)null!));
        [Fact] public void SpectacleFixtureMapper_ToEntity_Model_ReturnsNull() => Assert.Null(SpectacleFixtureMapper.ToEntity((SpectacleFixtureModel)null!));
        [Fact] public void SpectacleFixtureMapper_ToDto_Model_ReturnsNull() => Assert.Null(SpectacleFixtureMapper.ToDto((SpectacleFixtureModel)null!));
        [Fact] public void SpectacleFixtureMapper_FromDto_Dto_ReturnsNull() => Assert.Null(SpectacleFixtureMapper.FromDto((FixtureDto)null!));

        // SpectacleMapper
        //[Fact] public void SpectacleMapper_ToDto_Entity_ReturnsNull() => Assert.Null(SpectacleMapper.ToDto((SpectacleEntity)null!));
        //[Fact] public void SpectacleMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(SpectacleMapper.ToEntity((SpectacleDto)null!));
        //[Fact] public void SpectacleMapper_ToDto_Model_ReturnsNull() => Assert.Null(SpectacleMapper.ToDto((SpectacleModel)null!));
        //[Fact] public void SpectacleMapper_ToEntity_Model_ReturnsNull() => Assert.Null(SpectacleMapper.ToEntity((SpectacleModel)null!));
        //[Fact] public void SpectacleMapper_ToModel_Entity_ReturnsNull() => Assert.Null(SpectacleMapper.ToModel((SpectacleEntity)null!));
        //[Fact] public void SpectacleMapper_ToModel_Dto_ReturnsNull() => Assert.Null(SpectacleMapper.ToModel((SpectacleDto)null!));

        // UserMapper
        [Fact] public void UserMapper_ToDto_Entity_ReturnsNull() => Assert.Null(UserMapper.ToDto((UserEntity)null!));
        [Fact] public void UserMapper_ToEntity_Dto_ReturnsNull() => Assert.Null(UserMapper.ToEntity((UserDto)null!));
        [Fact] public void UserMapper_ToDto_Model_ReturnsNull() => Assert.Null(UserMapper.ToDto((UserModel)null!));
        [Fact] public void UserMapper_ToEntity_Model_ReturnsNull() => Assert.Null(UserMapper.ToEntity((UserModel)null!));
        [Fact] public void UserMapper_ToModel_Entity_ReturnsNull() => Assert.Null(UserMapper.ToModel((UserEntity)null!));
        [Fact] public void UserMapper_ToModel_Dto_ReturnsNull() => Assert.Null(UserMapper.ToModel((UserDto)null!));
    }
}

