using System;
using System.IO;
using YooAsset;

/// <summary>
/// 文件偏移加密方式
/// </summary>
namespace GameDemo
{
public class FileOffsetEncryption : IEncryptionServices
{
    private const int FileOffset = 32;

    public EncryptResult Encrypt(EncryptFileInfo fileInfo)
    {
        byte[] fileData = File.ReadAllBytes(fileInfo.FileLoadPath);
        var encryptedData = new byte[fileData.Length + FileOffset];
        Buffer.BlockCopy(fileData, 0, encryptedData, FileOffset, fileData.Length);

        EncryptResult result = new EncryptResult();
        result.Encrypted = true;
        result.EncryptedData = encryptedData;
        return result;
    }
}
}

