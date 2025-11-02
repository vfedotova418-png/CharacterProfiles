using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharacterProfiles {
    public class Character {
        public string Name { get; set; }
        public string Age { get; set; }
        public string Pronouns { get; set; }
        public string Race { get; set; }
        public string Personality { get; set; }
        public string Facts { get; set; }

        public Character(string name, string age, string pronouns, string race, string personality, string fascts) {
            Name = name;
            Age = age;
            Pronouns = pronouns;
            Race = race;
            Personality = personality;
            Facts = fascts;
        }
    }

    public class Quote {
        public List<string> Quotes { get; set; }

        public Quote(List<string> quotes) {
            Quotes = quotes;
        }
    }
}