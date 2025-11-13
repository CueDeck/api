using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Entities
{
    public class UserEntity
    {
        public long Id { get; set; }

        public string Email { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool IsAdmin { get; set; }

        public ICollection<SceneEntity> Scenes { get; set; } = new List<SceneEntity>();

        public ICollection<FixtureEntity> Fixtures { get; set; } = new List<FixtureEntity>();

        public ICollection<SequenceEntity> Sequences { get; set; } = new List<SequenceEntity>(); 
    }
}
