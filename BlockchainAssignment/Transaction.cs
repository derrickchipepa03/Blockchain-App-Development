using System;
using System.Security.Cryptography;
using System.Text;

namespace BlockchainAssignment
{
    public class Transaction
    {
        public string SenderAddress { get; private set; }
        public string RecipientAddress { get; private set; }
        public float Amount { get; private set; }
        public float Fee { get; private set; }
        public string Signature { get; private set; }

        // Main constructor — supports both signed and system reward transactions
        public Transaction(string senderAddress, string recipientAddress, float amount, float fee, string privateKeyOrFlag, bool skipSignature = false)
        {
            SenderAddress = senderAddress;
            RecipientAddress = recipientAddress;
            Amount = amount;
            Fee = fee;

            if (skipSignature || senderAddress == "System")
            {
                Signature = "SYSTEM_TX"; // Skips signature for reward
            }
            else
            {
                string data = senderAddress + recipientAddress + amount + fee;
                Signature = new Wallet().CreateSignature(data, privateKeyOrFlag);
            }
        }

        // Signature validation — bypassed if from System
        public bool IsValid()
        {
            if (SenderAddress == "System")
                return true;

            string data = SenderAddress + RecipientAddress + Amount + Fee;
            return Wallet.ValidateSignature(SenderAddress, data, Signature);
        }

        // Show readable summary
        public string ReadTransaction()
        {
            return $"From: {SenderAddress.Substring(0, Math.Min(20, SenderAddress.Length))}... " +
        $"To: {RecipientAddress.Substring(0, Math.Min(20, RecipientAddress.Length))}... " +
        $"| Amount: {Amount} coins | Fee: {Fee}";
        }

        // Hash of the transaction
        public string ComputeTransactionHash()
        {
            using (SHA256 sha = SHA256.Create())
            {
                string raw = SenderAddress + RecipientAddress + Amount + Fee + Signature;
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}