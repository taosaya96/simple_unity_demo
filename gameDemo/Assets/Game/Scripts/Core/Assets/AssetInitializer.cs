using System;
using Cysharp.Threading.Tasks;
using YooAsset;

namespace GameDemo
{
public class AssetInitializer
{
    public const string PackageName = "DefaultPackage";
    public async UniTask InitAssets()
    {
        YooAssets.Initialize();
        var package = YooAssets.TryGetPackage(PackageName) ?? YooAssets.CreatePackage(PackageName);
        YooAssets.SetDefaultPackage(package);
        if (package.InitializeStatus == EOperationStatus.Succeed) return;
#if UNITY_EDITOR
        var result = EditorSimulateModeHelper.SimulateBuild(PackageName);
        var parameters = new EditorSimulateModeParameters {
            EditorFileSystemParameters = FileSystemParameters.CreateDefaultEditorFileSystemParameters(result.PackageRootDirectory)
        };
#else
#if UNITY_IOS
        IDecryptionServices decryption = new FileOffsetDecryption();
#else
        IDecryptionServices decryption = new AesFileDecryption();
#endif
        var parameters = new OfflinePlayModeParameters {
            BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters(decryption)
        };
#endif
        var initialization = package.InitializeAsync(parameters);
        await initialization;
        if (initialization.Status != EOperationStatus.Succeed)
            throw new InvalidOperationException("Resource initialization failed: " + initialization.Error);
        var version = package.RequestPackageVersionAsync();
        await version;
        if (version.Status != EOperationStatus.Succeed)
            throw new InvalidOperationException("Package version failed: " + version.Error);
        var manifest = package.UpdatePackageManifestAsync(version.PackageVersion);
        await manifest;
        if (manifest.Status != EOperationStatus.Succeed)
            throw new InvalidOperationException("Package manifest failed: " + manifest.Error);
    }
}


}

