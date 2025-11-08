using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SequenceEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime DateLastModif { get; set; }

        public override string ToString()
        {
            return $"SequenceEntity [Id={Id}, Name={Name}, DateCreation={DateCreation}, DateLastModif={DateLastModif}]";
        }

        public ICollection<SceneSequenceEntity> Contenirs { get; set; } = new List<SceneSequenceEntity>();
    }

}

   
