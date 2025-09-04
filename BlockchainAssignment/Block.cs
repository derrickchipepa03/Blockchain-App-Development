using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace BlockchainAssignment
{
    public class Block
    {
        public int Index { get; private set; }
        public DateTime Timestamp { get; private set; }
        public string PreviousHash { get; private set; }
        public string Hash { get; set; }
        public List<Transaction> Transactions { get; private set; }
        public float Reward { get; set; }
        public int Nonce { get; private set; }
        public int Difficulty { get; private set; }
        public string MerkleRoot { get; private set; }

        public double MiningTime { get; private set; }
        public int ThreadCountUsed { get; private set; }

        public string BenchmarkSummary { get; set; }

        public Block(int index, DateTime timestamp, string previousHash, List<Transaction> transactions, int difficulty, int threadCount = 1)
        {
            Index = index;
            Timestamp = timestamp;
            PreviousHash = previousHash;
            Transactions = transactions;
            Difficulty = difficulty;
            MerkleRoot = ComputeMerkleRoot();
            Nonce = 0;
            ThreadCountUsed = threadCount;
        }

        public string ComputeHashWithNonce(int nonce)
        {
            string raw = Index + Timestamp.ToString() + PreviousHash +
                         JsonConvert.SerializeObject(Transactions) + nonce + MerkleRoot;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public string ComputeHash()
        {
            return ComputeHashWithNonce(Nonce);
        }

        // Single-threaded mining only (Task 2)
        public string MineSingleThread()
        {
            string target = new string('0', Difficulty);
            int nonce = 0;

            while (true)
            {
                string hashAttempt = ComputeHashWithNonce(nonce);
                if (hashAttempt.StartsWith(target))
                {
                    Nonce = nonce;
                    return hashAttempt;
                }
                nonce++;
            }
        }

        // Wrapper for timing single-thread mining
        public double MineAndTime(int threadCount)
        {
            var sw = Stopwatch.StartNew();

            // Only time PoW mining
            this.Hash = MineSingleThread();

            sw.Stop();
            MiningTime = sw.Elapsed.TotalSeconds;
            ThreadCountUsed = threadCount;
            return MiningTime;
        }

        private string ComputeMerkleRoot()
        {
            if (Transactions == null || Transactions.Count == 0)
                return "No Transactions";

            List<string> hashes = Transactions.Select(t => t.ComputeTransactionHash()).ToList();

            while (hashes.Count > 1)
            {
                if (hashes.Count % 2 != 0)
                    hashes.Add(hashes.Last());

                List<string> newHashes = new List<string>();

                for (int i = 0; i < hashes.Count; i += 2)
                {
                    string combined = hashes[i] + hashes[i + 1];
                    byte[] combinedHash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(combined));
                    newHashes.Add(BitConverter.ToString(combinedHash).Replace("-", "").ToLower());
                }

                hashes = newHashes;
            }

            return hashes[0];
        }
    }
}