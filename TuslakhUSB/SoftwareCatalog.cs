using System.Collections.Generic;

namespace TuslakhUSB
{
    internal static class SoftwareCatalog
    {
        public static List<SoftwareItem> Create()
        {
            return new List<SoftwareItem>
            {
                new SoftwareItem("LibreOffice", "LibreOffice.msi", SoftwareCategory.Applications,
                    "Free office suite: documents, spreadsheets and presentations.", null),
                new SoftwareItem("VLC Media Player", "vlc.exe", SoftwareCategory.Applications,
                    "Plays almost any audio and video format.", null),
                new SoftwareItem("USB MTP Driver", "MTPDriver.exe", SoftwareCategory.Drivers,
                    "Driver for connecting phones and media devices over USB (MTP).", null),
                new SoftwareItem("Bluetooth File Sharing", "Bluetoothfilesharing.exe", SoftwareCategory.Utilities,
                    "Send and receive files over Bluetooth.", null),
                new SoftwareItem("Rufus", "rufus.exe", SoftwareCategory.Utilities,
                    "Creates bootable USB drives from ISO images.",
                    "Rufus can ERASE ALL DATA on the USB drive you select.\n\nDouble-check the target drive inside Rufus before you start. Never select this launcher's own USB drive unless you have a backup."),
                new SoftwareItem("Chromium", "chromium1011.exe", SoftwareCategory.Browsers,
                    "Modern Chromium browser for Windows 10 and 11.", null),
                new SoftwareItem("Legacy Chromium", "chromiumvista78.1.exe", SoftwareCategory.Browsers,
                    "Chromium build for older systems (Windows Vista, 7 and 8).", null)
            };
        }
    }
}
