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
        public DateTime Timestamp { get; private set; }

        public Transaction(string senderAddress, string recipientAddress, float amount, float fee, string privateKeyOrFlag, bool skipSignature = false)
        {
            SenderAddress = senderAddress;
            RecipientAddress = recipientAddress;
            Amount = amount;
            Fee = fee;
            Timestamp = DateTime.Now;

            if (skipSignature || senderAddress == "System")
            {
                Signature = "SYSTEM_TX";
            }
            else
            {
                string data = senderAddress + recipientAddress + amount + fee;
                Signature = new Wallet().CreateSignature(data, privateKeyOrFlag);
            }
        }

        public bool IsValid()
        {
            if (SenderAddress == "System") return true;

            string data = SenderAddress + RecipientAddress + Amount + Fee;
            return Wallet.ValidateSignature(SenderAddress, data, Signature);
        }

        public string ReadTransaction()
        {
            string hash = ComputeTransactionHash();

            return $"Timestamp: {Timestamp:HH:mm:ss dd/MM/yyyy}\n" +
                   $"Transaction Hash: {Truncate(hash)}\n" +
                   $"Digital Signature: {Truncate(Signature)}\n" +
                   $"Sender Address: {Truncate(SenderAddress)}\n" +
                   $"Receiver Address: {Truncate(RecipientAddress)}\n" +
                   $"Transferred: {Amount} AssignmentCoin\n" +
                   $"Fees: {Fee}\n";
        }

        public string ComputeTransactionHash()
        {
            using (SHA256 sha = SHA256.Create())
            {
                string raw = SenderAddress + RecipientAddress + Amount + Fee + Signature;
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private string Truncate(string input)
        {
            if (string.IsNullOrEmpty(input)) return "N/A";
            return input.Length > 60 ? input.Substring(0, 60) + "..." : input;
        }
    }
}