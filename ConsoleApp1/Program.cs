using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

class Program
{
    static void Main()
    {
        string binaryPath = "C:\\cert\\FIEL_JETJ860317KD7_20240130122614\\Claveprivada_FIEL_JETJ860317KD7_20240130_122614.key";
        string certPath = "C:\\cert\\FIEL_JETJ860317KD7_20240130122614\\jetj860317kd7.cer";
        string passkey = "JerSa119";
        string plainText = "UNtexto";

        // 1. Convert string data to bytes
        byte[] dataToSign = Encoding.UTF8.GetBytes(plainText);
        // 1. Convert string data to bytes
        byte[] otroTexto = Encoding.UTF8.GetBytes("Otro texto");

        // Read the raw bytes of the binary file
        byte[] encryptedKeyBytes = File.ReadAllBytes(binaryPath);

        // Create an RSA instance and decrypt/import the bytes
        using var rsa = RSA.Create();
        rsa.ImportEncryptedPkcs8PrivateKey(
            password: passkey,
            source: encryptedKeyBytes,
            bytesRead: out _
        );

        // 3. Sign the data using SHA256 hashing and PKCS#1 padding
        byte[] signatureBytes = rsa.SignData(
            dataToSign,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        );

        Console.WriteLine(Convert.ToBase64String(signatureBytes));

        Console.WriteLine("Encrypted binary key successfully loaded!");

        if (VerifySignature(otroTexto, signatureBytes, certPath))
        { Console.WriteLine("ES correcto!"); }
        else { Console.WriteLine("No es lo mismo prrras"); }
    }

    public static bool VerifySignature(byte[] originalData, byte[] signature, string certPath)
    {
        // 1. Load the public certificate file (.cert / .cer)
        using (X509Certificate2 cert = new X509Certificate2(certPath))
        {
            // 2. Extract the RSA public key from the certificate
            using (RSA rsa = cert.GetRSAPublicKey())
            {
                if (rsa == null)
                {
                    throw new InvalidOperationException("The certificate does not contain a valid RSA public key.");
                }

                // 3. Verify the data using the signature and hashing algorithm
                // Ensure HashAlgorithmName and RSASignaturePadding match what the signer used.
                return rsa.VerifyData(
                    originalData,
                    signature,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );
            }
        }
    }
}
