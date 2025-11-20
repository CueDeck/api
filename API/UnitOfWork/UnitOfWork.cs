using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace UnitOfWork
{
    public class UnitOfWork : IDisposable
    {
        public RegieMasterContext Context { get; set; }
        public Repository<FixtureEntity> FixtureRepository {
            get
            {
                if (fixtureRepository == null)
                {
                    fixtureRepository = new Repository<FixtureEntity>(Context);
                }
                return fixtureRepository;
            }
        }
        public Repository<ChannelEntity> ChannelRepository {
            get
            {
                if (channelRepository == null)
                {
                    channelRepository = new Repository<ChannelEntity>(Context);
                }
                return channelRepository;
            }
        }
        public Repository<SceneEntity> SceneRepository {
            get
            {
                if (sceneRepository == null)
                {
                    sceneRepository = new Repository<SceneEntity>(Context);
                }
                return sceneRepository;
            }
        }
        public Repository<SequenceEntity> SequenceRepository {
            get 
            {
                if (sequenceRepository == null)
                {
                    sequenceRepository = new Repository<SequenceEntity>(Context);
                }
                return sequenceRepository;
            }
        }
        public Repository<UserEntity> UserRepository {
            get 
            {
                if (userRepository == null)
                {
                    userRepository = new Repository<UserEntity>(Context);
                }
                return userRepository;
            }
        }
        public Repository<ConfigEntity> ConfigRepository {
            get 
            {
                if (configRepository == null)
                {
                    configRepository = new Repository<ConfigEntity>(Context);
                }
                return configRepository;
            }
        }


        private Repository<FixtureEntity>? fixtureRepository;
        private Repository<ChannelEntity>? channelRepository;
        private Repository<SceneEntity>? sceneRepository;
        private Repository<SequenceEntity>? sequenceRepository;
        private Repository<UserEntity>? userRepository;
        private Repository<ConfigEntity>? configRepository;
        private bool disposed = false;
        public UnitOfWork(RegieMasterContext context)
        {
            Context = context;
            Context.Database.EnsureCreated();
        }

        public UnitOfWork()
            : this(new RegieMasterContext())
        {
        }


        

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed && disposing)
            {
                Context.Dispose();
            }
            this.disposed = true;
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
