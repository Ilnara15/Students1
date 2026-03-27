using System;

namespace Students1.DBModel
{
    internal class Students
    {
        public string Surname { get; internal set; }
        public string Name { get; internal set; }
        public string Patronumic { get; internal set; }
        public DateTime Date_Birthday { get; internal set; }
        public int ID_Group { get; internal set; }
        public int ID_Log_Pass_Stud { get; internal set; }
        public byte[] Photo { get; internal set; }
    }
}