using DTO;
using Entities;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using SQLitePCL;
using UnitOfWork;

namespace RegieMaster.Services
{
    public class SpectacleService : ISpectacleService
    {

        private readonly IRegieMasterUnitOfWork _unitOfWork;

        public SpectacleService(IRegieMasterUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagingResult<SpectacleDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await _unitOfWork.Spectacles.GetAll(
                s => s.Users!.Any(u => u.Id == id),
                index,
                count
            );

            return new PagingResult<SpectacleDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = entities.Items.Select(SpectacleMapper.ToDto)
            };
        }

        public async Task<SpectacleDto?> GetById(long id)
        {
            var entity = await _unitOfWork.Spectacles.GetByIdAsync(id);
            return entity == null ? null : SpectacleMapper.ToDto(entity);
        }

        public async Task<SpectacleDto?> Insert(long? id, SpectacleDto input)
        {
            var entity = SpectacleMapper.ToEntity(input);
            if (id.HasValue)
            {
                var user = await _unitOfWork.Users.GetById(id.Value);
                if (user == null)
                {
                    return null;
                }

                entity.Users ??= new List<UserEntity>();
                user.Spectacles ??= new List<SpectacleEntity>();

                entity.Users.Add(user);
                user.Spectacles.Add(entity);
            }

            await _unitOfWork.Spectacles.Insert(entity);
            await _unitOfWork.SaveChangesAsync();

            return SpectacleMapper.ToDto(entity);
        }

        public async Task<SpectacleDto?> Update(long id, SpectacleDto input)
        {
            input.Id = id;
            var entity = SpectacleMapper.ToEntity(input);

            await _unitOfWork.Spectacles.Update(id, entity);

            await _unitOfWork.SaveChangesAsync();

            return SpectacleMapper.ToDto(entity);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _unitOfWork.Spectacles.Delete(id);

            if (!result)
            {
                return false;
            }
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la suppression du spectacle.");
            }
            return true;
        }

        public async Task<SpectacleFixtureEntity> InsertSpectacleFixture(long idSpectacle, long idMode, int address)
        {
            var entity = new SpectacleFixtureEntity
            {
                IdSpectacle = idSpectacle,
                IdMode = idMode,
                Address = address
            };

            var spectacle = await _unitOfWork.Spectacles.GetByIdWithRelations(idSpectacle);
            var mode = await _unitOfWork.Modes.GetByIdWithChannels(idMode);
            if (spectacle == null || mode == null)
            {
                throw new InvalidDataException("Spectacle ou Mode introuvable.");
            }

            mode.SpectacleFixtures ??= new List<SpectacleFixtureEntity>();
            spectacle.SpectacleFixtures ??= new List<SpectacleFixtureEntity>();
            entity.Channels ??= new List<ChannelEntity>();

            mode.SpectacleFixtures.Add(entity);
            spectacle.SpectacleFixtures.Add(entity);
            entity.Mode = mode;
            entity.Spectacle = spectacle;

            if (mode.Channels != null && mode.Channels.Any())
            {
                foreach (var ch in mode.Channels)
                {
                    entity.Channels.Add(ch);

                    ch.SpectacleFixtures ??= new List<SpectacleFixtureEntity>();
                    if (!ch.SpectacleFixtures.Contains(entity))
                    {
                        ch.SpectacleFixtures.Add(entity);
                    }
                }
            }

            var result = await _unitOfWork.SpectacleFixtures.Insert(entity);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<bool> DeleteSpectacleFixture(long idSpectacleFixture)
        {
            var result = await _unitOfWork.SpectacleFixtures.Delete(idSpectacleFixture);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                throw new Exception("error suppr non detecter");
            }
            return result;
        }

        public async Task UpdateSpectacleOrder(long idSpectacle, List<long> orderedIds)
        {
            var spectacle = await _unitOfWork.Spectacles.GetById(idSpectacle);
            if (spectacle == null)
            {
                throw new InvalidDataException();
            }
            var sequences = spectacle.SequenceSpectacles;
            if (sequences.Count != orderedIds.Count || !orderedIds.All(id => sequences.Any(s => s.Id == id)))
            {
                throw new InvalidDataException();
            }
            for (int i = 0; i < orderedIds.Count; i++)
            {
                await _unitOfWork.Sequences.UpdateOrder(orderedIds[i], i);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<long> GetCount(long idUser)
        {
            var result = await _unitOfWork.Spectacles.Find(s => s.Users!.Any(u => u.Id == idUser), 0, int.MaxValue);
            return result.TotalCount;
        }
    }
}
