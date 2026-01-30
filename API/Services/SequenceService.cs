using DTO;
using Entities;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using UnitOfWork;

namespace RegieMaster.Services
{
    public class SequenceService : ISequenceService
    {

        private readonly IRegieMasterUnitOfWork _unitOfWork;

        public SequenceService(IRegieMasterUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagingResult<SequenceDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await _unitOfWork.Sequences.GetAll(
                s => s.SequenceSpectacles!.OrderBy(ss => ss.Place).Any(ss => ss.IdSpectacle == id), //TODO : check that sequenceSpectacles is not null
                index,
                count
            );

            return new PagingResult<SequenceDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = entities.Items.Select(SequenceMapper.ToDto)
            };
        }

        public async Task<SequenceDto?> GetById(long id) // TODO: verify if i cannot do it better
        {
            var entity = await _unitOfWork.Sequences.GetByIdAsync(id);
            if (entity == null)
                return null;
            foreach (var sc in entity.SequenceScenes)
            {
                sc.Scene = await _unitOfWork.Scenes.GetByIdAsync(sc.IdScene);
            }

            return SequenceMapper.ToDto(entity);
        }



        public async Task<SequenceDto?> Insert(long? id, SequenceDto dto)
        {
            var entity = SequenceMapper.ToEntity(dto);
            if (!id.HasValue)
            {
                throw new InvalidDataException("L'id ne peut pas etre null");
            }

            var spectacle = await _unitOfWork.Spectacles.GetById(id.Value);
            if (spectacle == null)
            {
                throw new InvalidDataException("L'id ne correspond a aucun spectacle");
            }

            var dateCreation = DateOnly.FromDateTime(dto.CreationDate);
            var dateLastModif = DateOnly.FromDateTime(dto.LastModifiedDate);
            var sequence = await _unitOfWork.Sequences.AddAsync(id.Value, dto.Name, dateCreation, dateLastModif);

            sequence.SequenceSpectacles ??= new List<SequenceSpectacleEntity>();
            spectacle.SequenceSpectacles ??= new List<SequenceSpectacleEntity>();

            var place = (spectacle.SequenceSpectacles?.Count ?? 0) + 1;

            var seqSpec = new SequenceSpectacleEntity
            {
                IdSequence = sequence.Id,
                IdSpectacle = spectacle.Id,
                Place = place,
                Sequence = sequence,
                Spectacle = spectacle
            };

            sequence.SequenceSpectacles.Add(seqSpec);
            spectacle.SequenceSpectacles!.Add(seqSpec);

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de l'insertion de la séquence.");
            }

            return SequenceMapper.ToDto(sequence);

        }

        public async Task<SequenceDto?> Update(long id, SequenceDto dto)
        {
            dto.Id = id;
            var entity = SequenceMapper.ToEntity(dto);
            var updated = await _unitOfWork.Sequences.UpdateAsync(id, entity.Name, entity.DateCreation, entity.DateLastModification);

            if (updated == null)
            {
                return null;
            }
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la mise à jour de la séquence.");
            }

            return SequenceMapper.ToDto(updated);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _unitOfWork.Sequences.Delete(id);

            if (!result)
            {
                return false;
            }
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la suppression de la séquence.");
            }

            return true;
        }

        public async Task<long> GetCount(long idSpectacle)
        {
            var result = await _unitOfWork.Sequences.Find(
                s => s.SequenceSpectacles!.Any(ss => ss.IdSpectacle == idSpectacle),
                0,
                int.MaxValue
            );
            return result.TotalCount;
        }

        public async Task<long> AddSceneToSequence(long idSequence, long idScene)
        {
            var scene = await _unitOfWork.Scenes.GetById(idScene)
                ?? throw new InvalidDataException("Scene not found.");

            var sequence = await _unitOfWork.Sequences.GetById(idSequence)
                ?? throw new InvalidDataException("Sequence not found.");

            sequence.SequenceScenes ??= new List<SequenceSceneEntity>();

            var classify = sequence.SequenceScenes.Count + 1;

            var sequenceScene = new SequenceSceneEntity
            {
                IdScene = idScene,
                IdSequence = idSequence,
                Scene = scene,
                Sequence = sequence,
                Classify = classify
            };

            sequence.SequenceScenes.Add(sequenceScene);

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                throw new InvalidOperationException("Failed to save data.");

            return sequenceScene.Id;
        }

        public async Task<bool> RemoveSceneFromSequence(long idScene)
        {
            var result = await _unitOfWork.SequenceScenes.RemoveSceneFromSequenceAsync(idScene);
            if (!result)
                return false;

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                throw new InvalidOperationException("Backup failed when deleting the scene-sequence link.");

            return true;
        }

        public async Task UpdateSequenceOrder(long idSequence, List<long> orderedIds)
        {
            var sequence = await _unitOfWork.Sequences.GetByIdAsync(idSequence);
            if (sequence == null)
            {
                throw new InvalidDataException("Séquence introuvable.");
            }

            // Charger explicitement les links SequenceScene pour cette séquence
            var seqScenesPage = await _unitOfWork.SequenceScenes.Find(ss => ss.IdSequence == idSequence, 0, int.MaxValue);
            var seqScenes = seqScenesPage.Items.ToList();

            // Assurer la propriété pour le reste de la méthode
            sequence.SequenceScenes = seqScenes;

            // Préparer les listes existantes pour diagnostic si besoin
            var existingLinkIds = sequence.SequenceScenes.Select(ss => ss.Id).ToList();
            var existingSceneIds = sequence.SequenceScenes.Select(ss => ss.IdScene).ToList();

            if (orderedIds.Count != sequence.SequenceScenes.Count)
            {
                var msg = $"Liste d'ids invalide pour le réordonnancement : counts mismatch. " +
                          $"orderedIds.Count={orderedIds.Count}, sequence.SceneLinks.Count={sequence.SequenceScenes.Count}. " +
                          $"orderedIds=[{string.Join(',', orderedIds)}], existingLinkIds=[{string.Join(',', existingLinkIds)}], existingSceneIds=[{string.Join(',', existingSceneIds)}].";
                throw new InvalidDataException(msg);
            }

            // Cas 1 : orderedIds contient les IDs de liaison SequenceScene.Id
            bool allAreLinkIds = orderedIds.All(id => existingLinkIds.Contains(id));
            if (allAreLinkIds)
            {
                for (int i = 0; i < orderedIds.Count; i++)
                {
                    var seqScene = sequence.SequenceScenes.First(ss => ss.Id == orderedIds[i]);
                    seqScene.Classify = i;
                }
            }
            else
            {
                // Cas 2 : orderedIds contient les Id de Scene (IdScene), possible répétition.
                var missingSceneIds = orderedIds.Where(id => !existingSceneIds.Contains(id)).Distinct().ToList();
                if (missingSceneIds.Any())
                {
                    var msg = $"Liste d'ids invalide pour le réordonnancement : certains sceneIds n'existent pas pour la séquence. " +
                              $"missingSceneIds=[{string.Join(',', missingSceneIds)}], orderedIds=[{string.Join(',', orderedIds)}], existingSceneIds=[{string.Join(',', existingSceneIds)}], existingLinkIds=[{string.Join(',', existingLinkIds)}].";
                    throw new InvalidDataException(msg);
                }

                var remaining = new List<SequenceSceneEntity>(sequence.SequenceScenes);

                for (int i = 0; i < orderedIds.Count; i++)
                {
                    var sceneId = orderedIds[i];
                    var match = remaining.FirstOrDefault(ss => ss.IdScene == sceneId);
                    if (match == null)
                    {
                        var msg = $"Liste d'ids invalide pour le réordonnancement : pas assez d'occurrences pour sceneId={sceneId}. " +
                                  $"orderedIds=[{string.Join(',', orderedIds)}], remainingSceneIds=[{string.Join(',', remaining.Select(r => r.IdScene))}].";
                        throw new InvalidDataException(msg);
                    }
                    match.Classify = i;
                    remaining.Remove(match);
                }
            }

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la mise à jour de l'ordre des scènes.");
            }
        }
    }
}
