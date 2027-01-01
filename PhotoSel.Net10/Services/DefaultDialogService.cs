using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Microsoft.Extensions.Logging;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using PhotoSel.Net10;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PhotoSel.Services
{
    class DefaultDialogService : IDialogService
    {
        protected Window GetDialogOwner()
        {
            if (App.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
            {
                return lifetime.MainWindow!;
            }

            throw new Exception("Where is the MainWindow?");
        }

        public async Task ShowMessage(string message)
        {
            // MessageBox.Show(message, "Information", MessageBoxButton.OK, MessageBoxImage.Information);

            var mbox = MessageBoxManager.GetMessageBoxStandard("Information", message, ButtonEnum.Ok, Icon.Info);
            await mbox.ShowWindowDialogAsync(GetDialogOwner());
        }

        public async Task ShowError(string message)
        {
            var mbox = MessageBoxManager.GetMessageBoxStandard("Error", message, ButtonEnum.Ok, Icon.Error);
            await mbox.ShowWindowDialogAsync(GetDialogOwner());
        }

        public async Task<bool> ShowConfirmation(string message)
        {
            var mbox = MessageBoxManager.GetMessageBoxStandard("Confirmation", message, ButtonEnum.YesNo, Icon.Error);
            return (await mbox.ShowWindowDialogAsync(GetDialogOwner())) == ButtonResult.Yes;
        }

        public async Task<Tuple<bool, string>> BrowseForFolder(string title)
        {
            var storage = GetDialogOwner().StorageProvider;
            if (!storage.CanPickFolder)
            {
                return Tuple.Create(false, "");
            }            

            var folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = title,
                AllowMultiple = false
            });

            var folder = folders.FirstOrDefault();
            if (folder != null)
            {
                string selectedFolder = folder.TryGetLocalPath() ?? folder.Path.LocalPath;
                return Tuple.Create(true, selectedFolder);
            }

            return Tuple.Create(false, "");
        }

        public void SwitchFullScreenMode(bool fullscreen)
        {            
            var owner = GetDialogOwner();
            owner.WindowState = fullscreen ? WindowState.FullScreen : WindowState.Normal;

            if (Application.Current is { } app)
            {
                app.RequestedThemeVariant = fullscreen ? ThemeVariant.Dark : ThemeVariant.Default;
            }
        }
    }
}
