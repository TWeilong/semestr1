using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW.Новая_папка
{
    public class Card
    {
        public int Id { get; set; }
        public string? Number { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int? Cost { get; set; }
        public int? HP { get; set; }
        public int? Power { get; set; }
        public int? UpgradeHP { get; set; }
        public int? UpgradePower { get; set; }
        public string? Arena { get; set; }
        public string? Trait { get; set; }
        public string? Keyword { get; set; }
        public string? Rarity { get; set; }
        public string? SetName { get; set; }
        public string? SetCategory { get; set; }
        public string? Aspect { get; set; }
        public string? Artist { get; set; }
        public string? Subtitle { get; set; }
        public string? RulesText { get; set; }
        public bool IsVisible { get; set; }
        public bool HasStoredImage { get; set; }

    }
}
