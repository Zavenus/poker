namespace poker
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.numericBet = new System.Windows.Forms.NumericUpDown();
            this.btnDeal = new System.Windows.Forms.Button();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lstHand = new System.Windows.Forms.ListBox();
            this.lblResult = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericBet)).BeginInit();
            this.SuspendLayout();
            // 
            // numericBet
            // 
            this.numericBet.Location = new System.Drawing.Point(20, 20);
            this.numericBet.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericBet.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericBet.Name = "numericBet";
            this.numericBet.Size = new System.Drawing.Size(120, 25);
            this.numericBet.TabIndex = 0;
            this.numericBet.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericBet.ValueChanged += new System.EventHandler(this.numericBet_ValueChanged);
            // 
            // btnDeal
            // 
            this.btnDeal.Location = new System.Drawing.Point(160, 18);
            this.btnDeal.Name = "btnDeal";
            this.btnDeal.Size = new System.Drawing.Size(120, 28);
            this.btnDeal.TabIndex = 1;
            this.btnDeal.Text = "押注並發牌";
            this.btnDeal.Click += new System.EventHandler(this.btnDeal_Click);
            // 
            // lblBalance
            // 
            this.lblBalance.Location = new System.Drawing.Point(300, 22);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(200, 24);
            this.lblBalance.TabIndex = 2;
            this.lblBalance.Text = "餘額: 1000";
            // 
            // lstHand
            // 
            this.lstHand.ItemHeight = 15;
            this.lstHand.Location = new System.Drawing.Point(20, 60);
            this.lstHand.Name = "lstHand";
            this.lstHand.Size = new System.Drawing.Size(400, 109);
            this.lstHand.TabIndex = 3;
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(20, 200);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(400, 24);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "結果:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.numericBet);
            this.Controls.Add(this.btnDeal);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.lstHand);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.Text = "Poker";
            ((System.ComponentModel.ISupportInitialize)(this.numericBet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}

