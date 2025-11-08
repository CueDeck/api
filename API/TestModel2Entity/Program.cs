using Entities;
using Model;
using Model2Entity;

ChannelEntity channelEntity = new ChannelEntity
{
    IdFixture = 1,
    NumChannel = 101,
    Type = Entities.ChannelType.Red,
    Technical = true
};

ChannelMapperModel2Entity mapper = new ChannelMapperModel2Entity();

ChannelModel channelModel = mapper.ToModel(channelEntity);

Console.WriteLine("Channel Model:");
Console.WriteLine($"Id: {channelModel.IdFixture}");
Console.WriteLine($"numCanal: {channelModel.numCanal}");
Console.WriteLine($"Type: {channelModel.Type}");
Console.WriteLine($"IsTechnical: {channelModel.IsTechnical}");

channelModel.numCanal = 202;

ChannelEntity convertedEntity = mapper.ToEntity(channelModel);
Console.WriteLine("\nConverted Channel Entity:");
Console.WriteLine($"IdFixture: {convertedEntity.IdFixture}");
Console.WriteLine($"NumChannel: {convertedEntity.NumChannel}");
Console.WriteLine($"Type: {convertedEntity.Type}");
Console.WriteLine($"Technical: {convertedEntity.Technical}");


Console.WriteLine("\n base Channel Entity:");
Console.WriteLine($"IdFixture: {channelEntity.IdFixture}");
Console.WriteLine($"NumChannel: {channelEntity.NumChannel}");
Console.WriteLine($"Type: {channelEntity.Type}");
Console.WriteLine($"Technical: {channelEntity.Technical}");
