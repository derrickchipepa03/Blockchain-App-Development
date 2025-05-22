using System;
using System.Linq;
using System.Windows.Forms;

namespace BlockchainAssignment
{
    public partial class BlockchainApp : Form
    {
        private Blockchain blockchain;

        public BlockchainApp()
        {
            InitializeComponent();
            blockchain = new Blockchain();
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
                MessageBox.Show(valid ? "✅ Signature VALID" : "❌ Signature INVALID");
            }
            catch
            {
                MessageBox.Show("❌ Signature test failed.");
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
                    richTextBox1.AppendText("✅ Transaction Added: " + transaction.ReadTransaction() + "\n");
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

            Block newBlock = blockchain.GenerateNewBlock(minerAddress, strategy);

            richTextBox1.Text = "🧱 Block Mined:\n" + DisplayBlock(newBlock);
            richTextBox1.AppendText($"\n⛏️ Mined in {blockchain.MiningDurationSeconds:F2}s using {blockchain.ThreadCountUsed} threads.");
        }

        private void ButtonReadAll_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "📚 Full Blockchain:\n";
            foreach (Block block in blockchain.Blocks)
                richTextBox1.AppendText(DisplayBlock(block) + "\n\n");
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
                richTextBox1.AppendText("→ " + tx.ReadTransaction() + "\n");
        }

        private void ButtonValidateBlockchain_Click(object sender, EventArgs e)
        {
            string result = blockchain.ValidateBlockchain();
            richTextBox1.Text = "✅ Blockchain Validation Result:\n" + result;
        }

        private void ButtonFullValidation_Click(object sender, EventArgs e)
        {
            string result = blockchain.ValidateBlockchain();
            MessageBox.Show(result.StartsWith("✅") ? "✅ Full blockchain is valid." : "❌ Blockchain error: " + result);
            richTextBox1.Text = result;
        }

        private void ButtonCheckBalance_Click(object sender, EventArgs e)
        {
            string address = textBoxAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Enter a wallet address.");
                return;
            }

            float balance = blockchain.GetWalletBalance(address);
            richTextBox1.Text = $"💰 Balance for {Truncate(address)}: {balance} coins";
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
            string output = $"Block Index: {block.Index}\n" +
                            $"Timestamp: {block.Timestamp}\n" +
                            $"Previous Hash: {block.PreviousHash}\n" +
                            $"Current Hash: {block.Hash}\n" +
                            $"Nonce: {block.Nonce}\n" +
                            $"Difficulty: {block.Difficulty}\n" +
                            $"Merkle Root: {block.MerkleRoot}\n" +
                            $"Transactions: {block.Transactions.Count}\n\n";

            foreach (Transaction tx in block.Transactions)
                output += $"→ {tx.ReadTransaction()}\n";

            richTextBox1.Text = output;
        }

        private string DisplayBlock(Block block)
        {
            float totalFees = block.Transactions
                .Where(tx => tx.SenderAddress != "System")
                .Sum(tx => tx.Fee);

            float reward = block.Transactions
                .Where(tx => tx.SenderAddress == "System")
                .Sum(tx => tx.Amount);

            return $"🧱 Block {block.Index} | {block.Timestamp}\n" +
                   $"Hash: {Truncate(block.Hash)}\n" +
                   $"Prev: {Truncate(block.PreviousHash)}\n" +
                   $"Merkle Root: {Truncate(block.MerkleRoot)}\n" +
                   $"Txns: {block.Transactions.Count}, Difficulty: {block.Difficulty}, Nonce: {block.Nonce}\n" +
                   $"Fee: {totalFees}, Reward: {reward}";
        }

        private string Truncate(string input)
        {
            return string.IsNullOrEmpty(input)
                ? "N/A"
                : input.Length > 10 ? input.Substring(0, 10) + "..." : input;
        }
    }
}