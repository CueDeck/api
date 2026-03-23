using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace UnitTest
{
    public class UserMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var entity = new UserEntity
            {
                Id = 1,
                Email = "test@test.com",
                UserName = "TestUser",
                IsAdmin = true
            };

            var result = UserMapper.ToDto(entity);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("test@test.com", result.Email);
            Assert.Equal("TestUser", result.UserName);
            Assert.True(result.IsAdmin);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dto = new UserDto
            {
                Id = 1,
                Email = "test@test.com",
                UserName = "TestUser",
                IsAdmin = true
            };

            var result = UserMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("test@test.com", result.Email);
            Assert.Equal("TestUser", result.UserName);
            Assert.Equal("TEST@TEST.COM", result.NormalizedEmail);
        }

        [Fact]
        public void UserMapper_ToDto_ConvertsFixtures()
        {
            var model = new UserModel(1, "email", "username", "hash", true);
            var fixtureModel = new FixtureModel(2, "F", "M", "R");
            model.FixtureModels = new HashSet<FixtureModel> { fixtureModel };

            var dto = UserMapper.ToDto(model);

            Assert.Single(dto.ElementDtos);
            var fixtureDto = dto.ElementDtos.First() as FixtureDto;
            Assert.NotNull(fixtureDto);
            Assert.Equal("F", fixtureDto.Name);
        }
        
        [Fact]
        public void UserMapper_ToDto_NullEntity_ReturnsNull()
        {
            UserEntity entity = null!;
            var dto = UserMapper.ToDto(entity);
            Assert.Null(dto);
        }

        [Fact]
        public void UserMapper_ToEntity_NullDto_ReturnsNull()
        {
            UserDto dto = null!;
            var entity = UserMapper.ToEntity(dto);
            Assert.Null(entity);
        }

        [Fact]
        public void UserMapper_ToDto_Model_Null_ReturnsNull()
        {
            UserModel model = null!;
            var dto = UserMapper.ToDto(model);
            Assert.Null(dto);
        }

        [Fact]
        public void UserMapper_ToEntity_Model_Null_ReturnsNull()
        {
            UserModel model = null!;
            var entity = UserMapper.ToEntity(model);
            Assert.Null(entity);
        }

        [Fact]
        public void UserMapper_ToModel_FromEntity_MapsFixtures()
        {
            var fixtureEntity = new FixtureEntity
            {
                Id = 2,
                Name = "FixtureEnt",
                Manufacturer = "Man",
                Reference = "Ref"
            };

            var userEntity = new UserEntity
            {
                Id = 5,
                Email = "a@b.com",
                UserName = "user",
                PasswordHash = "h",
                IsAdmin = false,
                Fixtures = new List<FixtureEntity> { fixtureEntity }
            };

            var model = UserMapper.ToModel(userEntity);

            Assert.Single(model.FixtureModels);
            var fm = model.FixtureModels.First();
            Assert.Equal(2, fm.Id);
            Assert.Equal("FixtureEnt", fm.Name);
        }

        [Fact]
        public void UserMapper_ToModel_FromDto_MapsFixtures()
        {
            var dto = new UserDto
            {
                Id = 7,
                Email = "c@d.com",
                UserName = "dtoUser",
                IsAdmin = false
            };

            dto.ElementDtos.Add(new FixtureDto { Id = 3, Name = "FixtureDto", Manufacturer = "M", Reference = "R" });

            var model = UserMapper.ToModel(dto);

            Assert.Single(model.FixtureModels);
            var fm = model.FixtureModels.First();
            Assert.Equal(3, fm.Id);
            Assert.Equal("FixtureDto", fm.Name);
        }
    }
}
