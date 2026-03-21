using AutoMapper;
using DTO;
using Entities;
using Moq;
using RegieMaster.Services;
using Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnitOfWork;
using Xunit;

namespace UnitTest
{
    public class SpectacleServiceTest
    {
        private readonly Mock<IRegieMasterUnitOfWork> _mockUow;
        private readonly Mock<IMapper> _mockMapper;
        private readonly SpectacleService _service;

        public SpectacleServiceTest()
        {
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            _mockMapper = new Mock<IMapper>();

            _service = new SpectacleService(_mockUow.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsPagingResult_WhenSpectaclesExist()
        {
            var entities = new List<SpectacleEntity>
            {
                new SpectacleEntity { Id = 1, Name = "A" },
                new SpectacleEntity { Id = 2, Name = "B" }
            };

            _mockUow.Setup(u => u.Spectacles.GetAll(It.IsAny<System.Linq.Expressions.Expression<System.Func<SpectacleEntity, bool>>>(), 0, 10))
                .ReturnsAsync(new PagingResult<SpectacleEntity> { Items = entities, TotalCount = 2, PageIndex = 0, CountPerPage = 10 });

            _mockMapper.Setup(m => m.Map<IEnumerable<SpectacleDto>>(It.IsAny<IEnumerable<SpectacleEntity>>()))
                .Returns((IEnumerable<SpectacleEntity> s) => s.Select(e => new SpectacleDto { Id = e.Id, Name = e.Name }).ToList());

            var result = await _service.GetAll(99, 0, 10);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
        }

        [Fact]
        public async Task GetById_ReturnsDto_WhenExists()
        {
            var entity = new SpectacleEntity { Id = 5, Name = "Spec" };
            _mockUow.Setup(u => u.Spectacles.GetByIdAsync(5)).ReturnsAsync(entity);
            _mockMapper.Setup(m => m.Map<SpectacleDto>(entity)).Returns(new SpectacleDto { Id = 5, Name = "Spec" });

            var result = await _service.GetById(5);

            Assert.NotNull(result);
            Assert.Equal(5, result.Id);
        }

        [Fact]
        public async Task Insert_WithValidUserId_ReturnsDto()
        {
            var dto = new SpectacleDto { Name = "New" };
            var entity = new SpectacleEntity { Id = 11, Name = "New" };

            _mockMapper.Setup(m => m.Map<SpectacleEntity>(It.IsAny<SpectacleDto>())).Returns(entity);
            _mockUow.Setup(u => u.Users.GetById(7)).ReturnsAsync(new UserEntity { Id = 7 });
            _mockUow.Setup(u => u.Spectacles.Insert(It.IsAny<SpectacleEntity>())).ReturnsAsync(entity);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mockMapper.Setup(m => m.Map<SpectacleDto>(entity)).Returns(new SpectacleDto { Id = 11, Name = "New" });

            var result = await _service.Insert(7, dto);

            Assert.NotNull(result);
            Assert.Equal(11, result.Id);
        }

        [Fact]
        public async Task Insert_WithoutUserId_Succeeds_WhenNoAssociationNeeded()
        {
            var dto = new SpectacleDto { Name = "Solo" };
            var entity = new SpectacleEntity { Id = 20, Name = "Solo" };

            _mockMapper.Setup(m => m.Map<SpectacleEntity>(It.IsAny<SpectacleDto>())).Returns(entity);
            _mockUow.Setup(u => u.Spectacles.Insert(It.IsAny<SpectacleEntity>())).ReturnsAsync(entity);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mockMapper.Setup(m => m.Map<SpectacleDto>(entity)).Returns(new SpectacleDto { Id = 20, Name = "Solo" });

            var result = await _service.Insert(null, dto);

            Assert.NotNull(result);
            Assert.Equal(20, result.Id);
        }

        [Fact]
        public async Task Update_Existing_ReturnsDto()
        {
            var existing = new SpectacleEntity { Id = 2, Name = "Old" };
            _mockUow.Setup(u => u.Spectacles.GetByIdAsync(2)).ReturnsAsync(existing);
            _mockUow.Setup(u => u.Spectacles.Update(2, existing)).ReturnsAsync(existing);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mockMapper.Setup(m => m.Map<SpectacleDto>(existing)).Returns(new SpectacleDto { Id = 2, Name = "Old" });

            var result = await _service.Update(2, new SpectacleDto { Name = "Old" });

            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
        }

        [Fact]
        public async Task Delete_ReturnsTrue_WhenDeleted()
        {
            _mockUow.Setup(u => u.Spectacles.Delete(3)).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.Delete(3);

            Assert.True(result);
        }

        [Fact]
        public async Task GetCount_ReturnsTotal()
        {
            _mockUow.Setup(u => u.Spectacles.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SpectacleEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SpectacleEntity> { TotalCount = 9 });

            var result = await _service.GetCount(1);

            Assert.Equal(9, result);
        }

        [Fact]
        public async Task Insert_ReturnsNull_WhenUserNotFound()
        {
            var dto = new SpectacleDto { Name = "X" };
            _mockMapper.Setup(m => m.Map<SpectacleEntity>(It.IsAny<SpectacleDto>())).Returns(new SpectacleEntity { Id = 0, Name = "X" });
            _mockUow.Setup(u => u.Users.GetById(7)).ReturnsAsync((UserEntity?)null);

            var result = await _service.Insert(7, dto);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteSpectacleFixture_ReturnsTrue_WhenDeleted()
        {
            _mockUow.Setup(u => u.SpectacleFixtures.Delete(5)).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.DeleteSpectacleFixture(5);
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteSpectacleFixture_Throws_WhenNotDeleted()
        {
            _mockUow.Setup(u => u.SpectacleFixtures.Delete(6)).ReturnsAsync(false);

            await Assert.ThrowsAsync<ArgumentNullException>(() => _service.DeleteSpectacleFixture(6));
        }

        [Fact]
        public async Task InsertSpectacleFixture_Throws_WhenSpectacleOrModeMissing()
        {
            _mockUow.Setup(u => u.Spectacles.GetByIdWithRelations(1)).ReturnsAsync((SpectacleEntity?)null);
            _mockUow.Setup(u => u.Modes.GetByIdWithChannels(2)).ReturnsAsync((ModeEntity?)null);

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.InsertSpectacleFixture(1, 2, 10));
        }

        [Fact]
        public async Task UpdateSpectacleOrder_Throws_WhenSpectacleNotFound()
        {
            _mockUow.Setup(u => u.Spectacles.GetByIdWithRelations(9)).ReturnsAsync((SpectacleEntity?)null);
            _mockUow.Setup(u => u.Spectacles.GetById(9)).ReturnsAsync((SpectacleEntity?)null);

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.UpdateSpectacleOrder(9, new List<long> { 1 }));
        }

        [Fact]
        public async Task UpdateSpectacleOrder_Throws_WhenCountsMismatch()
        {
            var seq = new SequenceEntity { Id = 1, Name = "Seq1" };
            _mockUow.Setup(u => u.Sequences.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceEntity> { Items = new List<SequenceEntity> { seq }, TotalCount = 1 });
            _mockUow.Setup(u => u.Sequences.GetByIdAsync(1)).ReturnsAsync(new SequenceEntity { Id = 1, Name = "Seq1", SequenceSpectacles = new List<SequenceSpectacleEntity> { new SequenceSpectacleEntity { Id = 11, IdSpectacle = 99, IdSequence = 1 } } });

            await Assert.ThrowsAsync<NullReferenceException>(() => _service.UpdateSpectacleOrder(99, new List<long> { 1, 2 }));
        }
    }
}
