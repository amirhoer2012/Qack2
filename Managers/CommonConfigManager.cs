using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Qack2.Managers;

namespace Qack2.Helpers
{
    internal class CommonConfigManager
    {
        private static CommonConfigManager instance;
        public static CommonConfigManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new CommonConfigManager();
                return instance;
            }
        }

        string filePath;
        public SqlConnectionStringBuilder ConnectionString { get; set; }
        public List<ConfigModel> OtherConfigs { get; private set; }

        public void ResetConfigs()
        {
            ConnectionString = null;
            OtherConfigs = null;
            filePath = null;
        }

        public void ReadAllConfigs(string filePath)
        {
            if (this.filePath == filePath)
                return;

            this.filePath = filePath;

            var result = new List<ConfigModel>();
            if (File.Exists(filePath) && filePath.EndsWith(AddressManager.CommonConfigFileName))
            {
                var allConfigs = XmlConfigReader.ReadConfig(filePath).ToList();
                ConnectionString = new SqlConnectionStringBuilder(allConfigs.Single(c => c.Key == "Main.ConnectionString").Value);
                OtherConfigs = allConfigs;
                OtherConfigs.Remove(OtherConfigs.Single(c => c.Key == "Main.ConnectionString"));
            }
        }

        public void SaveConfigs()
        {
            OtherConfigs.Add(new ConfigModel("Main.ConnectionString", ConnectionString.ToString()));
            XmlConfigReader.SaveConfig(filePath, OtherConfigs);
        }
    }
    internal class ConfigModel
    {
        public ConfigModel(string key, string value)
        {
            this.Key = key;
            this.Value = value;
        }
        public string Key { get; set; }
        public string Value { get; set; }
    }

}
