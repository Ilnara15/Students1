using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Students1.Data
{
    public partial class Group
    {
        public Group()
        {
            Students = new HashSet<Students>();
        }

        public int IdGroup { get; set; }
        public string Number { get; set; }
        public int IdSpeciality { get; set; }

        public virtual Speciality IdSpecialityNavigation { get; set; }
        public virtual ICollection<Students> Students { get; set; }
    }
}
