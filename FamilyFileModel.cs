using System.ComponentModel;
using System.IO;

namespace FileRenamer
{
    public class FamilyFileModel : INotifyPropertyChanged
    {
        private bool _isSelected = true;
        public bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public string OriginalName { get; set; }
        public string OriginalPath { get; set; }
        public string Extension { get; set; }

        private string _newName;
        public string NewName
        {
            get { return _newName; }
            set { _newName = value; OnPropertyChanged(nameof(NewName)); }
        }

        private string _relativePath;
        public string RelativePath
        {
            get { return _relativePath; }
            set { _relativePath = value; OnPropertyChanged(nameof(RelativePath)); }
        }

        private string _status = "Pending";
        public string Status
        {
            get { return _status; }
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public string FullDirectory => Path.GetDirectoryName(OriginalPath);

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
