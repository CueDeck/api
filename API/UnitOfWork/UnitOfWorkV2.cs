using ContextLib;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWork
{
    public class UnitOfWorkV2 : BaseUnitOfWork
    {
        // En commentaire tant RegieMasterContext n'utilise pas encore les options dans son constructeur
        //public UnitOfWorkV2(DbContextOptions<RegieMasterContext> options)
        //    : base(new RegieMasterContext(options))
        //{
        //}

        public UnitOfWorkV2(RegieMasterContext context)
            : base(context)
        {
        }

        public UnitOfWorkV2()
            : base(new RegieMasterContext())
        {
        }
    }

    //ajouter d'autres méthodes spécifiques au UnitOfWorkV2 ici ex : AddNewFixture() etc...
}
