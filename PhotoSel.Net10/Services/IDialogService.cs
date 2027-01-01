using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoSel.Services
{
    interface IDialogService
    {
        Task ShowMessage(string message);

        Task ShowError(string message);

        Task<bool> ShowConfirmation(string message);

        Task<Tuple<bool, string>> BrowseForFolder(string title);

        void SwitchFullScreenMode(bool fullscreen);
    }
}
