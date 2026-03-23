using ContextLib;
using Repositories;
using Repositories.Interfaces;
using Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWork;

public class RegieMasterUnitOfWork : BaseUnitOfWork, IRegieMasterUnitOfWork
{
    [ExcludeFromCodeCoverage]
    public RegieMasterUnitOfWork(RegieMasterDbContext context)
        : base(context)
    {
    }

    private ISpectacleRepository? _spectacles;
    [ExcludeFromCodeCoverage]
    public ISpectacleRepository Spectacles
        => _spectacles ??= new SpectacleRepository(Context);

    private ISceneRepository? _scenes;
    [ExcludeFromCodeCoverage]
    public ISceneRepository Scenes
        => _scenes ??= new SceneRepository(Context);

    private ISequenceRepository? _sequences;
    [ExcludeFromCodeCoverage]
    public ISequenceRepository Sequences
        => _sequences ??= new SequenceRepository(Context);

    private IFixtureRepository? _fixtures;
    [ExcludeFromCodeCoverage]
    public IFixtureRepository Fixtures
        => _fixtures ??= new FixtureRepository(Context);

    private IModeRepository? _modes;
    [ExcludeFromCodeCoverage]
    public IModeRepository Modes
        => _modes ??= new ModeRepository(Context);

    private IChannelRepository? _channels;
    [ExcludeFromCodeCoverage]
    public IChannelRepository Channels
        => _channels ??= new ChannelRepository(Context);

    private ISpectacleFixtureRepository? _spectacleFixtures;
    [ExcludeFromCodeCoverage]
    public ISpectacleFixtureRepository SpectacleFixtures
        => _spectacleFixtures ??= new SpectacleFixtureRepository(Context);

    private IUserRepository? _users;
    [ExcludeFromCodeCoverage]
    public IUserRepository Users
        => _users ??= new UserRepository(Context);

    private ISequenceSceneRepository? _sequenceScenes;
    [ExcludeFromCodeCoverage]
    public ISequenceSceneRepository SequenceScenes
        => _sequenceScenes ??= new SequenceSceneRepository(Context);

    [ExcludeFromCodeCoverage]
    public override Task<int> SaveChangesAsync()
        => base.SaveChangesAsync();

    [ExcludeFromCodeCoverage]
    public override Task RejectChangesAsync()
        => base.RejectChangesAsync();
}

