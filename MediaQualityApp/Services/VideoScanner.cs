using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MediaQualityApp.Services
{
    public class VideoScanner
    {
        private static readonly string[] VideoExtensions = 
        {
            ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", 
            ".mpg", ".mpeg", ".m4v", ".webm", ".3gp"
        };

        public List<string> ScanFolder(string folderPath)
        {
            var videoFiles = new List<string>();

            try
            {
                var allFiles = Directory.GetFiles(folderPath);
                
                foreach (var file in allFiles)
                {
                    var extension = Path.GetExtension(file).ToLower();
                    if (VideoExtensions.Contains(extension))
                    {
                        videoFiles.Add(file);
                    }
                }
            }
            catch { }

            return videoFiles;
        }
    }
}
