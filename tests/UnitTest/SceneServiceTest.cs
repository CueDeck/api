using DTO;
using Entities;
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
    public class SceneServiceTest
    {
        private readonly Mock<ISceneRepository> _mockRepository;
        private readonly Mock<IRegieMasterUnitOfWork> _mockUow;
        private readonly SceneService _service;
        private readonly Mock<AutoMapper.IMapper> _mockMapper;

        public SceneServiceTest()
        {
            _mockRepository = new Mock<ISceneRepository>();
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            _mockUow.Setup(uow => uow.Scenes).Returns(_mockRepository.Object);
            _mockMapper = new Mock<AutoMapper.IMapper>();

            _mockMapper.Setup(m => m.Map<IEnumerable<DTO.SceneDto>>(It.IsAny<IEnumerable<SceneEntity>>()))
                .Returns((IEnumerable<SceneEntity> ents) => ents.Select(e => new DTO.SceneDto { Id = e.Id, Name = e.Name }).ToList());

            _mockMapper.Setup(m => m.Map<DTO.SceneDto>(It.IsAny<SceneEntity>()))
                .Returns((SceneEntity e) => new DTO.SceneDto { Id = e.Id, Name = e.Name });

            _service = new SceneService(_mockUow.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsPagingResult_WhenScenesExist()
        {
            var scenes = new List<SceneEntity>
            {
                new SceneEntity { Id = 1, Name = "Scene1" },
                new SceneEntity { Id = 2, Name = "Scene2" }
            };
            var pagingResult = new PagingResult<SceneEntity>
            {
                Items = scenes,
                TotalCount = 2,
                PageIndex = 0,
                CountPerPage = 10
            };

            _mockRepository.Setup(repo => repo.GetAll(It.IsAny<Expression<Func<SceneEntity, bool>>>(), 0, 10))
                .ReturnsAsync(pagingResult);

            var result = await _service.GetAll(1, 0, 10);

            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetById_ReturnsSceneDto_WhenSceneExists()
        {
            var scene = new SceneEntity { Id = 1, Name = "Scene1" };
            _mockRepository.Setup(repo => repo.GetById(1))
                .ReturnsAsync(scene);

            var result = await _service.GetById(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetBySequence_MapsItems()
        {
            var tuple = (IdSequenceScene: 1L, Scene: new SceneEntity { Id = 2, Name = "S" });
            _mockRepository.Setup(r => r.GetScenesBySequence(7, 0, 10))
                .ReturnsAsync(new PagingResult<(long IdSequenceScene, SceneEntity Scene)> { Items = new List<(long, SceneEntity)> { tuple }, TotalCount = 1 });
            _mockMapper.Setup(m => m.Map<SceneDto>(It.IsAny<SceneEntity>())).Returns(new SceneDto { Id = 2, Name = "S" });

            var result = await _service.GetBySequence(7, 0, 10);
            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
        }

        [Fact]
        public async Task GetDetail_ReturnsNull_WhenMissing()
        {
            _mockUow.Setup(u => u.Scenes.GetByIdWithConfigurationsAsync(100)).ReturnsAsync((null, new List<ConfigurationEntity>(), new List<ChannelEntity>()));
            var result = await _service.GetDetail(100);
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateChannels_DelegatesAndReturns()
        {
            _mockUow.Setup(u => u.Scenes.UpdateChannels(1, It.IsAny<IEnumerable<(long, int)>>())).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.UpdateChannels(1, new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto { ChannelId = 5, Value = 10 } });
            Assert.True(result);
        }

        [Fact]
        public async Task GetCountBySpectacle_ReturnsValue()
        {
            _mockRepository.Setup(r => r.GetCountBySpectacle(9)).ReturnsAsync(4);
            var result = await _service.GetCountBySpectacle(9);
            Assert.Equal(4, result);
        }


        [Fact]
        public async Task AddFixtureToScene_ReturnsTrue_WhenSuccessful()
        {
            _mockRepository.Setup(repo => repo.AddFixture(1, 2, 3))
                .ReturnsAsync(true);

            var result = await _service.AddFixtureToScene(1, 2, 3);

            Assert.True(result);
        }

        [Fact]
        public async Task RemoveFixtureFromScene_ReturnsTrue_WhenSuccessful()
        {
            _mockRepository.Setup(repo => repo.RemoveFixture(1, 2))
                .ReturnsAsync(true);

            var result = await _service.RemoveFixtureFromScene(1, 2);

            Assert.True(result);
        }

        [Fact]
        public async Task Insert_ReturnsNull_WhenSpectacleNotFound()
        {
            var dto = new SceneDto { Name = "S1", Date = DateTime.UtcNow };
            _mockMapper.Setup(m => m.Map<SceneEntity>(It.IsAny<SceneDto>())).Returns(new SceneEntity { Id = 0, Name = "S1", Date = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc) });
            _mockUow.Setup(u => u.Spectacles.GetById(7)).ReturnsAsync((SpectacleEntity?)null);

            var result = await _service.Insert(7, dto);

            Assert.Null(result);
        }

        [Fact]
        public async Task Insert_ReturnsNull_WhenSaveFails()
        {
            var dto = new SceneDto { Name = "S2", Date = DateTime.UtcNow };
            var entity = new SceneEntity { Id = 0, Name = "S2", Date = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc) };
            _mockMapper.Setup(m => m.Map<SceneEntity>(It.IsAny<SceneDto>())).Returns(entity);
            _mockUow.Setup(u => u.Scenes.Insert(It.IsAny<SceneEntity>())).ReturnsAsync(entity);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(0);

            var result = await _service.Insert(null, dto);

            Assert.Null(result);
        }

        [Fact]
        public async Task Update_ReturnsNull_WhenNotFound()
        {
            _mockRepository.Setup(r => r.GetById(123)).ReturnsAsync((SceneEntity?)null);

            var result = await _service.Update(123, new SceneDto());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetDetail_ReturnsDto_WhenPresent()
        {
            var scene = new SceneEntity { Id = 10, Name = "S10", SpectacleFixtures = new List<SpectacleFixtureEntity> { new SpectacleFixtureEntity { Id = 2, IdMode = 5, Address = 77 } } };
            var configs = new List<ConfigurationEntity> { new ConfigurationEntity { IdChannel = 1, Value = 9 } };
            var channels = new List<ChannelEntity> { new ChannelEntity { Id = 1, IdMode = 5, NumChannel = 3, Mode = new ModeEntity { Id = 5, Name = "M", Fixture = new FixtureEntity { Id = 55, Name = "F", Manufacturer = "M", Reference = "R" } } } };

            _mockUow.Setup(u => u.Scenes.GetByIdWithConfigurationsAsync(10)).ReturnsAsync((scene, configs, channels));
            _mockMapper.Setup(m => m.Map<SceneDto>(It.IsAny<SceneEntity>())).Returns(new SceneDto { Id = 10, Name = "S10" });

            var result = await _service.GetDetail(10);

            Assert.NotNull(result);
            Assert.Equal(10, result!.SceneId);
            Assert.Single(result.Channels);
        }

        [Fact]
        public async Task UpdateChannels_ReturnsFalse_WhenUpdateFails()
        {
            _mockUow.Setup(u => u.Scenes.UpdateChannels(1, It.IsAny<IEnumerable<(long, int)>>())).ReturnsAsync(false);

            var result = await _service.UpdateChannels(1, new List<ChannelUpdateConfigDto> { new ChannelUpdateConfigDto { ChannelId = 1, Value = 2 } });

            Assert.False(result);
        }

    }
}
