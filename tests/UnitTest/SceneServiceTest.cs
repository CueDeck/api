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

        public SceneServiceTest()
        {
            _mockRepository = new Mock<ISceneRepository>();
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            _mockUow.Setup(uow => uow.Scenes).Returns(_mockRepository.Object);
            _service = new SceneService(_mockUow.Object);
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
        public async Task Insert_ReturnsSceneDto_WhenSuccessful()
        {
            var dto = new SceneDto { Name = "NewScene" };
            var entity = new SceneEntity { Id = 1, Name = "NewScene" };

            _mockRepository.Setup(repo => repo.Insert(It.IsAny<SceneEntity>()))
                .ReturnsAsync(entity);

            var result = await _service.Insert(1, dto);

            Assert.NotNull(result);
            Assert.Equal("NewScene", result.Name);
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
        public async Task UpdateChannels_ReturnsTrue_WhenSuccessful()
        {
            var channels = new List<ChannelDto>
            {
                new ChannelDto { Id = 1, Value = 100 }
            };

            _mockRepository.Setup(repo => repo.UpdateChannels(1, It.IsAny<IEnumerable<ChannelEntity>>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateChannels(1, channels);

            Assert.True(result);
        }
    }
}
