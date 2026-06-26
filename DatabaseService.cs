using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace CyberSecurityAwarenessBotGUI.Services
{
   public class DatabaseService
    {
        private string connectionString =
            "server=localhost;database=CyberBotDB;uid=root;pwd=@Thabang0229;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}

