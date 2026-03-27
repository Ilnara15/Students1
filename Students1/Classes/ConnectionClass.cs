using Students1.DBModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Students1.Classes
{
    public class ConnectionClass
    {
        public static StudentsEntities connect = new StudentsEntities();
    }
}
