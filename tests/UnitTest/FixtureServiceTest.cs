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
    }
}