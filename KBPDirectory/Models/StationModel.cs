using System.ComponentModel.DataAnnotations;

namespace KBPDirectory.Models
{
    public class StationModel
    {
        public int StationId { get; set; }
        public int NetworkId { get; set; }
        public int CityId { get; set; }
        public string CallSign { get; set; }
        public string Type { get; set; }
        [Display(Name ="Frequency")]
        public string Freq { get; set; }
        public string Power { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string Region { get; set; }
        public string Phone { get; set; }
        public string Manager { get; set; }
        public bool LowPower { get; set; }
        public int nSourceType { get; set; }

    }
}
