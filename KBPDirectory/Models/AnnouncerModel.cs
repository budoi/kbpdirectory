using System.ComponentModel.DataAnnotations;

namespace KBPDirectory.Models
{
    public class AnnouncerModel
    {
        public int AnnouncerId { get; set; }
        [Display(Name = "ID #")]
        public string IdNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Status { get; set; }
        public int StationId { get; set; }
        public string Station {  get; set; }
        [Display(Name = "ID Expiration")]
        public DateTime ExpireDate { get; set; }
        public string Remarks { get; set; }
    }
}
