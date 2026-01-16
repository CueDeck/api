using ContextLib;
using Repositories;
using Repositories.Interfaces;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWork;

public class RegieMasterUnitOfWork : BaseUnitOfWork, IRegieMasterUnitOfWork
{
    public RegieMasterUnitOfWork(RegieMasterDbContext context)
        : base(context)
    {
    }

    private ISpectacleRepository? _spectacles;
    public ISpectacleRepository Spectacles
        => _spectacles ??= new SpectacleRepository(Context);

    private ISceneRepository? _scenes;
    public ISceneRepository Scenes
        => _scenes ??= new SceneRepository(Context);

    private ISequenceRepository? _sequences;
    public ISequenceRepository Sequences
        => _sequences ??= new SequenceRepository(Context);

    private IFixtureRepository? _fixtures;
    public IFixtureRepository Fixtures
        => _fixtures ??= new FixtureRepository(Context);

    private IModeRepository? _modes;
    public IModeRepository Modes
        => _modes ??= new ModeRepository(Context);

    private IChannelRepository? _channels;
    public IChannelRepository Channels
        => _channels ??= new ChannelRepository(Context);

    private ISpectacleFixtureRepository? _spectacleFixtures;
    public ISpectacleFixtureRepository SpectacleFixtures
        => _spectacleFixtures ??= new SpectacleFixtureRepository(Context);

    private IUserRepository? _users;
    public IUserRepository Users
        => _users ??= new UserRepository(Context);

            private ISequenceSceneRepository? _sequenceScenes;
    public ISequenceSceneRepository SequenceScenes
        => _sequenceScenes ??= new SequenceSceneRepository(Context);

    public override Task<int> SaveChangesAsync()
        => base.SaveChangesAsync();

    public override Task RejectChangesAsync()
        => base.RejectChangesAsync();
}

