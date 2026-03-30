using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using MediaQualityApp.Models;
using MediaQualityApp.Services;
using MessageBox = System.Windows.MessageBox;

namespace MediaQualityApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private ObservableCollection<VideoFileInfo> _videoFiles;
    private VideoScanner _scanner;
    private MetadataExtractor _extractor;

    public MainWindow()
    {
        InitializeComponent();
        _videoFiles = new ObservableCollection<VideoFileInfo>();
        dgVideos.ItemsSource = _videoFiles;
        _scanner = new VideoScanner();
        _extractor = new MetadataExtractor();
    }

    private void BtnBrowse_Click(object sender, RoutedEventArgs e)
    {
        using (var dialog = new FolderBrowserDialog())
        {
            dialog.Description = "Select folder containing video files";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtFolderPath.Text = dialog.SelectedPath;
                btnScan.IsEnabled = true;
                _videoFiles.Clear();
            }
        }
    }

    private async void BtnScan_Click(object sender, RoutedEventArgs e)
    {
        var folderPath = txtFolderPath.Text;
        if (string.IsNullOrWhiteSpace(folderPath)) return;

        btnScan.IsEnabled = false;
        btnBrowse.IsEnabled = false;
        _videoFiles.Clear();

        txtStatus.Text = "Scanning folder...";
        progressBar.Value = 0;

        var videoFilePaths = await Task.Run(() => _scanner.ScanFolder(folderPath));

        if (videoFilePaths.Count == 0)
        {
            txtStatus.Text = "No video files found in the selected folder.";
            btnScan.IsEnabled = true;
            btnBrowse.IsEnabled = true;
            return;
        }

        txtStatus.Text = $"Found {videoFilePaths.Count} video files. Extracting metadata...";
        
        int processed = 0;
        var tasks = videoFilePaths.Select(async filePath =>
        {
            var videoInfo = await _extractor.ExtractMetadataAsync(filePath);
            
            await Dispatcher.InvokeAsync(() =>
            {
                _videoFiles.Add(videoInfo);
                processed++;
                progressBar.Value = (double)processed / videoFilePaths.Count * 100;
                txtStatus.Text = $"Processing... {processed}/{videoFilePaths.Count}";
            });
        });

        await Task.WhenAll(tasks);

        txtStatus.Text = $"Completed! {videoFilePaths.Count} video files loaded.";
        btnScan.IsEnabled = true;
        btnBrowse.IsEnabled = true;
    }

    private void BtnSelectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var video in _videoFiles)
        {
            video.IsSelected = true;
        }
        dgVideos.Items.Refresh();
    }

    private void BtnDeselectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var video in _videoFiles)
        {
            video.IsSelected = false;
        }
        dgVideos.Items.Refresh();
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        var selectedFiles = _videoFiles.Where(v => v.IsSelected).ToList();
        
        if (selectedFiles.Count == 0)
        {
            MessageBox.Show("No files selected for deletion.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Are you sure you want to delete {selectedFiles.Count} file(s) to Recycle Bin?",
            "Confirm Deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            int successCount = 0;
            int failCount = 0;

            foreach (var file in selectedFiles)
            {
                try
                {
                    Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(
                        file.FilePath,
                        Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs,
                        Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
                    
                    _videoFiles.Remove(file);
                    successCount++;
                }
                catch
                {
                    failCount++;
                }
            }

            MessageBox.Show(
                $"Deleted: {successCount} file(s)\nFailed: {failCount} file(s)",
                "Deletion Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
