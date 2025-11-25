using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace UnitOfWork
{
    public class UnitOfWorkV2 : BaseUnitOfWork
    {
        public UnitOfWorkV2(DbContextOptions<RegieMasterContext> options)
            : base(new RegieMasterContext(options))
        {
        }

        public UnitOfWorkV2(RegieMasterContext context)
            : base(context)
        {
        }

        public UnitOfWorkV2()
            : base(new RegieMasterContext())
        {
        }

        public void AddNewChannel(ChannelEntity channel, params ConfigEntity[] configs)
        {
            Repository<ChannelEntity>().Insert(channel);

            foreach (var config in configs)
            {
                Repository<ConfigEntity>().Insert(config);
                channel.Configs.Add(config);
            }
        }

        public void AddNewFixture(FixtureEntity fixture, IEnumerable<ChannelEntity> channels, IEnumerable<UserEntity> users)
        {
            Repository<FixtureEntity>().Insert(fixture);

            foreach (var channel in channels)
            {
                Repository<ChannelEntity>().Insert(channel);
                fixture.Channels.Add(channel);
            }

            foreach (var user in users)
            {
                Repository<UserEntity>().Insert(user);
                fixture.Users.Add(user);
            }
        }

        public void AddNewScene(SceneEntity scene, IEnumerable<ConfigEntity> configs, IEnumerable<SceneSequenceEntity> sequences, IEnumerable<UserEntity> users)
        {
            Repository<SceneEntity>().Insert(scene);

            foreach (var config in configs)
            {
                Repository<ConfigEntity>().Insert(config);
                scene.Configs.Add(config);
            }

            foreach (var sequence in sequences)
            {
                Repository<SceneSequenceEntity>().Insert(sequence);
                scene.Contenirs.Add(sequence);
            }

            foreach (var user in users)
            {
                Repository<UserEntity>().Insert(user);
                scene.Users.Add(user);
            }
        }

        public void AddNewSequence(SequenceEntity sequence, IEnumerable<SceneSequenceEntity> scene, IEnumerable<UserEntity> users)
        {
            Repository<SequenceEntity>().Insert(sequence);

            foreach (var scen in scene)
            {
                Repository<SceneSequenceEntity>().Insert(scen);
                sequence.Contenirs.Add(scen);
            }

            foreach (var user in users)
            {
                Repository<UserEntity>().Insert(user);
                sequence.Users.Add(user);
            }
        }

        public void AddNewUser(UserEntity user, IEnumerable<SceneEntity> scenes, IEnumerable<FixtureEntity> fixtures, IEnumerable<SequenceEntity> sequences)
        {
            Repository<UserEntity>().Insert(user);

            foreach (var scene in scenes)
            {
                Repository<SceneEntity>().Insert(scene);
                user.Scenes.Add(scene);
            }

            foreach (var fixture in fixtures)
            {
                Repository<FixtureEntity>().Insert(fixture);
                user.Fixtures.Add(fixture);
            }

            foreach (var sequence in sequences)
            {
                Repository<SequenceEntity>().Insert(sequence);
                user.Sequences.Add(sequence);
            }
        }
    }
}
