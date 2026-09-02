using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rappel_projets_speciaux.Models
{
    public class Team
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Abbreviation { get; set; }
        public string Conference { get; set; }
        public string Division { get; set; }
        public List<Player> Players { get; set; } = new List<Player>();
    }
}
