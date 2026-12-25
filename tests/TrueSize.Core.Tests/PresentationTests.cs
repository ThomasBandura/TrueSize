using System.Globalization;
using TrueSize.Core.Model;
using TrueSize.Core.Presentation;
using TrueSize.Core.Scanning;
using TrueSize.Core.Tests.Fixtures;

namespace TrueSize.Core.Tests;

[Collection(TestTreeCollection.Name)]
public sealed class PresentationTests(TestTrees trees)
{
    /// <summary>Issue #8: "C:" alone means the drive root, not the current directory of the drive.</summary>
    [Theory]
    [InlineData("C:", @"C:\")]
    [InlineData(" d: ", @"d:\")]
    [InlineData("\"C:\"", @"C:\")]
    [InlineData(@"C:\", @"C:\")]
    [InlineData("\"C:\\Program Files\"", @"C:\Program Files")]
    [InlineData(@"\\server\share", @"\\server\share")]
    [InlineData("", "")]
    public void PathInput_Normalize(string input, string expected) => Assert.Equal(expected, PathInput.Normalize(input));

    /// <summary>Issue #3: in Separate mode the hard link sums are part of the summary.</summary>
    [Fact]
    public void Summary_ShowsHardlinkSums_OnlyInSeparateMode()
    {
        var culture = CultureInfo.InvariantCulture;
        var tree = new DirectoryScanner().Scan(trees.Get("NTFS").Root, new ScanOptions()).Tree;
        Assert.DoesNotContain("Hardlinks", TreeSummary.Format(tree, culture));

        tree.Aggregate(HardlinkMode.Separate);
        long size = tree.GetHardlinkSize(ScanTree.Root);
        Assert.Equal(TestTree.LinkedSize + TestTree.ExternalSize, size);
        Assert.Contains(
            $"Hardlinks separat: Belegt {SizeFormatter.Format(tree.GetHardlinkAllocated(ScanTree.Root), culture)}, Größe {SizeFormatter.Format(size, culture)}",
            TreeSummary.Format(tree, culture));
    }
}
