using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public static class SequenceMapper
    {
        public static SequenceDto ToDto(SequenceEntity entity)
        {
            if (entity == null) return null!;
            return ToDto(ToModel(entity));
        }

        public static SequenceEntity ToEntity(SequenceDto dto)
        {
            if (dto == null) return null!;
            return ToEntity(ToModel(dto));
        }

        public static SequenceDto ToDto(SequenceModel model)
        {
            if (model == null) return null!;
            var dto = new SequenceDto
            {
                Id = model.Id,
                Name = model.Name,
                CreationDate = model.DateCreation.ToDateTime(TimeOnly.MinValue),
                LastModifiedDate = model.DateLastModification.ToDateTime(TimeOnly.MinValue)
            };

            if (model.SceneModels?.Count > 0)
            {
                foreach (var scene in model.SceneModels)
                {
                    dto.Elements.Add(SceneMapper.ToDto(scene));
                }
            }

            return dto;
        }

        public static SequenceEntity ToEntity(SequenceModel model)
        {
            if (model == null) return null!;
            return new SequenceEntity
            {
                Id = model.Id,
                Name = model.Name,
                DateCreation = model.DateCreation,
                DateLastModification = model.DateLastModification,
                SequenceScenes = (model.SceneModels ?? Enumerable.Empty<SceneModel>())
                    .Select((scene, index) => new SequenceSceneEntity
                    {
                        Id = 0,
                        IdScene = scene.Id,
                        IdSequence = model.Id,
                        Classify = index,
                        Scene = null!,
                        Sequence = null!
                    })
                    .ToList()
            };
        }

        public static SequenceModel ToModel(SequenceEntity entity)
        {
            if (entity == null) return null!;
            return new SequenceModel(
                entity.Id,
                entity.Name,
                entity.DateCreation,
                entity.DateLastModification,
                entity.SequenceSpectacles?.FirstOrDefault()?.IdSpectacle ?? 0)
            {
                SceneModels = entity.SequenceScenes?
                    .Where(ss => ss.Scene != null)
                    .Select(ss => SceneMapper.ToModel(ss.Scene))
                    .ToHashSet()
                    ?? new HashSet<SceneModel>()
            };
        }

        public static SequenceModel ToModel(SequenceDto dto, long idSpectacle = 0)
        {
            if (dto == null) return null!;
            return new SequenceModel(
                dto.Id,
                dto.Name,
                DateOnly.FromDateTime(dto.CreationDate),
                DateOnly.FromDateTime(dto.LastModifiedDate),
                idSpectacle)
            {
                SceneModels = dto.Elements?.OfType<SceneDto>()
                    .Select(scene => SceneMapper.ToModel(scene, idSpectacle))
                    .ToHashSet()
                    ?? new HashSet<SceneModel>()
            };
        }
    }
}
