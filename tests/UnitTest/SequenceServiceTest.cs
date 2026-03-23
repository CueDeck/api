using AutoMapper;
using DTO;
using Entities;
using Moq;
using RegieMaster.Services;
using Repositories.Interfaces;
using Shared;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnitOfWork;
using Xunit;

namespace UnitTest
{
    public class SequenceServiceTest
    {
        private readonly Mock<IRegieMasterUnitOfWork> _mockUow;
        private readonly Mock<IMapper> _mockMapper;
        private readonly SequenceService _service;

        public SequenceServiceTest()
        {
            _mockUow = new Mock<IRegieMasterUnitOfWork>();
            _mockMapper = new Mock<IMapper>();

            _service = new SequenceService(_mockUow.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsPagingResult_WhenSequencesExist()
        {
            var seqs = new List<SequenceEntity>
            {
                new SequenceEntity { Id = 1, Name = "S1" },
                new SequenceEntity { Id = 2, Name = "S2" }
            };

            _mockUow.Setup(u => u.Sequences.GetAllAsync(99, 0, 10)).ReturnsAsync(seqs);
            _mockUow.Setup(u => u.Sequences.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceEntity> { TotalCount = 2 });

            _mockMapper.Setup(m => m.Map<IEnumerable<SequenceDto>>(It.IsAny<IEnumerable<SequenceEntity>>()))
                .Returns((IEnumerable<SequenceEntity> s) => s.Select(e => new SequenceDto { Id = e.Id, Name = e.Name }).ToList());

            var result = await _service.GetAll(99, 0, 10);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
        }

        [Fact]
        public async Task GetById_ReturnsDto_WhenExists()
        {
            var seq = new SequenceEntity { Id = 5, Name = "Seq" , SequenceScenes = new List<SequenceSceneEntity>() };
            var ss = new SequenceSceneEntity { Id = 10, IdScene = 20 };
            seq.SequenceScenes.Add(ss);

            _mockUow.Setup(u => u.Sequences.GetByIdAsync(5)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.Scenes.GetByIdAsync(20)).ReturnsAsync(new SceneEntity { Id = 20, Name = "Scene" });
            _mockMapper.Setup(m => m.Map<SequenceDto>(seq)).Returns(new SequenceDto { Id = 5, Name = "Seq" });

            var result = await _service.GetById(5);

            Assert.NotNull(result);
            Assert.Equal(5, result.Id);
        }

        [Fact]
        public async Task Insert_WithValidSpectacle_ReturnsDto()
        {
            var dto = new SequenceDto { Name = "New", CreationDate = System.DateTime.Now, LastModifiedDate = System.DateTime.Now };
            var spectacle = new SpectacleEntity { Id = 7, Name = "Spec" };
            var sequenceEntity = new SequenceEntity { Id = 11, Name = "New" };

            _mockUow.Setup(u => u.Spectacles.GetById(7)).ReturnsAsync(spectacle);
            _mockUow.Setup(u => u.Sequences.AddAsync(7, dto.Name, It.IsAny<System.DateOnly>(), It.IsAny<System.DateOnly>())).ReturnsAsync(sequenceEntity);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mockMapper.Setup(m => m.Map<SequenceDto>(sequenceEntity)).Returns(new SequenceDto { Id = 11, Name = "New" });

            var result = await _service.Insert(7, dto);

            Assert.NotNull(result);
            Assert.Equal(11, result.Id);
        }

        [Fact]
        public async Task Insert_WithoutId_Throws()
        {
            await Assert.ThrowsAsync<InvalidDataException>(() => _service.Insert(null, new SequenceDto()));
        }

        [Fact]
        public async Task Update_Existing_ReturnsDto()
        {
            var existing = new SequenceEntity { Id = 2, Name = "Old", DateCreation = System.DateOnly.FromDateTime(System.DateTime.Now), DateLastModification = System.DateOnly.FromDateTime(System.DateTime.Now) };
            _mockUow.Setup(u => u.Sequences.GetByIdAsync(2)).ReturnsAsync(existing);
            _mockUow.Setup(u => u.Sequences.UpdateAsync(2, existing.Name, existing.DateCreation, existing.DateLastModification)).ReturnsAsync(existing);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
            _mockMapper.Setup(m => m.Map<SequenceDto>(existing)).Returns(new SequenceDto { Id = 2, Name = "Old" });

            var result = await _service.Update(2, new SequenceDto { Name = "Old" });

            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
        }

        [Fact]
        public async Task Delete_ReturnsTrue_WhenDeleted()
        {
            _mockUow.Setup(u => u.Sequences.Delete(3)).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.Delete(3);

            Assert.True(result);
        }

        [Fact]
        public async Task Delete_ReturnsFalse_WhenNotDeleted()
        {
            _mockUow.Setup(u => u.Sequences.Delete(3)).ReturnsAsync(false);

            var result = await _service.Delete(3);

            Assert.False(result);
        }

        [Fact]
        public async Task GetCount_ReturnsTotal()
        {
            _mockUow.Setup(u => u.Sequences.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceEntity> { TotalCount = 9 });

            var result = await _service.GetCount(1);

            Assert.Equal(9, result);
        }

        [Fact]
        public async Task RemoveSceneFromSequence_ReturnsTrue_WhenSuccessful()
        {
            _mockUow.Setup(u => u.SequenceScenes.RemoveSceneFromSequenceAsync(5)).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _service.RemoveSceneFromSequence(5);

            Assert.True(result);
        }

        [Fact]
        public async Task RemoveSceneFromSequence_ReturnsFalse_WhenNotRemoved()
        {
            _mockUow.Setup(u => u.SequenceScenes.RemoveSceneFromSequenceAsync(5)).ReturnsAsync(false);

            var result = await _service.RemoveSceneFromSequence(5);

            Assert.False(result);
        }

        [Fact]
        public async Task RemoveSceneFromSequence_SaveFails_Throws()
        {
            _mockUow.Setup(u => u.SequenceScenes.RemoveSceneFromSequenceAsync(5)).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(0);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RemoveSceneFromSequence(5));
            Assert.Contains("Backup failed when deleting the scene-sequence link", ex.Message);
        }

        [Fact]
        public async Task UpdateSequenceOrder_AllLinkIds_Succeeds()
        {
            var seq = new SequenceEntity { Id = 100, Name = "Seq100", SequenceScenes = new List<SequenceSceneEntity>() };
            var ss1 = new SequenceSceneEntity { Id = 1, IdScene = 10 };
            var ss2 = new SequenceSceneEntity { Id = 2, IdScene = 20 };
            seq.SequenceScenes.Add(ss1);
            seq.SequenceScenes.Add(ss2);

            _mockUow.Setup(u => u.Sequences.GetByIdAsync(100)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.SequenceScenes.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceSceneEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceSceneEntity> { Items = seq.SequenceScenes, TotalCount = 2 });
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            await _service.UpdateSequenceOrder(100, new List<long> { 2, 1 });

            Assert.Equal(0, seq.SequenceScenes.First(s => s.Id == 2).Classify);
            Assert.Equal(1, seq.SequenceScenes.First(s => s.Id == 1).Classify);
        }

        [Fact]
        public async Task Insert_SpectacleNotFound_Throws()
        {
            var dto = new SequenceDto { Name = "New", CreationDate = System.DateTime.Now, LastModifiedDate = System.DateTime.Now };
            _mockUow.Setup(u => u.Spectacles.GetById(7)).ReturnsAsync((SpectacleEntity?)null);

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.Insert(7, dto));
        }

        [Fact]
        public async Task AddSceneToSequence_SceneNotFound_Throws()
        {
            _mockUow.Setup(u => u.Scenes.GetById(20)).ReturnsAsync((SceneEntity?)null);

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.AddSceneToSequence(1, 20));
        }

        [Fact]
        public async Task AddSceneToSequence_SequenceNotFound_Throws()
        {
            var scene = new SceneEntity { Id = 20, Name = "Scene20" };
            _mockUow.Setup(u => u.Scenes.GetById(20)).ReturnsAsync(scene);
            _mockUow.Setup(u => u.Sequences.GetById(1)).ReturnsAsync((SequenceEntity?)null);

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.AddSceneToSequence(1, 20));
        }

        [Fact]
        public async Task AddSceneToSequence_SaveFails_Throws()
        {
            var scene = new SceneEntity { Id = 20, Name = "Scene20" };
            var seq = new SequenceEntity { Id = 1, Name = "Seq1", SequenceScenes = new List<SequenceSceneEntity>() };
            _mockUow.Setup(u => u.Scenes.GetById(20)).ReturnsAsync(scene);
            _mockUow.Setup(u => u.Sequences.GetById(1)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(0);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddSceneToSequence(1, 20));
        }

        [Fact]
        public async Task UpdateSequenceOrder_CountsMismatch_Throws()
        {
            var seq = new SequenceEntity { Id = 200, Name = "Seq200", SequenceScenes = new List<SequenceSceneEntity> { new SequenceSceneEntity { Id = 1, IdScene = 10 } } };
            _mockUow.Setup(u => u.Sequences.GetByIdAsync(200)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.SequenceScenes.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceSceneEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceSceneEntity> { Items = seq.SequenceScenes, TotalCount = 1 });

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.UpdateSequenceOrder(200, new List<long> { 1, 2 }));
        }

        [Fact]
        public async Task UpdateSequenceOrder_MissingSceneIds_Throws()
        {
            var ss1 = new SequenceSceneEntity { Id = 1, IdScene = 10 };
            var ss2 = new SequenceSceneEntity { Id = 2, IdScene = 20 };
            var seq = new SequenceEntity { Id = 201, Name = "Seq201", SequenceScenes = new List<SequenceSceneEntity> { ss1, ss2 } };
            _mockUow.Setup(u => u.Sequences.GetByIdAsync(201)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.SequenceScenes.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceSceneEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceSceneEntity> { Items = seq.SequenceScenes, TotalCount = 2 });

            // orderedIds contains a scene id that does not exist
            await Assert.ThrowsAsync<InvalidDataException>(() => _service.UpdateSequenceOrder(201, new List<long> { 10, 999 }));
        }

        [Fact]
        public async Task UpdateSequenceOrder_NotEnoughOccurrences_Throws()
        {
            var ss1 = new SequenceSceneEntity { Id = 1, IdScene = 10 };
            var seq = new SequenceEntity { Id = 202, Name = "Seq202", SequenceScenes = new List<SequenceSceneEntity> { ss1 } };
            _mockUow.Setup(u => u.Sequences.GetByIdAsync(202)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.SequenceScenes.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceSceneEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceSceneEntity> { Items = seq.SequenceScenes, TotalCount = 1 });

            // orderedIds asks for two occurrences of the same scene id but only one exists
            await Assert.ThrowsAsync<InvalidDataException>(() => _service.UpdateSequenceOrder(202, new List<long> { 10, 10 }));
        }

        [Fact]
        public async Task UpdateSequenceOrder_SequenceNotFound_Throws()
        {
            _mockUow.Setup(u => u.Sequences.GetByIdAsync(999)).ReturnsAsync((SequenceEntity?)null);

            await Assert.ThrowsAsync<InvalidDataException>(() => _service.UpdateSequenceOrder(999, new List<long> { 1 }));
        }

        [Fact]
        public async Task UpdateSequenceOrder_SaveFails_Throws()
        {
            var seq = new SequenceEntity { Id = 300, Name = "Seq300", SequenceScenes = new List<SequenceSceneEntity>() };
            var ss1 = new SequenceSceneEntity { Id = 1, IdScene = 10 };
            var ss2 = new SequenceSceneEntity { Id = 2, IdScene = 20 };
            seq.SequenceScenes.Add(ss1);
            seq.SequenceScenes.Add(ss2);

            _mockUow.Setup(u => u.Sequences.GetByIdAsync(300)).ReturnsAsync(seq);
            _mockUow.Setup(u => u.SequenceScenes.Find(It.IsAny<System.Linq.Expressions.Expression<System.Func<SequenceSceneEntity, bool>>>(), 0, int.MaxValue))
                .ReturnsAsync(new PagingResult<SequenceSceneEntity> { Items = seq.SequenceScenes, TotalCount = 2 });
            // save fails
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(0);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateSequenceOrder(300, new List<long> { 2, 1 }));
            Assert.Contains("Échec de la sauvegarde lors de la mise à jour de l'ordre des scènes", ex.Message);
        }

        [Fact]
        public async Task Delete_SaveFails_Throws()
        {
            _mockUow.Setup(u => u.Sequences.Delete(9)).ReturnsAsync(true);
            _mockUow.Setup(u => u.SaveChangesAsync()).ReturnsAsync(0);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.Delete(9));
        }
    }
}
