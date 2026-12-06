using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using YooAsset;
/// <summary>
/// AES加密方式加载解密类
/// </summary>
namespace GameDemo
{
public class AesFileDecryption : IDecryptionServices
{
    /// <summary>
    /// 创建AES算法实例。
    /// </summary>
    private Aes CreateAes()
    {
        var aes = Aes.Create();
        aes.Key = GetByteArray(32);
        aes.IV = GetByteArray(16);
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        return aes;
    }

    /// <summary>
    /// 读取并解密文件字节数据。
    /// </summary>
    private byte[] DecryptFileBytes(string filePath)
    {
        using (var aes = CreateAes())
        {
            var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using (MemoryStream outputStream = new MemoryStream())
            {
                using (CryptoStream cryptoStream = new CryptoStream(outputStream, decryptor, CryptoStreamMode.Write))
                {
                    using (FileStream inputStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inputStream.CopyTo(cryptoStream);
                    }

                    cryptoStream.FlushFinalBlock();
                }

                return outputStream.ToArray();
            }
        }
    }

    private byte[] GetByteArray(int keyBytes)
    {
        var key = Encoding.UTF8.GetBytes(GenerateHash("27314eae398bf99a"));
        // 根据需要的密钥长度调整密钥大小
        if (key.Length != keyBytes)
        {
            byte[] tempKey = new byte[keyBytes];
            Array.Copy(key, tempKey, keyBytes);
            return tempKey;
        }
        return key;
    }

    public static string GenerateHash(string input)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            // ComputeHash - 返回字节数组
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // 将字节数组转换为十六进制字符串
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }

            // 如果需要确切的32个字符，可以从64字符的字符串中截取前32个字符
            // 但请注意，这会降低哈希的唯一性
            return builder.ToString().Substring(0, 32);
        }
    }

    public DecryptResult LoadAssetBundle(DecryptFileInfo fileInfo)
    {
        byte[] decryptedData = DecryptFileBytes(fileInfo.FileLoadPath);
        DecryptResult decryptResult = new DecryptResult();
        decryptResult.ManagedStream = null;
        decryptResult.Result = AssetBundle.LoadFromMemory(decryptedData, fileInfo.FileLoadCRC);
        return decryptResult;
    }

    public DecryptResult LoadAssetBundleAsync(DecryptFileInfo fileInfo)
    {
        byte[] decryptedData = DecryptFileBytes(fileInfo.FileLoadPath);
        DecryptResult decryptResult = new DecryptResult();
        decryptResult.ManagedStream = null;
        decryptResult.CreateRequest = AssetBundle.LoadFromMemoryAsync(decryptedData, fileInfo.FileLoadCRC);
        return decryptResult;
    }

    public DecryptResult LoadAssetBundleFallback(DecryptFileInfo fileInfo)
    {
        byte[] decryptedData = DecryptFileBytes(fileInfo.FileLoadPath);
        DecryptResult decryptResult = new DecryptResult();
        decryptResult.ManagedStream = null;
        decryptResult.Result = AssetBundle.LoadFromMemory(decryptedData, fileInfo.FileLoadCRC);
        return decryptResult;
    }

    public byte[] ReadFileData(DecryptFileInfo fileInfo)
    {
        return DecryptFileBytes(fileInfo.FileLoadPath);
    }

    public string ReadFileText(DecryptFileInfo fileInfo)
    {
        byte[] decryptedData = DecryptFileBytes(fileInfo.FileLoadPath);
        return Encoding.UTF8.GetString(decryptedData);
    }
}
}

