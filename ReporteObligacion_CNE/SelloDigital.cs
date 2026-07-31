using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ReporteObligacion_CNE
{
    internal class SelloDigital
    {
        public static string CreateSelloDigital( string cadenaOriginal, string passkey, string keyFilePath)
        {

            byte[] dataToSign = Encoding.UTF8.GetBytes(cadenaOriginal);
            byte[] encryptedKeyBytes = File.ReadAllBytes(keyFilePath);

            // Create an RSA instance
            using var rsa = RSA.Create();
            rsa.ImportEncryptedPkcs8PrivateKey(
                password: passkey,
                source: encryptedKeyBytes,
                bytesRead: out _
            );

            // 3. Sign the data
            byte[] signatureBytes = rsa.SignData(
                dataToSign,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1
            );

            return Convert.ToBase64String(signatureBytes);
        }

        public static string CreateCadenaOriginal(string permiso, string jsonFilePath, string username, string fecha)
        {
            string hashFile;

            // Create Hash file

            using (FileStream stream = File.OpenRead(jsonFilePath))
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(stream);

                    hashFile = Convert.ToHexStringLower(hashBytes);

                }
            }

            string nombreReporte = Path.GetFileName(jsonFilePath);

            return $"{permiso}|{nombreReporte}|{hashFile}|{username}|{fecha}"; 
        }
    }
}
