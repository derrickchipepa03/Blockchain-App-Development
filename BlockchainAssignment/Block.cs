using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BlockchainAssignment
{
    public class Block
    {
        public int Index { get; private set; }
        public DateTime Timestamp { get; private set; }
        public string PreviousHash { get; private set; }
        public string Hash { get; private set; }
        public List<Transaction> Transactions { get; private set; }
        public float Reward { get; set; }
        public int Nonce { get; private set; }
        public int Difficulty { get; private set; }
        public string MerkleRoot { get; private set; }

        public Block(int index, DateTime timestamp, string previousHash, List<Transaction> transactions, int difficulty, int threadCount)
        {
            Index = index;
            Timestamp = timestamp;
            PreviousHash = previousHash;
            Transactions = transactions;
            Difficulty = difficulty;
            MerkleRoot = ComputeMerkleRoot();
            Nonce = 0;

            Hash = threadCount > 1 ? MineParallel(threadCount) : MineSingleThread();
        }

        public string ComputeHashWithNonce(int nonce)
        {
            string raw = Index + Timestamp.ToString() + PreviousHash + JsonConvert.SerializeObject(Transactions) + nonce + MerkleRoot;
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

        // ✅ Multithreaded mining with Volatile read/write
        public string MineParallel(int threadCount)
        {
            string target = new string('0', Difficulty);
            string result = null;
            object lockObject = new object();
            bool found = false;

            Task[] tasks = new Task[threadCount];

            for (int t = 0; t < threadCount; t++)
            {
                int threadOffset = t;
                tasks[t] = Task.Run(() =>
                {
                    int nonceCandidate = threadOffset;
                    while (!Volatile.Read(ref found))
                    {
                        string hashAttempt = ComputeHashWithNonce(nonceCandidate);
                        if (hashAttempt.StartsWith(target))
                        {
                            lock (lockObject)
                            {
                                if (!found)
                                {
                                    Volatile.Write(ref found, true);
                                    Nonce = nonceCandidate;
                                    result = hashAttempt;
                                }
                            }
                        }
                        nonceCandidate += threadCount;
                    }
                });
            }

            Task.WaitAll(tasks);
            return result;
        }

        // ✅ Single-threaded mining
        public string MineSingleThread()
        {
            string target = new string('0', Difficulty);
            int nonceCandidate = 0;

            while (true)
            {
                string hashAttempt = ComputeHashWithNonce(nonceCandidate);
                if (hashAttempt.StartsWith(target))
                {
                    Nonce = nonceCandidate;
                    return hashAttempt;
                }
                nonceCandidate++;
            }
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