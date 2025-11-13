using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SceneEntity
    {

        public long Id { get; set; }

        public string Name { get; set; }

        public int Duree { get; set; }

        public int FadeIN { get; set; }

        public int FadeOUT { get; set; }

        public int Intensity { get; set; }

        public DateTime Date {  get; set; }

        public ICollection<ConfigEntity> Configs { get; set; } = new List<ConfigEntity>();

        public ICollection<SceneSequenceEntity> Contenirs { get; set; } = new List<SceneSequenceEntity>();

        public ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
    }
}
