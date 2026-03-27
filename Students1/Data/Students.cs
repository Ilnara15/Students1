using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Students1.Data
{
    public partial class Students
    {
        public int IdStud { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronumic { get; set; }
        public int? IdLogPassStud { get; set; }
        public DateTime DateBirthday { get; set; }
        public int IdGroup { get; set; }
        public byte[] Photo { get; set; }

        public virtual Group IdGroupNavigation { get; set; }
        public virtual LoginPasswordStud IdLogPassStudNavigation { get; set; }
    }
}
