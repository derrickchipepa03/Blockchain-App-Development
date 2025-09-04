using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace BlockchainAssignment
{
    public class Blockchain
    {
        public List<Block> Blocks { get; private set; }
        public List<Transaction> pendingTransactions;
        public int Difficulty { get; private set; }

        private const double TargetBlockTime = 10.0;
        private const double ToleranceMin = 8.0;
        private const double ToleranceMax = 12.0;
        private const int MinDifficulty = 1;
        private const int MaxDifficulty = 7;

        public Blockchain()
        {
            Blocks = new List<Block> { CreateGenesisBlock() };
            Difficulty = 2; // Initial difficulty
            pendingTransactions = new List<Transaction>();
        }

        private Block CreateGenesisBlock()
        {
            return new Block(0, DateTime.Now, "0", new List<Transaction>(), Difficulty);
        }

        public void AddTransaction(Transaction transaction)
        {
            if (transaction != null && (transaction.SenderAddress == "System" || transaction.IsValid()))
                pendingTransactions.Add(transaction);
        }

        public Block GenerateNewBlock(string minerAddress, string strategy, bool usePoS)
        {
            // Select transactions based on strategy
            var txToInclude = SelectTransactions(strategy, minerAddress);

            // Calculate fees and reward
            float fees = txToInclude.Sum(t => t.Fee);
            float reward = 25 + fees;

            var rewardTx = new Transaction("System", minerAddress, reward, 0, "SYSTEM", true);
            txToInclude.Add(rewardTx);

            Block prev = Blocks.Last();

            // 1. Mine a temporary block to measure time
            Block testBlock = new Block(prev.Index + 1, DateTime.Now, prev.Hash, txToInclude, Difficulty);
            testBlock.MineAndTime(1);
            double miningTime = testBlock.MiningTime;

            // 2. Adjust difficulty based on mining time
            if (miningTime < ToleranceMin && Difficulty < MaxDifficulty)
                Difficulty++;
            else if (miningTime > ToleranceMax && Difficulty > MinDifficulty)
                Difficulty--;

            // 3. Final block with adjusted difficulty
            Block finalBlock = new Block(prev.Index + 1, DateTime.Now, prev.Hash, txToInclude, Difficulty);
            finalBlock.MineAndTime(1);

            finalBlock.BenchmarkSummary = $"⏱️ Mined block in {miningTime:F2}s\n" +
                                          $"🎯 Target: {TargetBlockTime}s | Tolerance: {ToleranceMin}s - {ToleranceMax}s\n" +
                                          $"🧩 Adjusted Difficulty: {Difficulty}";

            Blocks.Add(finalBlock);
            pendingTransactions = pendingTransactions.Except(txToInclude).ToList();
            return finalBlock;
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

        public string ValidateBlockchain()
        {
            for (int i = 1; i < Blocks.Count; i++)
            {
                var curr = Blocks[i];
                var prev = Blocks[i - 1];

                if (curr.PreviousHash != prev.Hash)
                    return $"❌ Block {i} has incorrect PreviousHash.";

                if (curr.Hash != curr.ComputeHash())
                    return $"❌ Block {i} has invalid hash.";
            }

            return "✅ Blockchain is valid.";
        }

        public List<Transaction> GetPendingTransactions() => new List<Transaction>(pendingTransactions);

        private string Truncate(string input)
        {
            return string.IsNullOrEmpty(input)
                ? "N/A"
                : input.Length > 12 ? input.Substring(0, 12) + "..." : input;
        }
    }
}