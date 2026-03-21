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

    }
}
