using System.IO;

namespace TuslakhUSB
{
    internal enum SoftwareCategory { Browsers, Utilities, Drivers, Applications }

    internal sealed class SoftwareItem
    {
        public string DisplayName { get; private set; }
        public string FileName { get; private set; }
        public string Description { get; private set; }
        public SoftwareCategory Category { get; private set; }
        public string Warning { get; private set; }

        public SoftwareItem(string displayName, string fileName, SoftwareCategory category, string description, string warning)
        {
            DisplayName = displayName;
            FileName = fileName;
            Category = category;
            Description = description;
            Warning = warning;
        }

        public bool IsMsi
        {
            get { return Path.GetExtension(FileName).Equals(".msi", System.StringComparison.OrdinalIgnoreCase); }
        }

        public string GetFullPath(string appsDirectory)
        {
            return Path.Combine(appsDirectory, FileName);
        }

        public string GetFullPathSafe()
        {
            return GetFullPath(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Apps"));
        }

        public bool Exists(string appsDirectory)
        {
            return File.Exists(GetFullPath(appsDirectory));
        }
    }
}
