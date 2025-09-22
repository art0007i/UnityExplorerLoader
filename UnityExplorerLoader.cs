using MelonLoader;
using System.IO;
using System.Reflection;
using UnityEngine;

[assembly: MelonInfo(
    typeof(UnityExplorerLoader.UnityExplorerLoader),
    nameof(UnityExplorerLoader),
    UnityExplorerLoader.ModInfo.MOD_VERSION,
    UnityExplorerLoader.ModInfo.MOD_AUTHOR,
    downloadLink: UnityExplorerLoader.ModInfo.MOD_URL
)]
[assembly: MelonGame("ChilloutVR", "ChilloutVR")]
[assembly: MelonPlatform(MelonPlatformAttribute.CompatiblePlatforms.WINDOWS_X64)]
[assembly: MelonPlatformDomain(MelonPlatformDomainAttribute.CompatibleDomains.MONO)]
[assembly: MelonColor(255, 250, 202, 222)]
[assembly: MelonAuthorColor(255, 34, 221, 136)]

namespace UnityExplorerLoader;

public class UnityExplorerLoader : MelonMod {
    public override void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.F8))
        {
            MelonLogger.Msg("Loading UniverseLib and UnityExplorer...");
            LoadDll("UniverseLib.Mono.dll");
            var unityExplorer = LoadDll("UnityExplorer.ML.Mono.dll");
            var melonAsm = MelonAssembly.LoadMelonAssembly(null, unityExplorer);
            foreach (var melon in melonAsm.LoadedMelons) {
                melon.Register();
#pragma warning disable CS0618 // Type or member is obsolete -- UnityExplorer still uses this obsolete method so we need to use it too
                melon.OnApplicationStart();
#pragma warning restore CS0618 // Type or member is obsolete
            }
        }
    }
    
    public Assembly LoadDll(string str) {
        var ass = Assembly.GetExecutingAssembly();
        var stream = ass.GetManifestResourceStream(str);
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return Assembly.Load(ms.ToArray());
    }
}