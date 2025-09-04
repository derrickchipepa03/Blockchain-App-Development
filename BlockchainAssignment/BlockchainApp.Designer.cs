using System;
using System.Drawing;
using System.Windows.Forms;

namespace BlockchainAssignment
{
    partial class BlockchainApp
    {
        private System.ComponentModel.IContainer components = null;

        private Button buttonGenerate, buttonReadAll, buttonValidate, buttonPrintBlock;
        private Button buttonCheckBalance, buttonAddTransaction, buttonGenerateWallet, buttonTestSignature;
        private Button buttonFullValidation, buttonReadPending;

        private NumericUpDown numericUpDownBlock;
        private TextBox textBoxSender, textBoxPrivateKey, textBoxRecipient, textBoxAmount, textBoxFee;
        private TextBox textBoxMinerAddress, textBoxAddress;

        private Label labelSender, labelPrivateKey, labelRecipient, labelAmount, labelFee, labelMiner, labelBalanceAddr;

        private ComboBox comboBoxStrategy;
        private Label labelStrategy;

        private RichTextBox richTextBox1;
        private CheckBox checkBoxPoS;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            this.ClientSize = new Size(1000, 770); // Increased height
            this.Text = "Blockchain Wallet App";
            this.BackColor = Color.LightSteelBlue;

            // Output console - increased height
            richTextBox1 = new RichTextBox
            {
                Location = new Point(20, 20),
                Size = new Size(940, 400), // Increased from 280
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Consolas", 10),
                ReadOnly = true
            };

            int offsetY = 430; // Moved everything down from 310

            buttonPrintBlock = CreateButton("Print Block", 20, offsetY, ButtonPrintBlock_Click);
            numericUpDownBlock = new NumericUpDown
            {
                Location = new Point(155, offsetY + 5),
                Size = new Size(60, 22),
                Minimum = 0,
                Maximum = 1000
            };

            buttonReadAll = CreateButton("Read All", 230, offsetY, ButtonReadAll_Click);
            buttonReadPending = CreateButton("Read Pending", 370, offsetY, ButtonReadPending_Click);

            labelSender = CreateLabel("Public Key:", 20, offsetY + 50);
            textBoxSender = CreateTextBox(140, offsetY + 50, 800);

            labelPrivateKey = CreateLabel("Private Key:", 20, offsetY + 80);
            textBoxPrivateKey = CreateTextBox(140, offsetY + 80, 800);

            labelRecipient = CreateLabel("Receiver Key:", 20, offsetY + 110);
            textBoxRecipient = CreateTextBox(140, offsetY + 110, 800);

            labelMiner = CreateLabel("Miner Address:", 20, offsetY + 140);
            textBoxMinerAddress = CreateTextBox(140, offsetY + 140, 800);

            labelBalanceAddr = CreateLabel("Balance Address:", 20, offsetY + 170);
            textBoxAddress = CreateTextBox(140, offsetY + 170, 800);

            labelAmount = CreateLabel("Amount:", 20, offsetY + 200);
            textBoxAmount = CreateTextBox(140, offsetY + 200, 100);

            labelFee = new Label
            {
                Text = "Fee:",
                Location = new Point(280, offsetY + 205),
                Size = new Size(30, 22),
                ForeColor = Color.Black
            };
            textBoxFee = CreateTextBox(310, offsetY + 200, 100);

            comboBoxStrategy = new ComboBox
            {
                Location = new Point(140, offsetY + 240),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxStrategy.Items.AddRange(new string[] { "Greedy", "Altruistic", "Random", "Address Preference" });
            comboBoxStrategy.SelectedIndex = 0;

            checkBoxPoS = new CheckBox
            {
                Text = "Use Proof-of-Stake",
                Location = new Point(370, offsetY + 240),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10),
                Checked = false
            };

            buttonGenerateWallet = CreateButton("Generate Wallet", 20, offsetY + 280, ButtonGenerateWallet_Click);
            buttonTestSignature = CreateButton("Validate Keys", 160, offsetY + 280, ButtonTestSignature_Click);
            buttonCheckBalance = CreateButton("Check Balance", 300, offsetY + 280, ButtonCheckBalance_Click);
            buttonFullValidation = CreateButton("Full Blockchain", 440, offsetY + 280, ButtonFullValidation_Click);
            buttonValidate = CreateButton("Validate", 575, offsetY + 280, ButtonValidateBlockchain_Click);
            buttonGenerate = CreateButton("Generate New Block", 710, offsetY + 280, ButtonGenerate_Click);
            buttonAddTransaction = CreateButton("Create Transaction", 845, offsetY + 280, ButtonAddTransaction_Click);

            this.Controls.AddRange(new Control[]
            {
                richTextBox1, numericUpDownBlock,
                buttonPrintBlock, buttonReadAll, buttonReadPending,
                labelSender, textBoxSender,
                labelPrivateKey, textBoxPrivateKey,
                labelRecipient, textBoxRecipient,
                labelMiner, textBoxMinerAddress,
                labelBalanceAddr, textBoxAddress,
                labelAmount, textBoxAmount,
                labelFee, textBoxFee,
                comboBoxStrategy, checkBoxPoS,
                buttonGenerateWallet, buttonTestSignature,
                buttonCheckBalance, buttonFullValidation,
                buttonValidate, buttonGenerate, buttonAddTransaction
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button CreateButton(string text, int x, int y, EventHandler handler)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(130, 30),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.Click += handler;
            return button;
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(120, 22),
                ForeColor = Color.Black
            };
        }

        private TextBox CreateTextBox(int x, int y, int width, bool readOnly = false)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.Black,
                ReadOnly = readOnly,
                BorderStyle = BorderStyle.FixedSingle,
                ShortcutsEnabled = true
            };
        }
    }
}