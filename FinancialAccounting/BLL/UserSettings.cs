
using FinancialAccounting.DAL;
using FinancialAccounting.Interfaces;

namespace FinancialAccounting.BLL
{
    public enum FileType
    { 
        XML,
        JSON,
        TXT
    }

    [Serializable]
    public class UserSettings
    {
        private FileType _fileType = FileType.JSON;
        private string _dataBasePath = "";
        public string DatabasePath 
        {
            get
            {
                return _dataBasePath;
            }
            set
            {
                FileType = GetFileType(value);
                _dataBasePath = value;
            }
        }
        public FileType FileType 
        {
            get
            {
                return _fileType;
            }
            set
            {
                _fileType = value;
            }
        }

        public UserSettings(string path)
        {
            DatabasePath = path;
            FileType = GetFileType(path);
        }
        public UserSettings()
        {
            
        }
        public string GetFullPath()
        { 
            return Application.StartupPath + DatabasePath;
        }
        private FileType GetFileType(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            return ext switch
            {
                ".xml" => FileType.XML,
                ".json" => FileType.JSON,
                ".txt" => FileType.TXT,
                _ => FileType.JSON,
            };
        }
        public IDataProvider GetDataProvider()
        {
            if (this.FileType == FileType.JSON)
            {
                return new JsonFormat(this.DatabasePath);
            }
            if (this.FileType == FileType.TXT)
            { 
                return new TxtFormat(this.DatabasePath);
            }
            else
            {
                return new XmlFormat(this.DatabasePath);
            }
        }
    }
}
