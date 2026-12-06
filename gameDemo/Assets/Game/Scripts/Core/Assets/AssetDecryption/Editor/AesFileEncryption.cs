using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using YooAsset;
/// <summary>
/// AES加密方式
/// </summary>
namespace GameDemo
{
public class AesFileEncryption : IEncryptionServices
{
    public EncryptResult Encrypt(EncryptFileInfo fileInfo)
    {
        using (var aes = Aes.Create())
        {
            aes.Key = GetByteArray(32);
            aes.IV = GetByteArray(16);
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (FileStream fsEncrypt = new FileStream(fileInfo.FileLoadPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        fsEncrypt.CopyTo(csEncrypt);
                    }

                    csEncrypt.FlushFinalBlock();
                }

                EncryptResult result = new EncryptResult
                {
                    Encrypted = true,
                    EncryptedData = msEncrypt.ToArray()
                };
                return result;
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
}
}

