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
            var entity = await _unitOfWork.Spectacles.GetById(id);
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
            var entity = SpectacleMapper.ToEntity(input);

            await _unitOfWork.Spectacles.Update(id, entity);

            await _unitOfWork.SaveChangesAsync();

            return SpectacleMapper.ToDto(entity);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _unitOfWork.Spectacles.Delete(id);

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

        public async Task<long> InsertSpectacleFixture(long idSpectacle, long idMode, int address)
        {
            var entity = new SpectacleFixtureEntity();
            entity.IdSpectacle = idSpectacle;
            entity.IdMode = idMode;
            entity.Address = address;

            var spectacle = await _unitOfWork.Spectacles.GetById(idSpectacle);
            var mode = await _unitOfWork.Modes.GetById(idMode);
            if (spectacle == null || mode == null)
            {
                throw new InvalidDataException();
            }
            mode.SpectacleFixtures.Add(entity);
            spectacle.SpectacleFixtures.Add(entity);
            entity.Mode = mode;
            entity.Spectacle = spectacle;
            var result = await _unitOfWork.SpectacleFixtures.Insert(entity);
            return result.Id;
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

        //public async Task<bool> updateSpectacleOrder(long idSpectacle, List<long> orderedIds)
        //{
        //    var spectacle = await _unitOfWork.Spectacles.GetById(idSpectacle);
        //    if (spectacle == null)
        //    {
        //        throw new InvalidDataException();
        //    }
        //    var sequences = spectacle.SequenceSpectacles;
        //    if (sequences.Count != orderedIds.Count || !orderedIds.All(id => sequences.Any(s => s.Id == id)))
        //    {
        //        throw new InvalidDataException();
        //    }
        //    for (int i = 0; i < orderedIds.Count; i++)
        //    {
        //        var sequence = sequences.First(f => f.Id == orderedIds[i]);
        //        sequence.Place = i;
        //        _unitOfWork.Sequences.Update(sequence.Id, sequence);
        //    }
        //    _unitOfWork.SaveChangesSync();
        //    return true;
        //}
    }
}
