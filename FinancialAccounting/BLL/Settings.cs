using FinancialAccounting.Interfaces;
using System.Xml.Serialization;

namespace FinancialAccounting.BLL
{
    public static class Settings
    {
        private const string _settingPath = "setting.xml";
        public static void SaveSetting(UserSettings FileDataBase)
        { 
            XmlSerializer serializer = new XmlSerializer(typeof(UserSettings));
            using (FileStream fs = new FileStream(_settingPath, FileMode.Create))
            {
                serializer.Serialize(fs, FileDataBase);
            }
        }
        public static UserSettings? LoadSetting()
        {
            if (!File.Exists(_settingPath))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(UserSettings));
            using (FileStream fs = new FileStream(_settingPath, FileMode.Open))
            {
                return serializer.Deserialize(fs) as UserSettings;
            }
        }
    }
}
