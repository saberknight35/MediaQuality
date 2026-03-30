using System;
using System.Threading.Tasks;
using FFMpegCore;
using MediaQualityApp.Models;

namespace MediaQualityApp.Services
{
    public class MetadataExtractor
    {
        public MetadataExtractor()
        {
            // Set FFmpeg path (relative to exe)
            var ffmpegPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin");
            if (!System.IO.Directory.Exists(ffmpegPath))
            {
                ffmpegPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            FFMpegCore.GlobalFFOptions.Configure(new FFMpegCore.FFOptions { BinaryFolder = ffmpegPath });
        }

        public async Task<VideoFileInfo> ExtractMetadataAsync(string filePath)
        {
            try
            {
                var fileInfo = new System.IO.FileInfo(filePath);
                var videoInfo = await FFProbe.AnalyseAsync(filePath);

                var width = videoInfo.PrimaryVideoStream?.Width ?? 0;
                var height = videoInfo.PrimaryVideoStream?.Height ?? 0;

                return new VideoFileInfo
                {
                    FileName = fileInfo.Name,
                    FilePath = filePath,
                    Resolution = $"{width}×{height}",
                    TotalPixels = (long)width * height,
                    Bitrate = FormatBitrate(videoInfo.PrimaryVideoStream?.BitRate ?? 0),
                    FileSize = FormatFileSize(fileInfo.Length),
                    Duration = FormatDuration(videoInfo.Duration),
                    Codec = videoInfo.PrimaryVideoStream?.CodecName ?? "N/A",
                    ModifiedDate = fileInfo.LastWriteTime
                };
            }
            catch (Exception)
            {
                var fileInfo = new System.IO.FileInfo(filePath);
                return new VideoFileInfo
                {
                    FileName = fileInfo.Name,
                    FilePath = filePath,
                    Resolution = "N/A",
                    TotalPixels = 0,
                    Bitrate = "N/A",
                    FileSize = FormatFileSize(fileInfo.Length),
                    Duration = "N/A",
                    Codec = "N/A",
                    ModifiedDate = fileInfo.LastWriteTime
                };
            }
        }

        private string FormatBitrate(long bitrate)
        {
            if (bitrate == 0) return "N/A";
            
            double kbps = bitrate / 1000.0;
            if (kbps >= 1000)
            {
                return $"{kbps / 1000:F2} Mbps";
            }
            return $"{kbps:F0} kbps";
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:F2} {sizes[order]}";
        }

        private string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalHours >= 1)
                return $"{(int)duration.TotalHours}:{duration.Minutes:D2}:{duration.Seconds:D2}";
            return $"{duration.Minutes}:{duration.Seconds:D2}";
        }
    }
}
