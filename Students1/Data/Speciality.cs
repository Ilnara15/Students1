using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Students1.Data
{
    public partial class Speciality
    {
        public Speciality()
        {
            Group = new HashSet<Group>();
        }

        public int IdSpeciality { get; set; }
        public string NameSpeciality { get; set; }

        public virtual ICollection<Group> Group { get; set; }
    }
}
