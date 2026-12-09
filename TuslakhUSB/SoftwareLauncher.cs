using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace TuslakhUSB
{
    internal static class SoftwareLauncher
    {
        private const int ErrorCancelled = 1223; // user declined the UAC prompt

        /// <summary>Asks for confirmation, then launches the item. Never runs anything without a click.</summary>
        public static void Launch(IWin32Window owner, SoftwareItem item, string appsDirectory)
        {
            string path = item.GetFullPath(appsDirectory);

            if (!File.Exists(path))
            {
                MessageBox.Show(owner,
                    item.DisplayName + " could not be found.\n\nExpected file:\n" + path +
                    "\n\nCopy \"" + item.FileName + "\" into the Apps folder next to TuslakhUSB.exe (it is included in Pack.zip), then press F5 to refresh.",
                    "File not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string verb = item.IsMsi ? "install" : "launch";
            DialogResult ok = MessageBox.Show(owner,
                "Do you want to " + verb + " " + item.DisplayName + "?\n\n" + item.FileName,
                "TuslakhUSB", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            if (!string.IsNullOrEmpty(item.Warning))
            {
                DialogResult sure = MessageBox.Show(owner, item.Warning + "\n\nContinue?",
                    "Warning - " + item.DisplayName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (sure != DialogResult.Yes) return;
            }

            try
            {
                ProcessStartInfo psi;
                if (item.IsMsi)
                {
                    // Windows Installer, interactive (no /quiet). Path is quoted for spaces.
                    psi = new ProcessStartInfo("msiexec.exe", "/i \"" + path + "\"");
                }
                else
                {
                    psi = new ProcessStartInfo(path);
                }
                // ShellExecute lets Windows show UAC naturally only when the program needs it.
                psi.UseShellExecute = true;
                psi.WorkingDirectory = Path.GetDirectoryName(path);
                Process.Start(psi);
            }
            catch (Win32Exception ex)
            {
                if (ex.NativeErrorCode == ErrorCancelled)
                {
                    MessageBox.Show(owner, "The administrator permission request was cancelled. " + item.DisplayName + " was not started.",
                        "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ShowFailure(owner, item, ex.Message);
                }
            }
            catch (Exception ex)
            {
                ShowFailure(owner, item, ex.Message);
            }
        }

        private static void ShowFailure(IWin32Window owner, SoftwareItem item, string message)
        {
            MessageBox.Show(owner,
                "Could not start " + item.DisplayName + ".\n\n" + message +
                "\n\nTip: if the file is on a USB drive, check that it is not blocked or damaged and try copying it to the Apps folder again.",
                "Launch failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
