using Entities;
using Model;
using Model2Entity;

ChannelEntity channelEntity1 = new ChannelEntity
{
    FixtureId = 1,
    NumChannel = 101,
    Type = Entities.ChannelType.RED,
    IsTechnical = true
};

ChannelEntity channelEntity2 = new ChannelEntity
{
    FixtureId = 2,
    NumChannel = 102,
    Type = Entities.ChannelType.GREEN,
    IsTechnical = true
};

FixtureEntity fixtureEntity = new FixtureEntity
{
    Id = 1,
    Name = "Fixture1",
    Reference = "ModelX",
    Manufacturer = "BrandY",
    StartingAddress = 10,
    Channels = new List<ChannelEntity> { channelEntity1, channelEntity2 }
};

FixtureMapperModel2Entity fixtureMapper = new FixtureMapperModel2Entity();

FixtureModel fixtureModel = fixtureMapper.ToModel(fixtureEntity);

Console.WriteLine($"Fixture Model: Id={fixtureModel.Id}, Name={fixtureModel.Name}, Model={fixtureModel.Reference}, Brand={fixtureModel.Manufacturer}, AddressDep={fixtureModel.StartingAddress}");
Console.WriteLine($"Canaux: {fixtureModel.Channels.Count}");
foreach (var canal in fixtureModel.Channels)
{
    Console.WriteLine($"  Channel: NumChannel={canal.NumChannel}, Type={canal.Type}, IsTechnical={canal.IsTechnical}");
}

ChannelModel canalModel1 = new ChannelModel
{
    IdFixture = 3,
    NumChannel = 201,
    Type = Model.ChannelType.BLUE,
    IsTechnical = false
};

fixtureModel.Channels.Add(canalModel1);





FixtureEntity fixtureEntity2 = fixtureMapper.ToEntity(fixtureModel);

Console.WriteLine($"Fixture Model: Id={fixtureEntity2.Id}, Name={fixtureEntity2.Name}, Model={fixtureEntity2.Reference}, Brand={fixtureEntity2.Manufacturer}, AddressDep={fixtureEntity2.StartingAddress}");
Console.WriteLine($"Canaux: {fixtureEntity2.Channels.Count}");
foreach (var canal in fixtureEntity2.Channels)
{
    Console.WriteLine($"  Channel: NumChannel={canal.NumChannel}, Type={canal.Type}, IsTechnical={canal.IsTechnical}");
}