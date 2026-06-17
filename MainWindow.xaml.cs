using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using Microsoft.Win32;

namespace FileRenamer
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<FamilyFileModel> Files { get; set; } = new ObservableCollection<FamilyFileModel>();

        public MainWindow()
        {
            InitializeComponent();
            dataGridFiles.ItemsSource = Files;
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog();
            dialog.Title = "Select Revit Family Library Folder";
            
            if (dialog.ShowDialog() == true)
            {
                txtFolderPath.Text = dialog.FolderName;
                LoadFiles();
            }
        }

        private void ChkIncludeSubfolders_Changed(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFolderPath.Text))
            {
                LoadFiles();
            }
        }

        private void BtnReload_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFolderPath.Text))
            {
                LoadFiles();
            }
        }

        private async void LoadFiles()
        {
            Files.Clear();
            string path = txtFolderPath.Text;
            if (!Directory.Exists(path)) return;

            SearchOption searchOption = chkIncludeSubfolders.IsChecked == true ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            string wildcard = string.IsNullOrWhiteSpace(txtWildcard.Text) ? "*" : txtWildcard.Text;
            string extension = string.IsNullOrWhiteSpace(txtExtension.Text) ? "*.*" : txtExtension.Text;

            // Normalize extension filter (e.g. "rfa" to "*.rfa")
            if (!extension.StartsWith("*.") && !extension.StartsWith("."))
            {
                extension = "*." + extension;
            }
            else if (extension.StartsWith(".") && !extension.StartsWith("*."))
            {
                extension = "*" + extension;
            }

            txtStatusCount.Text = "Scanning files, please wait...";
            btnBrowse.IsEnabled = false;
            btnReload.IsEnabled = false;
            chkIncludeSubfolders.IsEnabled = false;
            
            try
            {
                var filesList = await System.Threading.Tasks.Task.Run(() =>
                {
                    var list = new System.Collections.Generic.List<FamilyFileModel>();
                    var pending = new System.Collections.Generic.Stack<string>();
                    pending.Push(path);
                    
                    string regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(wildcard).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                    var regex = new System.Text.RegularExpressions.Regex(regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    while (pending.Count > 0)
                    {
                        string currentDir = pending.Pop();
                        try
                        {
                            var files = Directory.EnumerateFiles(currentDir, extension, SearchOption.TopDirectoryOnly);
                            foreach (var filePath in files)
                            {
                                string fileName = Path.GetFileNameWithoutExtension(filePath);
                                if (wildcard == "*" || regex.IsMatch(fileName))
                                {
                                    string fullDir = Path.GetDirectoryName(filePath);
                                    string relPath = "";
                                    if (fullDir != null && fullDir.Length >= path.Length)
                                    {
                                        relPath = fullDir.Substring(path.Length).TrimStart('\\');
                                    }
                                    if (string.IsNullOrEmpty(relPath)) relPath = "(Root)";

                                    list.Add(new FamilyFileModel
                                    {
                                        OriginalPath = filePath,
                                        OriginalName = fileName,
                                        NewName = fileName,
                                        Extension = Path.GetExtension(filePath),
                                        RelativePath = relPath
                                    });
                                }
                                
                                // Prevent OutOfMemory on massive drives
                                if (list.Count >= 100000) break;
                            }

                            if (searchOption == SearchOption.AllDirectories && list.Count < 100000)
                            {
                                var subDirs = Directory.EnumerateDirectories(currentDir);
                                foreach (var subDir in subDirs)
                                {
                                    pending.Push(subDir);
                                }
                            }
                        }
                        catch { /* Ignore inaccessible folders */ }
                        
                        if (list.Count >= 100000) break;
                    }
                    return list;
                });

                Files = new ObservableCollection<FamilyFileModel>(filesList);
                dataGridFiles.ItemsSource = Files;

                // Apply grouping only if items are not insanely huge
                ICollectionView cv = CollectionViewSource.GetDefaultView(dataGridFiles.ItemsSource);
                if (cv != null)
                {
                    cv.GroupDescriptions.Clear();
                    if (Files.Count <= 10000) 
                    {
                        cv.GroupDescriptions.Add(new PropertyGroupDescription("RelativePath"));
                    }
                }
                
                txtStatusCount.Text = $"{Files.Count} files loaded" + (Files.Count >= 100000 ? " (Max limit reached)" : "") + (Files.Count > 10000 ? " (Grouping disabled for performance)" : "");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading files: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatusCount.Text = "Error loading files.";
            }
            finally
            {
                btnBrowse.IsEnabled = true;
                btnReload.IsEnabled = true;
                chkIncludeSubfolders.IsEnabled = true;
            }
        }

        private void BtnApplyPreview_Click(object sender, RoutedEventArgs e)
        {
            string findText = txtFind.Text;
            string replaceText = txtReplace.Text;

            if (string.IsNullOrEmpty(findText)) return;

            foreach (var file in Files)
            {
                if (file.IsSelected)
                {
                    file.NewName = file.OriginalName.Replace(findText, replaceText);
                    file.Status = "Pending";
                }
            }
        }

        private void BtnExecute_Click(object sender, RoutedEventArgs e)
        {
            var filesToRename = Files.Where(f => f.IsSelected && f.OriginalName != f.NewName).ToList();

            if (filesToRename.Count == 0)
            {
                MessageBox.Show("No files selected or no names changed.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to rename {filesToRename.Count} files?", "Confirm Rename", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            int successCount = 0;

            foreach (var file in filesToRename)
            {
                try
                {
                    string dir = file.FullDirectory;
                    string oldFilePath = file.OriginalPath;
                    string newFilePath = Path.Combine(dir, file.NewName + file.Extension);

                    if (File.Exists(newFilePath))
                    {
                        file.Status = "Error: Name exists";
                        continue;
                    }

                    File.Move(oldFilePath, newFilePath);

                    // Check for Type Catalog
                    string oldTxtPath = Path.Combine(dir, file.OriginalName + ".txt");
                    string newTxtPath = Path.Combine(dir, file.NewName + ".txt");

                    if (File.Exists(oldTxtPath) && !File.Exists(newTxtPath))
                    {
                        File.Move(oldTxtPath, newTxtPath);
                    }

                    file.OriginalName = file.NewName;
                    file.OriginalPath = newFilePath;
                    file.Status = "Success";
                    successCount++;
                }
                catch (Exception)
                {
                    file.Status = "Error";
                }
            }

            MessageBox.Show($"Successfully renamed {successCount} files.", "Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void TxtLiveFilter_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (dataGridFiles.ItemsSource == null) return;
            ICollectionView view = CollectionViewSource.GetDefaultView(dataGridFiles.ItemsSource);
            if (view == null) return;

            string searchText = txtLiveFilter.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                view.Filter = null;
            }
            else
            {
                try
                {
                    // Allow normal text to match as wildcard (e.g. "door" -> "*door*")
                    string wildcard = searchText;
                    if (!wildcard.Contains("*") && !wildcard.Contains("?"))
                    {
                        wildcard = "*" + wildcard + "*";
                    }

                    string regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(wildcard).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                    var regex = new System.Text.RegularExpressions.Regex(regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                    view.Filter = item =>
                    {
                        var file = item as FamilyFileModel;
                        if (file == null) return false;
                        return regex.IsMatch(file.OriginalName) || regex.IsMatch(file.NewName);
                    };
                }
                catch
                {
                    // Ignore regex syntax errors during typing
                }
            }
        }
    }
}
