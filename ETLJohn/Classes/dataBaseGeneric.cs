using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETLJohn.Classes
{
    public class dataBaseGeneric
    {

        public string Server { get; set; }
        public string Database { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string IntegratedSecurity { get; set; }

        public dataBaseGeneric(string server, string database, string user, string password, string integrated)
        {
            Server = server;
            Database = database;
            User = user;
            Password = password;
            IntegratedSecurity = integrated;
        }

        public dataBaseGeneric()
        {
            
        }

    }
}
