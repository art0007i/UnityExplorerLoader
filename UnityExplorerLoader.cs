using System;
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
    [Obsolete("uses OnApplicationStart, which is obsolete, but it has to")]
#pragma warning disable CS0809 // Obsolete member overrides non-obsolete member
    public override void OnUpdate()
#pragma warning restore CS0809 // Obsolete member overrides non-obsolete member
    {
        if (Input.GetKeyDown(KeyCode.F8))
        {
            MelonLogger.Msg("Loading UniverseLib and UnityExplorer...");
            LoadDll("UniverseLib.Mono.dll");
            var unityExplorer = LoadDll("UnityExplorer.ML.Mono.dll");
            var melonAsm = MelonAssembly.LoadMelonAssembly(null, unityExplorer);
            foreach (var melon in melonAsm.LoadedMelons) {
                melon.Register();
                melon.OnApplicationStart();
            }
        }
    }
    
    public Assembly LoadDll(string str) {
        var ass = Assembly.GetExecutingAssembly();
        var stream = ass.GetManifestResourceStream(str);
        using var ms = new MemoryStream();
        stream!.CopyTo(ms);
        return Assembly.Load(ms.ToArray());
    }
}