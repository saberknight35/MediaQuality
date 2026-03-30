using System;
using System.ComponentModel;

namespace MediaQualityApp.Models
{
    public class VideoFileInfo : INotifyPropertyChanged
    {
        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;
        public long TotalPixels { get; set; }
        public string Bitrate { get; set; } = string.Empty;
        public string FileSize { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Codec { get; set; } = string.Empty;
        public DateTime ModifiedDate { get; set; }
        public string FormattedModifiedDate => ModifiedDate.ToString("yyyy-MM-dd HH:mm");

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
