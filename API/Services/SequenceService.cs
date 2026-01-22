using DTO;
using Entities;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Repositories;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitOfWork;

namespace RegieMaster.Services
{
    public class SequenceService : ISequenceService
    {

        private readonly IRegieMasterUnitOfWork _unitOfWork;

        private readonly SequenceRepository _repo;

        public SequenceService(IRegieMasterUnitOfWork unitOfWork, SequenceRepository repo)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task<PagingResult<SequenceDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await _unitOfWork.Sequences.GetAll(
                s => s.SequenceSpectacles!.Any(ss => ss.IdSpectacle == id),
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

        public async Task<SequenceDto?> GetById(long id)
        {
            var entity = await _unitOfWork.Sequences.GetById(id);
            return entity == null ? null : SequenceMapper.ToDto(entity);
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
            //var updated = await _unitOfWork.Sequences.Update(id, entity);
            var updated = await _repo.UpdateAsync(id, entity.Name, entity.DateCreation, entity.DateLastModification);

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

        public async Task<long> AddSceneToSequence(long idSpectacle, long idSequence)
        {
            var spectacle = await _unitOfWork.Spectacles.GetById(idSpectacle);
            if (spectacle == null)
            {
                throw new InvalidDataException("Spectacle introuvable.");
            }

            var sequence = await _unitOfWork.Sequences.GetById(idSequence);
            if (sequence == null)
            {
                throw new InvalidDataException("Séquence introuvable.");
            }

            var newScene = await _unitOfWork.Scenes.AddAsync(
                idSpectacle,
                name: "Nouvelle scène",
                time: 60,
                fadeIn: 0,
                fadeOut: 0,
                intensity: 100,
                date: DateTime.UtcNow
            );

            newScene.SequenceScenes ??= new List<SequenceSceneEntity>();
            sequence.SequenceScenes ??= new List<SequenceSceneEntity>();
            spectacle.Scenes ??= new List<SceneEntity>();
            newScene.Spectacle = spectacle;
            spectacle.Scenes.Add(newScene);

            var classify = (sequence.SequenceScenes?.Count ?? 0);
            var seqScene = new SequenceSceneEntity
            {
                IdSequence = sequence.Id,
                IdScene = newScene.Id,
                Classify = classify,
                Sequence = sequence,
                Scene = newScene
            };

            sequence.SequenceScenes.Add(seqScene);
            newScene.SequenceScenes.Add(seqScene);

            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de l'ajout de la scène à la séquence.");
            }

            return newScene.Id;
        }


        public async Task<bool> RemoveSceneFromSequence(long idScene)
        {
            var sequences = await _unitOfWork.Sequences.Find(s => s.SequenceScenes!.Any(ss => ss.IdScene == idScene), 0, int.MaxValue);
            if (sequences.TotalCount == 0)
                return false;

            var removedAny = false;
            foreach (var seqSummary in sequences.Items)
            {
                var seqEntity = await _unitOfWork.Sequences.GetById(seqSummary.Id);
                if (seqEntity == null || seqEntity.SequenceScenes == null) continue;
                var toRemove = seqEntity.SequenceScenes.Where(ss => ss.IdScene == idScene).ToList();
                if (!toRemove.Any()) continue;
                foreach (var ss in toRemove)
                {
                    seqEntity.SequenceScenes.Remove(ss);
                }

                removedAny = true;
            }

            if (!removedAny)
                return false;
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la suppression de la liaison scène-séquence.");
            }
            return true;
        }

        public async Task UpdateSequenceOrder(long idSequence, List<long> orderedIds)
        {
            var sequence = await _unitOfWork.Sequences.GetById(idSequence);
            if (sequence == null)
            {
                throw new InvalidDataException("Séquence introuvable.");
            }
            sequence.SequenceScenes ??= new List<SequenceSceneEntity>();
            if (orderedIds.Count != sequence.SequenceScenes.Count ||
                !orderedIds.All(id => sequence.SequenceScenes.Any(ss => ss.Id == id)))
            {
                throw new InvalidDataException("Liste d'ids invalide pour le réordonnancement.");
            }
            for (int i = 0; i < orderedIds.Count; i++)
            {
                var seqScene = sequence.SequenceScenes.First(ss => ss.Id == orderedIds[i]);
                seqScene.Classify = i;
            }
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
            {
                throw new InvalidOperationException("Échec de la sauvegarde lors de la mise à jour de l'ordre des scènes.");
            }
        }
    }
}
