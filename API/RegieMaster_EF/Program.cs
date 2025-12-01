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
    UserEntity user01 = new() { Id = 1, Email = "mail@gmail.com", UserName = "azerty", Password = "password", IsAdmin = true };

    uow.AddNewUser(user01, [], [], []);

    // Scene part : works
    SceneEntity sce01 = new() { Name = "s1", Duree = 40, FadeIN = 5, FadeOUT = 5, Intensity = 50, Date = DateTime.Now };
    SceneEntity sce02 = new() { Name = "s2", Duree = 60, FadeIN = 10, FadeOUT = 10, Intensity = 80, Date = DateTime.Now.AddMinutes(1) };
    SceneEntity sce03 = new() { Name = "s3", Duree = 30, FadeIN = 3, FadeOUT = 3, Intensity = 30, Date = DateTime.Now.AddMinutes(2) };
    SceneEntity sce04 = new() { Name = "s4", Duree = 90, FadeIN = 15, FadeOUT = 15, Intensity = 100, Date = DateTime.Now.AddMinutes(3) };
    SceneEntity sce05 = new() { Name = "s5", Duree = 20, FadeIN = 2, FadeOUT = 2, Intensity = 20, Date = DateTime.Now.AddMinutes(4) };

    uow.AddNewScene(sce01, [], [], [user01]);
    uow.AddNewScene(sce02, [], [], [user01]);
    uow.AddNewScene(sce03, [], [], [user01]);
    uow.AddNewScene(sce04, [], [], [user01]);
    uow.AddNewScene(sce05, [], [], [user01]);

    // SaveChange works
    var result = await uow.SaveChangesAsync();
    Console.WriteLine(result != -1 ? "Data seeded successfully." : "Data not seeded");


    var sceneRepo = uow.Repository<SceneEntity>();
    //SceneEntity? sc01 = await sceneRepo.GetById(1L);
    //Console.WriteLine(sc01 != null ? $"Scene found: Id={sce01.Id}" : "Scene not found");

    // SceneSequence Part
    // . . .

    // Sequence part 
    SequenceEntity seq01 = new() { Name = "Sequence 1", DateCreation = DateOnly.FromDateTime(DateTime.Now), DateLastModif = DateOnly.FromDateTime(DateTime.Now) };
    SequenceEntity seq02 = new() { Name = "Sequence 2", DateCreation = DateOnly.FromDateTime(DateTime.Now.AddMinutes(1)), DateLastModif = DateOnly.FromDateTime(DateTime.Now.AddMinutes(1)) };
    SequenceEntity seq03 = new() { Name = "Sequence 3", DateCreation = DateOnly.FromDateTime(DateTime.Now.AddMinutes(2)), DateLastModif = DateOnly.FromDateTime(DateTime.Now.AddMinutes(2)) };
    SequenceEntity seq04 = new() { Name = "Sequence 4", DateCreation = DateOnly.FromDateTime(DateTime.Now.AddMinutes(3)), DateLastModif = DateOnly.FromDateTime(DateTime.Now.AddMinutes(3)) };
    SequenceEntity seq05 = new() { Name = "Sequence 5", DateCreation = DateOnly.FromDateTime(DateTime.Now.AddMinutes(4)), DateLastModif = DateOnly.FromDateTime(DateTime.Now.AddMinutes(4)) };

    uow.AddNewSequence(seq01, [], [user01]);
    uow.AddNewSequence(seq02, [], [user01]);
    uow.AddNewSequence(seq03, [], [user01]);
    uow.AddNewSequence(seq04, [], [user01]);
    uow.AddNewSequence(seq05, [], [user01]);

    // SaveChange
    result = await uow.SaveChangesAsync();
    Console.WriteLine(result != -1 ? "Data seeded successfully." : "Data not seeded");

    // ---- Création séparée : Fixtures d'abord, puis Channels ----

    // Créer et sauver les fixtures (AddNewFixture effectue déjà un SaveChanges dans votre code)
    FixtureEntity fix01 = new() { Name = "Fixture 1", Manufacturer = "Manufacturer A", Reference = "RefA" };
    FixtureEntity fix02 = new() { Name = "Fixture 2", Manufacturer = "Manufacturer B", Reference = "RefB" };

    uow.AddNewFixture(fix01, [], [user01]);
    uow.AddNewFixture(fix02, [], [user01]);

    result = await uow.SaveChangesAsync();
    Console.WriteLine(result != -1 ? "Data seeded successfully." : "Data not seeded");
    var fix001 = await uow.Repository<FixtureEntity>().GetById(1L);
    var fix002 = await uow.Repository<FixtureEntity>().GetById(2L);
    ChannelEntity cha01 = new() { Fixture = fix001, Type = ChannelType.BLUE };
    ChannelEntity cha02 = new() { Fixture = fix001, Type = ChannelType.RED };
    ChannelEntity cha03 = new() { Fixture = fix001, Type = ChannelType.GREEN };
    ChannelEntity cha04 = new() { Fixture = fix002, Type = ChannelType.GREEN };
    ChannelEntity cha05 = new() { Fixture = fix002, Type = ChannelType.RED };

    uow.AddNewChannel(cha01);
    uow.AddNewChannel(cha02);
    uow.AddNewChannel(cha03);
    uow.AddNewChannel(cha04);
    uow.AddNewChannel(cha05);

    // SaveChange
    result = await uow.SaveChangesAsync();
    Console.WriteLine(result != -1 ? "Channels seeded successfully." : "Channels not seeded");

    // Faire FindAsync for composite key
    var channelRepo = uow.Repository<ChannelEntity>();
    ChannelEntity? ch01 = await channelRepo.GetById(fix01.Id, 1);
    Console.WriteLine(ch01 != null ? $"Channel found: FixtureId={ch01.FixtureId}, NumChannel={ch01.NumChannel}, Type={ch01.Type}" : "Channel not found");

    // Verification of users items : doesn't work
    var users = uow.Repository<UserEntity>();
    foreach (var user in users.GetItems(index: 0, count: 0).Items)
    {
        Console.WriteLine($"User: {user.UserName}, Email: {user.Email}, IsAdmin: {user.IsAdmin}");
    }


}
