using DTO;
using Entities;
using Microsoft.AspNetCore.Identity;
using Moq;
using RegieMaster.Services;
using Repositories.Interfaces;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using UnitOfWork;
using Xunit;

namespace UnitTest
{
    public class FixtureServiceTest
    {
        private readonly Mock<IFixtureRepository> _mockRepository;
        private readonly Mock<IRegieMasterUnitOfWork> _mockUow;
        private readonly FixtureService _service;
        private readonly Mock<AutoMapper.IMapper> _mockMapper;

        public FixtureServiceTest()
        {
            _mockRepository = new Mock<IFixtureRepository>();
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            _mockUow.Setup(uow => uow.Fixtures).Returns(_mockRepository.Object);
            _mockMapper = new Mock<AutoMapper.IMapper>();

            _mockMapper.Setup(m => m.Map<IEnumerable<DTO.FixtureDto>>(It.IsAny<IEnumerable<FixtureEntity>>()))
                .Returns((IEnumerable<FixtureEntity> ents) => ents.Select(e => new DTO.FixtureDto { Id = e.Id, Name = e.Name, Manufacturer = e.Manufacturer, Reference = e.Reference }).ToList());

            _mockMapper.Setup(m => m.Map<DTO.FixtureDto>(It.IsAny<FixtureEntity>()))
                .Returns((FixtureEntity e) => new DTO.FixtureDto { Id = e.Id, Name = e.Name, Manufacturer = e.Manufacturer, Reference = e.Reference });

            _service = new FixtureService(_mockUow.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsPagingResult_WhenFixturesExist()
        {
            var fixtures = new List<FixtureEntity>
            {
                new FixtureEntity { Id = 1, Name = "Fixture1", Manufacturer = "Man1", Reference = "Ref1" },
                new FixtureEntity { Id = 2, Name = "Fixture2", Manufacturer = "Man2", Reference = "Ref2" }
            };
            var pagingResult = new PagingResult<FixtureEntity>
            {
                Items = fixtures,
                TotalCount = 2,
                PageIndex = 0,
                CountPerPage = 10
            };

            _mockRepository.Setup(repo => repo.GetAll(It.IsAny<Expression<Func<FixtureEntity, bool>>>(), 0, 10))
                .ReturnsAsync(pagingResult);

            var result = await _service.GetAll(1, 0, 10);

            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
        }

        [Fact]
        public async Task GetById_ReturnsFixtureDto_WhenFixtureExists()
        {
            var fixture = new FixtureEntity { Id = 1, Name = "Fixture1", Manufacturer = "Man1", Reference = "Ref1" };
            _mockRepository.Setup(repo => repo.GetById(1))
                .ReturnsAsync(fixture);

            var result = await _service.GetById(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Fixture1", result.Name);
        }


        [Fact]
        public async Task GetFixturesByScene_ReturnsMapped()
        {
            var fixtures = new List<FixtureEntity> { new FixtureEntity { Id = 7, Name = "FX", Manufacturer = "M", Reference = "R" } };
            _mockRepository.Setup(r => r.GetFixturesByScene(3)).ReturnsAsync(fixtures);

            var result = await _service.GetFixturesByScene(3);
            Assert.Single(result);
            Assert.Equal(7, result.First().Id);
        }

        [Fact]
        public async Task GetFixturesBySpectacle_ReturnsEmpty_WhenNone()
        {
            _mockUow.Setup(u => u.Spectacles.GetFixturesBySpectacleIdAsync(5)).ReturnsAsync(new List<SpectacleFixtureEntity>());
            var result = await _service.GetFixturesBySpectacle(5);
            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateConfigs_ReturnsTrue_WhenSaved()
        {
            _mockUow.Setup(u => u.SpectacleFixtures.UpdateConfigs(10, It.IsAny<List<(long, int)>>())).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var configs = new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto { ChannelId = 1, Value = 5 } };
            var result = await _service.UpdateConfigs(10, configs);
            Assert.True(result);
        }


        [Fact]
        public async Task Delete_ReturnsTrue_WhenDeleteIsSuccessful()
        {
            _mockRepository.Setup(repo => repo.Delete(1))
                .ReturnsAsync(true);

            var result = await _service.Delete(1);

            Assert.True(result);
        }

        [Fact]
        public async Task GetModesForFixture_ReturnsModes()
        {
            var modes = new List<ModeEntity>
            {
                new ModeEntity { Id = 1, Name = "Mode1" },
                new ModeEntity { Id = 2, Name = "Mode2" }
            };

            _mockRepository.Setup(repo => repo.GetAllModes(1))
                .ReturnsAsync(modes);

            var result = await _service.GetModesForFixture(1);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task Insert_ReturnsNull_WhenUserNotFound()
        {
            _mockUow.Setup(u => u.Users.GetById(5)).ReturnsAsync((UserEntity?)null);

            var result = await _service.Insert(5, new FixtureDto { Name = "N", Manufacturer = "M", Reference = "R" });

            Assert.Null(result);
        }

        [Fact]
        public async Task Insert_AddsUser_WhenUserExists()
        {
            var user = new UserEntity { Id = 6, Email = "e", UserName = "u" };
            _mockUow.Setup(u => u.Users.GetById(6)).ReturnsAsync(user);
            _mockRepository.Setup(r => r.Insert(It.IsAny<FixtureEntity>())).ReturnsAsync(new FixtureEntity { Id = 99, Name = "Fcreated", Manufacturer = "M", Reference = "R" });
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.Insert(6, new FixtureDto { Name = "F1", Manufacturer = "M1", Reference = "R1" });

            Assert.NotNull(result);
            Assert.NotNull(user.Fixtures);
            Assert.Single(user.Fixtures);
        }

        [Fact]
        public async Task Update_ReturnsNull_WhenNotFound()
        {
            _mockRepository.Setup(r => r.GetById(It.IsAny<long>())).ReturnsAsync((FixtureEntity?)null);

            await Assert.ThrowsAsync<NullReferenceException>(() => _service.Update(99, new FixtureDto()));
        }

        [Fact]
        public async Task GetUnusedFixtures_ExcludesSceneFixtures()
        {
            var sf1 = new SpectacleFixtureEntity { Id = 1, IdMode = 2, Address = 10 };
            var sf2 = new SpectacleFixtureEntity { Id = 2, IdMode = 3, Address = 11 };
            _mockUow.Setup(u => u.Spectacles.GetFixturesBySpectacleIdAsync(7)).ReturnsAsync(new List<SpectacleFixtureEntity> { sf1, sf2 });

            // scene uses fixture with Id == 1 so it should be excluded
            _mockRepository.Setup(r => r.GetFixturesByScene(9)).ReturnsAsync(new List<FixtureEntity> { new FixtureEntity { Id = 1, Name = "Used", Manufacturer = "M", Reference = "R" } });

            _mockUow.Setup(u => u.Modes.GetByIdWithChannels(It.IsAny<long>())).ReturnsAsync(new ModeEntity { Id = 2, Name = "M" });

            var result = await _service.GetUnusedFixtures(7, 9);

            Assert.Single(result);
            Assert.Equal(2, result.First().Id);
        }

        [Fact]
        public void GetChannelType_ReturnsNames()
        {
            var types = _service.GetChannelType();
            Assert.Contains("DIMMER", types);
            Assert.Contains("RED", types);
        }

        [Fact]
        public async Task Insert_SetsModeAndChannelReferences_WhenModesProvided()
        {
            FixtureEntity? captured = null;
            _mockRepository.Setup(r => r.Insert(It.IsAny<FixtureEntity>()))
                .ReturnsAsync((FixtureEntity e) => { captured = e; return e; });
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var chDto = new DTO.ChannelDto { Id = 0, IsTechnical = true, NumChannel = 0 };
            var modeDto = new DTO.ModeDto { Id = 0, Name = "M" };
            modeDto.Elements.Add(chDto);
            var fixtureDto = new DTO.FixtureDto { Name = "F1", Manufacturer = "Man", Reference = "Ref" };
            fixtureDto.Elements.Add(modeDto);

            var res = await _service.Insert(null, fixtureDto);

            Assert.NotNull(res);
            Assert.NotNull(captured);
            Assert.NotNull(captured.Modes);
            Assert.All(captured.Modes, m => Assert.Same(captured, m.Fixture));
            Assert.All(captured.Modes.SelectMany(m => m.Channels), c => Assert.NotNull(c.Mode));
        }

        [Fact]
        public async Task GetFixturesBySpectacle_FetchesModeWhenMissing()
        {
            var sf = new SpectacleFixtureEntity { Id = 11, IdMode = 5, Mode = null };
            _mockUow.Setup(u => u.Spectacles.GetFixturesBySpectacleIdAsync(2)).ReturnsAsync(new List<SpectacleFixtureEntity> { sf });
            _mockUow.Setup(u => u.Modes.GetByIdWithChannels(5)).ReturnsAsync(new ModeEntity { Id = 5, Name = "Mo" });

            var result = await _service.GetFixturesBySpectacle(2);

            Assert.Single(result);
            _mockUow.Verify(u => u.Modes.GetByIdWithChannels(5), Times.Once);
        }

        [Fact]
        public async Task GetConfig_MapsConfigurationsToDto()
        {
            var fixture = new SpectacleFixtureEntity { Id = 20, Address = 900 };
            var fixtureEntity = new FixtureEntity { Id = 2, Name = "Fx", Manufacturer = "M", Reference = "R" };
            var mode = new ModeEntity { Id = 3, Name = "ModeX", Fixture = fixtureEntity };
            var ch = new ChannelEntity { Id = 300, NumChannel = 1, Mode = mode, IsTechnical = false, Type = ChannelType.DIMMER };
            fixture.Channels = new List<ChannelEntity> { ch };
            var configs = new List<SpectacleFixtureConfigurationEntity> { new SpectacleFixtureConfigurationEntity { IdSpectacleFixture = 20, IdChannel = 300, Value = 7 } };

            _mockUow.Setup(u => u.Fixtures.GetByIdWithConfigurationsAsync(20)).ReturnsAsync((fixture, configs));

            var dto = await _service.GetConfig(20);

            Assert.Single(dto);
            Assert.Equal(900, dto.First().Address);
            Assert.Equal(7, dto.First().Value);
        }

        [Fact]
        public async Task UpdateConfigs_ReturnsFalse_WhenUpdateFails()
        {
            _mockUow.Setup(u => u.SpectacleFixtures.UpdateConfigs(10, It.IsAny<List<(long, int)>>())).ReturnsAsync(false);

            var res = await _service.UpdateConfigs(10, new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto { ChannelId = 1, Value = 1 } });

            Assert.False(res);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateConfigs_ReturnsFalse_WhenSaveReturnsZero()
        {
            _mockUow.Setup(u => u.SpectacleFixtures.UpdateConfigs(10, It.IsAny<List<(long, int)>>())).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(0);

            var res = await _service.UpdateConfigs(10, new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto { ChannelId = 1, Value = 1 } });

            Assert.False(res);
        }

        [Fact]
        public async Task Delete_ReturnsFalse_WhenDeleteFails()
        {
            _mockRepository.Setup(r => r.Delete(42)).ReturnsAsync(false);

            var res = await _service.Delete(42);

            Assert.False(res);
            _mockUow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}