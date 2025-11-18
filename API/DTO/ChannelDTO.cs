using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DTO
{
    [Keyless]
    [NotMapped]
    public class ChannelDTO : IEquatable<ChannelDTO>
    {
        /// <summary>
        /// Gets or sets the channel number.
        /// </summary>
        public int NumChannel { get; set; }

        /// <summary>
        /// Gets or sets the value associated with the channel.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets the identifier of the associated fixture.
        /// </summary>
        public long FixtureId { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the channel is technical.
        /// </summary>
        public bool IsTechnical { get; set; }

        /// <summary>
        /// Gets or sets the type of the channel.
        /// </summary>
        public ChannelTypeDTO Type { get; set; }

        /// <summary>
        /// Constructor to initialize a ChannelDTO object.
        /// </summary>
        /// <param name="numChannel"></param>
        /// <param name="value"></param>
        /// <param name="fixtureId"></param>
        /// <param name="isTechnical"></param>
        /// <param name="type"></param>
        public ChannelDTO(int numChannel, int value, long fixtureId, bool isTechnical, ChannelTypeDTO type)
        {
            NumChannel = numChannel;
            Value = value;
            FixtureId = fixtureId;
            IsTechnical = isTechnical;
            Type = type;
        }

        /// <summary>
        /// Returns a string representation of the object, including the channel number, value, type, and technical
        /// status.
        /// </summary>
        /// <returns>A string that contains the channel number, value, type, and a flag indicating whether the object is
        /// technical.</returns>
        public override string ToString()
        {
            StringBuilder sb = new($"{NumChannel} : {Value} - {Type} ({IsTechnical})");

            return sb.ToString();
        }

        /// <summary>
        /// Determines whether the specified <see cref="ChannelDTO"/> is equal to the current instance.
        /// </summary>
        /// <param name="other">The <see cref="ChannelDTO"/> to compare with the current instance.</param>
        /// <returns><see langword="true"/> if the specified <see cref="ChannelDTO"/> is equal to the current instance;
        /// otherwise, <see langword="false"/>.</returns>
        public bool Equals(ChannelDTO? other) => other is not null &&
                   NumChannel == other.NumChannel &&
                   Value == other.Value &&
                   FixtureId == other.FixtureId &&
                   IsTechnical == other.IsTechnical &&
                   Type == other.Type;

        /// <summary>
        /// Determines whether the specified object is equal to the current instance.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance. Can be <see langword="null"/>.</param>
        /// <returns><see langword="true"/> if the specified object is of type <c>ChannelDTO</c> and is equal to the current
        /// instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if ((!obj.GetType().Equals(typeof(ChannelDTO)))) return false;
            return Equals(obj as ChannelDTO);
        }

        /// <summary>
        /// Returns a hash code for the current object.
        /// </summary>
        /// <remarks>The hash code is computed based on the values of the <see cref="NumChannel"/>, <see
        /// cref="Value"/>, <see cref="FixtureId"/>, <see cref="IsTechnical"/>, and <see cref="Type"/> properties. This
        /// ensures that objects with the same property values produce the same hash code.</remarks>
        /// <returns>A 32-bit signed integer hash code that represents the current object.</returns>
        public override int GetHashCode() => HashCode.Combine(NumChannel, Value, FixtureId, IsTechnical, Type);
    }
}
