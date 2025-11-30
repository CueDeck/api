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
            if (channel == null) throw new ArgumentNullException(nameof(channel));

            // Require a known Fixture id (we create channel separately from fixture)
            if (channel.Fixture != null && channel.Fixture.Id == 0)
            {
                throw new InvalidOperationException("La Fixture attachée n'a pas d'Id. Sauvegardez la Fixture (SaveChanges) ou créez-la via AddNewFixture avant d'ajouter ce Channel.");
            }

            if (channel.FixtureId == 0)
                throw new InvalidOperationException("Pour la clé composite (FixtureId + NumChannel), fournissez FixtureId non nul (la Fixture doit exister en base).");

            if (channel.NumChannel == default)
                throw new InvalidOperationException("NumChannel doit être défini pour la clé composite (FixtureId + NumChannel).");

            // Vérifier que la fixture existe en base (évite d'ajouter un channel avec FK cassée)
            var fixtureExists = Context.FixtureSet.Any(f => f.Id == channel.FixtureId);
            if (!fixtureExists)
                throw new InvalidOperationException($"La Fixture Id={channel.FixtureId} n'existe pas. Créez-la et appelez SaveChanges avant d'ajouter des Channels.");

            // Insérer le channel (le FK FixtureId est maintenant correct)
            Repository<ChannelEntity>().Insert(channel);

            // Propager les informations FK vers les configs associées et les attacher
            foreach (var config in configs)
            {
                config.FixtureId = channel.FixtureId;
                config.NumChannel = channel.NumChannel;
                config.Channel = channel;
                Repository<ConfigEntity>().Insert(config);
                channel.Configs.Add(config);
            }
        }

        public void AddNewFixture(FixtureEntity fixture, IEnumerable<ChannelEntity> channels, IEnumerable<UserEntity> users)
        {
            if (fixture == null) throw new ArgumentNullException(nameof(fixture));

            // Insert de la fixture puis Save pour obtenir l'Id si la BDD la génère
            Repository<FixtureEntity>().Insert(fixture);
            SaveChangesAsync().GetAwaiter().GetResult(); // nécessaire si la BDD génère Id

            foreach (var channel in channels)
            {
                if (channel == null) continue;

                // Assigner le FK FixtureId obtenu
                channel.FixtureId = fixture.Id;

                // NumChannel doit être fourni (clé composite)
                if (channel.NumChannel == default)
                    throw new InvalidOperationException("NumChannel doit être défini pour la clé composite (FixtureId + NumChannel).");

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
