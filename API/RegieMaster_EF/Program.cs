// See https://aka.ms/new-console-template for more information
using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using UnitOfWork;
using Microsoft.Data.Sqlite;

var connection = new SqliteConnection("DataSource=:memory:");
connection.Open();

var options = new DbContextOptionsBuilder<RegieMasterContext>()
    .UseSqlite(connection)
    .Options;

using (var uow = new UnitOfWorkV2(options))
{
    UserEntity user01 = new UserEntity { Id = 1, Email = "mail@gmail.com", UserName = "azerty", Password = "password", IsAdmin = true };

    ChannelEntity cha01 = new() { FixtureId = 1, NumChannel = 1, Type = ChannelType.BLUE };
    ChannelEntity cha02 = new() { FixtureId = 1, NumChannel = 2, Type = ChannelType.RED };
    ChannelEntity cha03 = new() { FixtureId = 1, NumChannel = 3, Type = ChannelType.GREEN };
    ChannelEntity cha04 = new() { FixtureId = 2, NumChannel = 1, Type = ChannelType.GREEN };
    ChannelEntity cha05 = new() { FixtureId = 2, NumChannel = 2, Type = ChannelType.RED };

    //Faire FindAsync for composite key
    //var channelRepo = uow.Repository<ChannelEntity>();
    //ChannelEntity? ch01 = await channelRepo.GetById((1,1));
    //Console.WriteLine(ch01 != null ? $"Channel found: FixtureId={ch01.FixtureId}, NumChannel={ch01.NumChannel}, Type={ch01.Type}" : "Channel not found");

    FixtureEntity fix01 = new() { Id = 1, Name = "Fixture 1", Manufacturer = "Manufacturer A", Reference = "RefA" };
    FixtureEntity fix02 = new() { Id = 2, Name = "Fixture 2", Manufacturer = "Manufacturer B", Reference = "RefB" };

    uow.AddNewFixture(fix01, [ cha01, cha02, cha03 ], [ user01 ]);
    uow.AddNewFixture(fix02, [ cha04, cha05 ], [ user01 ]);
    uow.AddNewUser(user01, [], [ fix01, fix02 ], []);
    await uow.SaveChangesAsync();

    //A faire fonctionner ...
    Console.WriteLine("Data seeded successfully.");
    var users = uow.Repository<UserEntity>();
    foreach (var user in users.GetItems(index: 0, count: 0).Items)
    {
        Console.WriteLine($"User: {user.UserName}, Email: {user.Email}, IsAdmin: {user.IsAdmin}");
    }
}
