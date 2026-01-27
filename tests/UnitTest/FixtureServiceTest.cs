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
    public class FixtureServiceTest
    {
        private readonly Mock<IFixtureRepository> _mockRepository;
        private readonly Mock<IRegieMasterUnitOfWork> _mockUow;
        private readonly FixtureService _service;

        public FixtureServiceTest()
        {
            _mockRepository = new Mock<IFixtureRepository>();
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            _mockUow.Setup(uow => uow.Fixtures).Returns(_mockRepository.Object);
            _service = new FixtureService(_mockUow.Object);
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

        //[Fact]
        //public async Task Insert_ReturnsFixtureDto_WhenInsertIsSuccessful()
        //{
        //    var dto = new FixtureDto { Name = "NewFixture", Manufacturer = "Man", Reference = "Ref" };
        //    var entity = new FixtureEntity { Id = 1, Name = "NewFixture", Manufacturer = "Man", Reference = "Ref" };

        //    _mockRepository.Setup(repo => repo.Insert(It.IsAny<FixtureEntity>()))
        //        .ReturnsAsync(entity); 

        //    // Act
        //    var result = await _service.Insert(1, dto);

        //    // Assert
        //    Assert.NotNull(result);
        //    Assert.Equal("NewFixture", result.Name);
        //}

        //[Fact]
        //public async Task Update_ReturnsFixtureDto_WhenUpdateIsSuccessful()
        //{
        //    // Arrange
        //    var dto = new FixtureDto { Id = 1, Name = "UpdatedFixture", Manufacturer = "Man", Reference = "Ref" };
        //    var entity = new FixtureEntity { Id = 1, Name = "UpdatedFixture", Manufacturer = "Man", Reference = "Ref" };

        //    _mockRepository.Setup(repo => repo.Update(1, It.IsAny<FixtureEntity>()))
        //        .ReturnsAsync(entity);

        //    // Act
        //    var result = await _service.Update(1, dto);

        //    // Assert
        //    Assert.NotNull(result);
        //    Assert.Equal("UpdatedFixture", result.Name);
        //}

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
            // Arrange
            var modes = new List<ModeEntity>
            {
                new ModeEntity { Id = 1, Name = "Mode1" },
                new ModeEntity { Id = 2, Name = "Mode2" }
            };

            _mockRepository.Setup(repo => repo.GetAllModes(1))
                .ReturnsAsync(modes);

            // Act
            var result = await _service.GetModesForFixture(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        //[Fact]
        //public async Task GetFixturesBySpectacle_ReturnsFixtures()
        //{
        //     // Arrange
        //    var fixtures = new List<FixtureEntity>
        //    {
        //        new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "Man1", Reference = "Ref1" }
        //    };

        //    _mockRepository.Setup(repo => repo.GetFixturesBySpectacle(1))
        //        .ReturnsAsync(fixtures);

        //    // Act
        //    var result = await _service.GetFixturesBySpectacle(1);

        //    // Assert
        //    Assert.Single(result);
        //}
    }
}
