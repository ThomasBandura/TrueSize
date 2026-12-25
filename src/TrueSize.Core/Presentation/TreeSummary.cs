using TrueSize.Core.Model;

namespace TrueSize.Core.Presentation;

/// <summary>One-line German summary of the scan root for the app.</summary>
public static class TreeSummary
{
    public static string Format(ScanTree tree, IFormatProvider culture)
    {
        // In Separate mode hard-linked files are missing from Belegt and Größe, so their sums must be shown here.
        string hardlinks = tree.HardlinkMode == HardlinkMode.Separate
            ? string.Format(culture, " · Hardlinks separat: Belegt {0}, Größe {1}",
                SizeFormatter.Format(tree.GetHardlinkAllocated(ScanTree.Root), culture),
                SizeFormatter.Format(tree.GetHardlinkSize(ScanTree.Root), culture))
            : string.Empty;

        return string.Format(culture, "Belegt {0} · Größe {1}{2} · Freigebbar {3} · {4:N0} Dateien · {5:N0} Ordner",
            SizeFormatter.Format(tree.GetTotalAllocated(ScanTree.Root), culture),
            SizeFormatter.Format(tree.GetTotalSize(ScanTree.Root), culture),
            hardlinks,
            SizeFormatter.Format(tree.GetFreeable(ScanTree.Root), culture),
            tree.GetFileCount(ScanTree.Root),
            tree.GetDirectoryCount(ScanTree.Root));
    }
}
