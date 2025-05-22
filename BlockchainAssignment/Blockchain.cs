using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace BlockchainAssignment
{
    public class Blockchain
    {
        public List<Block> Blocks { get; private set; }
        public int Difficulty { get; private set; }

        private List<Transaction> pendingTransactions;

        public double MiningDurationSeconds { get; private set; }
        public int ThreadCountUsed { get; private set; }

        private const int TargetBlockTimeSeconds = 30;

        public Blockchain()
        {
            Blocks = new List<Block> { CreateGenesisBlock() };
            Difficulty = 5; // Increased difficulty to expose real mining work
            pendingTransactions = new List<Transaction>();
        }

        private Block CreateGenesisBlock()
        {
            return new Block(0, DateTime.Now, "0", new List<Transaction>(), Difficulty, 1);
        }

        public void AddTransaction(Transaction transaction)
        {
            if (transaction == null) return;
            if (transaction.SenderAddress != "System" && !transaction.IsValid()) return;
            pendingTransactions.Add(transaction);
        }

        public Block GenerateNewBlock(string minerAddress, string strategy)
        {
            if (string.IsNullOrWhiteSpace(minerAddress))
                throw new ArgumentException("Miner address is required");

            var txToInclude = SelectTransactions(strategy, minerAddress);

            float totalFees = txToInclude.Sum(t => t.Fee);
            float baseReward = 25;
            float rewardAmount = baseReward + totalFees;

            Transaction rewardTx = new Transaction("System", minerAddress, rewardAmount, 0, "SYSTEM", skipSignature: true);
            txToInclude.Add(rewardTx);

            Block previousBlock = Blocks.Last();
            DateTime previousTime = previousBlock.Timestamp;

            // ✅ Change this line to test: 1 for single thread, N for multithread
            int threadCount = Environment.ProcessorCount; // <-- Change to 1 for single-threaded

            var stopwatch = Stopwatch.StartNew();

            Block newBlock = new Block(
                previousBlock.Index + 1,
                DateTime.Now,
                previousBlock.Hash,
                txToInclude,
                Difficulty,
                threadCount
            );

            stopwatch.Stop();

            newBlock.Reward = rewardAmount;
            MiningDurationSeconds = stopwatch.Elapsed.TotalSeconds;
            ThreadCountUsed = threadCount;

            Blocks.Add(newBlock);
            pendingTransactions = pendingTransactions.Except(txToInclude).ToList();

            AdjustDifficulty(previousTime, newBlock.Timestamp);

            return newBlock;
        }

        private List<Transaction> SelectTransactions(string strategy, string minerAddress)
        {
            switch (strategy)
            {
                case "Greedy":
                    return pendingTransactions.OrderByDescending(t => t.Fee).Take(5).ToList();
                case "Altruistic":
                    return pendingTransactions.Take(5).ToList();
                case "Random":
                    return pendingTransactions.OrderBy(_ => Guid.NewGuid()).Take(5).ToList();
                case "Address Preference":
                    return pendingTransactions
                        .OrderByDescending(t => t.SenderAddress == minerAddress || t.RecipientAddress == minerAddress)
                        .ThenByDescending(t => t.Fee)
                        .Take(5).ToList();
                default:
                    return pendingTransactions.Take(5).ToList();
            }
        }

        public string ValidateBlockchain()
        {
            for (int i = 1; i < Blocks.Count; i++)
            {
                var current = Blocks[i];
                var previous = Blocks[i - 1];

                if (current.PreviousHash != previous.Hash)
                    return $"❌ Block {i} has incorrect PreviousHash.";

                if (current.Hash != current.ComputeHash())
                    return $"❌ Block {i} hash doesn't match computed hash.";

                foreach (Transaction tx in current.Transactions)
                {
                    if (!tx.IsValid())
                        return $"❌ Invalid transaction in block {i}.";
                }
            }

            return "✅ Blockchain is valid.";
        }

        public float GetWalletBalance(string address)
        {
            float balance = 0;
            foreach (var block in Blocks)
            {
                foreach (var tx in block.Transactions)
                {
                    if (tx.RecipientAddress == address)
                        balance += tx.Amount;

                    if (tx.SenderAddress == address && tx.SenderAddress != "System")
                        balance -= (tx.Amount + tx.Fee);
                }
            }
            return balance;
        }

        public List<Transaction> GetPendingTransactions()
        {
            return new List<Transaction>(pendingTransactions);
        }

        private void AdjustDifficulty(DateTime previousTime, DateTime currentTime)
        {
            double timeTaken = (currentTime - previousTime).TotalSeconds;

            const int maxDifficulty = 10;
            const int minDifficulty = 1;

            if (timeTaken < TargetBlockTimeSeconds)
            {
                Difficulty = Math.Min(Difficulty + 1, maxDifficulty);
            }
            else if (timeTaken > TargetBlockTimeSeconds * 2)
            {
                Difficulty = Math.Max(Difficulty - 1, minDifficulty);
            }
        }
    }
}