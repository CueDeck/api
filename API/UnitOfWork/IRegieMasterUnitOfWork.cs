using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWork
{
    public interface IRegieMasterUnitOfWork : IDisposable
    {
        ISpectacleRepository Spectacles { get; }
        ISceneRepository Scenes { get; }
        ISequenceRepository Sequences { get; }
        IFixtureRepository Fixtures { get; }
        IModeRepository Modes { get; }
        IChannelRepository Channels { get; }
        ISpectacleFixtureRepository SpectacleFixtures { get; }
                ISequenceSceneRepository SequenceScenes { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync();
        Task RejectChangesAsync();
    }
}