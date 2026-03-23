using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FixtureModel
    {
        public long Id { get; private init; }

        public string Name { get; set; }

        public string Manufacturer { get; set; }

        public string Reference { get; set; }

        // HashSet
        public HashSet<UserModel> UserModels { get; set; } = new HashSet<UserModel>();

        public HashSet<ModeModel> ModeModels { get; set; } = new HashSet<ModeModel>();

        [ExcludeFromCodeCoverage]
        public FixtureModel(){}
        
        [ExcludeFromCodeCoverage]
        public FixtureModel(long id, string name, string manufacturer, string reference)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(manufacturer) || string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException("values cannot be null or whitespace");
            }

            Id = id;
            Name = name;
            Manufacturer = manufacturer;
            Reference = reference;
        }
    }
}
