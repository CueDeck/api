using Microsoft.EntityFrameworkCore;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContextLib
{
    public class RegieMasterContext : DbContext
    {
        public DbSet<UserEntity> UsersSet { get; set; }

        public DbSet<FixtureEntity> FixturesSet { get; set; }

        public DbSet<SpectacleEntity> SpectaclesSet { get; set; }

        public DbSet<ModeEntity> ModesSet { get; set; }

        public DbSet<SequenceEntity> SequencesSet { get; set; }

        public DbSet<SceneEntity> ScenesSet { get; set; }

        public DbSet<SpectacleFixtureEntity> SpectacleFixturesSet { get; set; }

        public DbSet<ChannelEntity> ChannelsSet { get; set; }

    }
}
