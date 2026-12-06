using System;
using System.IO;
using System.Text;
using UnityEngine;
using YooAsset;

/// <summary>
/// 资源文件偏移加载解密类
/// </summary>
namespace GameDemo
{
public class FileOffsetDecryption : IDecryptionServices
{
    private const int Offset = 32;

    /// <summary>
    /// 读取去除偏移头后的文件数据。
    /// </summary>
    private static byte[] ReadOffsetFileData(string filePath)
    {
        byte[] encryptedData = File.ReadAllBytes(filePath);
        if (encryptedData.Length <= Offset)
            return new byte[0];

        byte[] rawData = new byte[encryptedData.Length - Offset];
        Buffer.BlockCopy(encryptedData, Offset, rawData, 0, rawData.Length);
        return rawData;
    }

    public DecryptResult LoadAssetBundle(DecryptFileInfo fileInfo)
    {
        DecryptResult decryptResult = new DecryptResult();
        decryptResult.ManagedStream = null;
        decryptResult.Result = AssetBundle.LoadFromFile(fileInfo.FileLoadPath, fileInfo.FileLoadCRC, GetFileOffset());
        return decryptResult;
    }

    public DecryptResult LoadAssetBundleAsync(DecryptFileInfo fileInfo)
    {
        DecryptResult decryptResult = new DecryptResult();
        decryptResult.ManagedStream = null;
        decryptResult.CreateRequest = AssetBundle.LoadFromFileAsync(fileInfo.FileLoadPath, fileInfo.FileLoadCRC, GetFileOffset());
        return decryptResult;
    }

    public DecryptResult LoadAssetBundleFallback(DecryptFileInfo fileInfo)
    {
        byte[] rawData = ReadOffsetFileData(fileInfo.FileLoadPath);
        DecryptResult decryptResult = new DecryptResult();
        decryptResult.ManagedStream = null;
        decryptResult.Result = AssetBundle.LoadFromMemory(rawData, fileInfo.FileLoadCRC);
        return decryptResult;
    }

    public byte[] ReadFileData(DecryptFileInfo fileInfo)
    {
        return ReadOffsetFileData(fileInfo.FileLoadPath);
    }

    public string ReadFileText(DecryptFileInfo fileInfo)
    {
        byte[] rawData = ReadOffsetFileData(fileInfo.FileLoadPath);
        return Encoding.UTF8.GetString(rawData);
    }

    /// <summary>
    /// 获取文件偏移量。
    /// </summary>
    private static ulong GetFileOffset()
    {
        return Offset;
    }
}
}

