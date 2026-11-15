using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class PackagingVerifier
{
    // The mod no longer ships DD-copied meshes or Goo-Steel textures: texture sets name DD's own
    // files and ARMO world models use DD's _go meshes with alternate textures.
    public static void VerifyNoDdCopies(VerificationContext context, string path)
    {
        var data = File.ReadAllBytes(path);
        foreach (var forbidden in new[] { @"goobelt\latex_2", "_go_black.nif", "_go_warded.nif" })
        {
            context.Check($"ESP has no reference containing {forbidden}",
                data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(forbidden)) < 0);
        }

        var root = VerifyPaths.RepoRoot();
        foreach (var removed in new[]
        {
            Path.Combine("assets", "meshes", "goobelt"),
            Path.Combine("assets", "textures", "goobelt", "latex_2"),
            Path.Combine("assets", "texture-sources"),
        })
        {
            context.Check($"{removed} is not shipped", !Directory.Exists(Path.Combine(root, removed)));
        }
    }
}
