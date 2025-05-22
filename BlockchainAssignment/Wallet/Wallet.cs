using System;
using System.Security.Cryptography;
using System.Text;

namespace BlockchainAssignment
{
    public class Wallet
    {
        public string PublicID { get; private set; }
        private string privateKey;

        public Wallet()
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048))
            {
                PublicID = rsa.ToXmlString(false);
                privateKey = rsa.ToXmlString(true);
            }
        }

        public string GetPrivateKey()
        {
            return privateKey;
        }

        public string CreateSignature(string data, string privKey)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privKey);
                byte[] hash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(data));
                byte[] signatureBytes = rsa.SignHash(hash, CryptoConfig.MapNameToOID("SHA256"));
                return Convert.ToBase64String(signatureBytes);
            }
        }

        public static bool ValidateSignature(string publicID, string data, string signature)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicID);
                byte[] hash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(data));
                byte[] signatureBytes = Convert.FromBase64String(signature);
                return rsa.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA256"), signatureBytes);
            }
        }
    }
}