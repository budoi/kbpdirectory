using System.ComponentModel.DataAnnotations;

namespace KBPDirectory.Models
{
    public class NetworkModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Display(Name = "Address")]
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        [Display(Name = "Phone")]
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        [Display(Name = "Email")]
        public string Email1 { get; set; }
        public string Email2 { get; set; }

        [Display(Name = "Primary Representative")]
        public string RepresentativeName1 { get; set; }
        [Display(Name = "Alternate Representative")]
        public string RepresentativeName2 { get; set; }
        [Display(Name = "Designation")]
        public string RepresentativePosition1 { get; set; }
        [Display(Name = "Designation")]
        public string RepresentativePosition2 { get; set; }

        [Display(Name = "Membership Status")]
        public string MemStatus {  get; set; }
        [Display(Name = "Classification")]
        public string Class {  get; set; }
        public string President { get; set; }
        [Display(Name = "Vice President")]
        public string VicePresident { get; set; }
        public string Chairman { get; set; }

    }
}
