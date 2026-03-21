using AutoMapper;
using DTO;
using Entities;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using SQLitePCL;
using UnitOfWork;

namespace RegieMaster.Services
{
    public class SpectacleService(IRegieMasterUnitOfWork unitOfWork, IMapper mapper) : ISpectacleService
    {
        public async Task<PagingResult<SpectacleDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await unitOfWork.Spectacles.GetAll(
                s => s.Users!.Any(u => u.Id == id),
                index,
                count
            );

            return new PagingResult<SpectacleDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = mapper.Map<IEnumerable<SpectacleDto>>(entities.Items)
            };
        }

        public async Task<SpectacleDto?> GetById(long id)
        {
            var entity = await unitOfWork.Spectacles.GetByIdAsync(id);
            return entity == null ? null : mapper.Map<SpectacleDto>(entity);
        }

        public async Task<SpectacleDto?> Insert(long? id, SpectacleDto input)
        {
            var entity = mapper.Map<SpectacleEntity>(input);
            if (id.HasValue)
            {
                var user = await unitOfWork.Users.GetById(id.Value);
                if (user == null)
                {
                    return null;
                }

                entity.Users ??= new List<UserEntity>();
                user.Spectacles ??= new List<SpectacleEntity>();

                entity.Users.Add(user);
                user.Spectacles.Add(entity);
            }

            await unitOfWork.Spectacles.Insert(entity);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<SpectacleDto>(entity);
        }

        public async Task<SpectacleDto?> Update(long id, SpectacleDto input)
        {
            input.Id = id;
            var entity = await unitOfWork.Spectacles.GetByIdAsync(id);
            if (entity == null) return null;

            mapper.Map(input, entity);

            await unitOfWork.Spectacles.Update(id, entity);

            await unitOfWork.SaveChangesAsync();

            return mapper.Map<SpectacleDto>(entity);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await unitOfWork.Spectacles.Delete(id);

            if (!result)
            {
                return false;
            }
            var saved = await unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la suppression du spectacle.");
            }
            return true;
        }

        public async Task<SpectacleFixtureEntity> InsertSpectacleFixture(long idSpectacle, long idMode, int address)
        {
            //var entity = new SpectacleFixtureEntity
            //{
            //    IdSpectacle = idSpectacle,
            //    IdMode = idMode,
            //    Address = address
            //};

            //var spectacle = await unitOfWork.Spectacles.GetByIdWithRelations(idSpectacle);
            //var mode = await unitOfWork.Modes.GetByIdWithChannels(idMode);
            //if (spectacle == null || mode == null)
            //{
            //    throw new InvalidDataException("Spectacle ou Mode introuvable.");
            //}

            //mode.SpectacleFixtures ??= new List<SpectacleFixtureEntity>();
            //spectacle.SpectacleFixtures ??= new List<SpectacleFixtureEntity>();
            //entity.Channels ??= new List<ChannelEntity>();

            //mode.SpectacleFixtures.Add(entity);
            //spectacle.SpectacleFixtures.Add(entity);
            //entity.Mode = mode;
            //entity.Spectacle = spectacle;

            //if (mode.Channels != null && mode.Channels.Any())
            //{
            //    foreach (var ch in mode.Channels)
            //    {
            //        entity.Channels.Add(ch);

            //        ch.SpectacleFixtures ??= [];
            //        if (!ch.SpectacleFixtures.Contains(entity))
            //        {
            //            ch.SpectacleFixtures.Add(entity);
            //        }
            //    }
            //}

            var result = await unitOfWork.SpectacleFixtures.AddFixtureToSpectacleAsync(idSpectacle, idMode, address);
            await unitOfWork.SaveChangesAsync();
            return result!;
        }

        public async Task<bool> DeleteSpectacleFixture(long idSpectacleFixture)
        {
            var result = await unitOfWork.SpectacleFixtures.Delete(idSpectacleFixture);
            if (result)
            {
                await unitOfWork.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentNullException("error suppr non detecter");
            }
            return result;
        }

        public async Task UpdateSpectacleOrder(long idSpectacle, List<long> orderedIds)
        {
            var spectacle = await unitOfWork.Spectacles.GetByIdWithRelations(idSpectacle)
                           ?? await unitOfWork.Spectacles.GetById(idSpectacle);

            if (spectacle == null)
                throw new InvalidDataException("Spectacle introuvable.");

            // Récupérer d'abord les sequences liées (IDs)
            var seqPage = await unitOfWork.Sequences.Find(
                s => s.SequenceSpectacles!.Any(ss => ss.IdSpectacle == idSpectacle),
                0,
                int.MaxValue
            );
            var sequenceEntities = seqPage.Items.ToList();

            // Forcer le chargement des liens SequenceSpectacle pour chaque sequence (via GetByIdAsync)
            var sequencesLinks = new List<SequenceSpectacleEntity>();
            foreach (var seq in sequenceEntities)
            {
                var fullSeq = await unitOfWork.Sequences.GetByIdAsync(seq.Id);
                if (fullSeq?.SequenceSpectacles != null)
                {
                    sequencesLinks.AddRange(fullSeq.SequenceSpectacles.Where(ss => ss.IdSpectacle == idSpectacle));
                }
            }

            if (sequencesLinks.Count != orderedIds.Count)
            {
                throw new InvalidDataException($"Liste d'ids invalide pour le réordonnancement : attendu {sequencesLinks.Count} ids, reçu {orderedIds.Count}.");
            }

            var existingLinkIds = sequencesLinks.Select(s => s.Id).ToList();
            var existingSequenceIds = sequencesLinks.Select(s => s.IdSequence).ToList();

            bool allAreLinkIds = orderedIds.All(id => existingLinkIds.Contains(id));
            bool allAreSequenceIds = orderedIds.All(id => existingSequenceIds.Contains(id));

            if (!allAreLinkIds && !allAreSequenceIds)
            {
                throw new InvalidDataException("Liste d'ids invalide : envoyez soit les ids de liaison (SequenceSpectacle.Id) soit les ids de sequence (Sequence.Id).");
            }

            var linkIds = new List<long>();
            if (allAreLinkIds)
            {
                linkIds = orderedIds.ToList();
            }
            else
            {
                foreach (var seqId in orderedIds)
                {
                    var link = sequencesLinks.FirstOrDefault(s => s.IdSequence == seqId);
                    if (link == null)
                        throw new InvalidDataException($"Sequence id {seqId} non liée au spectacle.");
                    linkIds.Add(link.Id);
                }
            }

            for (int i = 0; i < linkIds.Count; i++)
            {
                await unitOfWork.Sequences.UpdateOrder(linkIds[i], i);
            }

            await unitOfWork.SaveChangesAsync();
        }

        public async Task<long> GetCount(long idUser)
        {
            var result = await unitOfWork.Spectacles.Find(s => s.Users!.Any(u => u.Id == idUser), 0, int.MaxValue);
            return result.TotalCount;
        }
    }
}
