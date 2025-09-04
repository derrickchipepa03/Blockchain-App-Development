using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace BlockchainAssignment
{
    public partial class BlockchainApp : Form
    {
        private Blockchain blockchain;

        public BlockchainApp()
        {
            InitializeComponent();
            blockchain = new Blockchain();
            richTextBox1.Text = "New Blockchain Initialised!\n";
            comboBoxStrategy.SelectedIndex = 0;
        }

        private void ButtonGenerateWallet_Click(object sender, EventArgs e)
        {
            Wallet wallet = new Wallet();
            textBoxSender.Text = wallet.PublicID;
            textBoxPrivateKey.Text = wallet.GetPrivateKey();
            textBoxMinerAddress.Text = wallet.PublicID;
        }

        private void ButtonTestSignature_Click(object sender, EventArgs e)
        {
            string senderAddress = textBoxSender.Text.Trim();
            string recipientAddress = textBoxRecipient.Text.Trim();
            string privateKey = textBoxPrivateKey.Text.Trim();
            string data = senderAddress + recipientAddress + textBoxAmount.Text + textBoxFee.Text;

            try
            {
                Wallet wallet = new Wallet();
                string signature = wallet.CreateSignature(data, privateKey);
                bool valid = Wallet.ValidateSignature(senderAddress, data, signature);

                richTextBox1.Text = valid ? "✅ Keys are valid\n" : "❌ Keys are invalid\n";
            }
            catch
            {
                richTextBox1.Text = "❌ Signature test failed.\n";
            }
        }

        private void ButtonAddTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                string senderAddress = textBoxSender.Text.Trim();
                string recipientAddress = textBoxRecipient.Text.Trim();
                string privateKey = textBoxPrivateKey.Text.Trim();
                float amount = float.Parse(textBoxAmount.Text.Trim());
                float fee = float.Parse(textBoxFee.Text.Trim());

                Transaction transaction = new Transaction(senderAddress, recipientAddress, amount, fee, privateKey);

                if (transaction.IsValid())
                {
                    blockchain.AddTransaction(transaction);
                    richTextBox1.AppendText($"{DateTime.Now:T} ✅ Transaction Added:\n" + transaction.ReadTransaction() + "\n");
                }
                else
                {
                    MessageBox.Show("❌ Invalid signature.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠ Error adding transaction: " + ex.Message);
            }
        }

        private void ButtonGenerate_Click(object sender, EventArgs e)
        {
            string minerAddress = textBoxMinerAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(minerAddress))
            {
                MessageBox.Show("Enter a miner address.");
                return;
            }

            string strategy = comboBoxStrategy.SelectedItem?.ToString() ?? "Greedy";
            bool usePoS = checkBoxPoS.Checked;

            Block newBlock = blockchain.GenerateNewBlock(minerAddress, strategy, usePoS);

            richTextBox1.Text = "🧱 New Block Mined:\n\n";
            richTextBox1.AppendText(DisplayBlock(newBlock));
            richTextBox1.AppendText("\n" + newBlock.BenchmarkSummary); // Display benchmarking info
        }

        private void ButtonReadAll_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "📚 Full Blockchain:\n\n";

            foreach (Block block in blockchain.Blocks)
            {
                richTextBox1.AppendText(DisplayBlock(block));
                richTextBox1.AppendText("\n");
            }

            richTextBox1.AppendText($"\nTotal Blocks: {blockchain.Blocks.Count}\n");
        }

        private void ButtonReadPending_Click(object sender, EventArgs e)
        {
            var pending = blockchain.GetPendingTransactions();
            richTextBox1.Text = "📥 Pending Transactions:\n";

            if (pending.Count == 0)
            {
                richTextBox1.AppendText("No pending transactions.\n");
                return;
            }

            foreach (var tx in pending)
                richTextBox1.AppendText(tx.ReadTransaction() + "\n");
        }

        private void ButtonPrintBlock_Click(object sender, EventArgs e)
        {
            int index = (int)numericUpDownBlock.Value;

            if (index < 0 || index >= blockchain.Blocks.Count)
            {
                MessageBox.Show("Invalid block index.");
                return;
            }

            Block block = blockchain.Blocks[index];
            richTextBox1.Text = DisplayBlock(block);
        }

        private void ButtonCheckBalance_Click(object sender, EventArgs e)
        {
            string address = textBoxAddress.Text.Trim();

            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Please enter an address.");
                return;
            }

            float balance = blockchain.GetWalletBalance(address);

            richTextBox1.Text = $"Address: {Truncate(address)}\nBalance: {balance} AssignmentCoin\n\n";

            var transactions = blockchain.Blocks
                .SelectMany(b => b.Transactions)
                .Where(tx => tx.SenderAddress == address || tx.RecipientAddress == address)
                .ToList();

            if (transactions.Count == 0)
            {
                richTextBox1.AppendText("No transactions found. This address has no funds.");
            }
            else
            {
                foreach (var tx in transactions)
                    richTextBox1.AppendText(tx.ReadTransaction() + "\n");
            }
        }

        private void ButtonValidateBlockchain_Click(object sender, EventArgs e)
        {
            string result = blockchain.ValidateBlockchain();
            richTextBox1.Text = "✅ Blockchain Validation Result:\n" + result;
        }

        private void ButtonFullValidation_Click(object sender, EventArgs e)
        {
            string result = blockchain.ValidateBlockchain();
            MessageBox.Show(result.StartsWith("✅") ? "✅ Blockchain is valid." : "❌ Blockchain error:\n" + result);
            richTextBox1.Text = result;
        }

        private string DisplayBlock(Block block)
        {
            float reward = block.Transactions
                .Where(tx => tx.SenderAddress == "System")
                .Sum(tx => tx.Amount);

            float fees = block.Transactions
                .Where(tx => tx.SenderAddress != "System")
                .Sum(tx => tx.Fee);

            return $"Block Index: {block.Index}       Timestamp: {block.Timestamp}\n" +
                   $"Previous Hash: {block.PreviousHash}\n" +
                   $"Current Hash: {block.Hash}\n" +
                   $"Nonce: {block.Nonce}\n" +
                   $"Difficulty: {block.Difficulty}\n" +
                   $"Merkle Root: {block.MerkleRoot}\n" +
                   $"Reward: {reward - fees}        Fees: {fees}\n" +
                   $"Total Reward: {reward}\n" +
                   $"Transactions: {block.Transactions.Count}\n\n" +
                   string.Join("\n", block.Transactions.Select(tx => tx.ReadTransaction())) + "\n";
        }

        private string Truncate(string input)
        {
            return string.IsNullOrEmpty(input)
                ? "N/A"
                : input.Length > 60 ? input.Substring(0, 60) + "..." : input;
        }
    }
}