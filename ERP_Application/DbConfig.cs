using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ERP_Application
{
    public static class DbConfig
    {
        private static string configFile = "db_config.txt";

        public static string Server { get; set; } = "localhost";
        public static string Port { get; set; } = "3306";
        public static string Database { get; set; } = "toko_db";
        public static string User { get; set; } = "root";
        public static string Password { get; set; } = "";

        public static string GetConnectionString()
        {
            return $"Server={Server};Port={Port};Database={Database};Uid={User};Pwd={Password};";
        }

        public static void Load()
        {
            if (!File.Exists(configFile)) return;
            string[] lines = File.ReadAllLines(configFile);
            if (lines.Length >= 5)
            {
                Server = lines[0];
                Port = lines[1];
                Database = lines[2];
                User = lines[3];
                Password = lines[4];
            }
        }

        public static void Save()
        {
            File.WriteAllLines(configFile, new[] { Server, Port, Database, User, Password });
        }
    }
}
