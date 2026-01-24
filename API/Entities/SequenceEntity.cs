namespace Entities
{
    // Primary Key: Id
    public class SequenceEntity
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        public DateOnly DateCreation { get; set; }

        public DateOnly DateLastModification { get; set; }

        // Navigation Properties

        public ICollection<SequenceSpectacleEntity> SequenceSpectacles { get; set; } = [];

        public ICollection<SequenceSceneEntity> SequenceScenes { get; set; } = [];
    }
}
