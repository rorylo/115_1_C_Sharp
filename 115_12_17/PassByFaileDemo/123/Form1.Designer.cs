namespace _123
{
    partial class Form1
    {
        private System.Windows.Forms.Label lblOriginalValue;
        private System.Windows.Forms.TextBox txtOriginalValue;
        private System.Windows.Forms.Label lblModifiedValue;
        private System.Windows.Forms.Label lblOutputValue;
        private System.Windows.Forms.Label lblModifyingValue;
        private System.Windows.Forms.Label lblModifyingValueContent;
        private System.Windows.Forms.Button btnStart;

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
            this.lblOriginalValue = new System.Windows.Forms.Label();
            this.txtOriginalValue = new System.Windows.Forms.TextBox();
            this.lblModifiedValue = new System.Windows.Forms.Label();
            this.lblOutputValue = new System.Windows.Forms.Label();
            this.lblModifyingValue = new System.Windows.Forms.Label();
            this.lblModifyingValueContent = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.Exit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOriginalValue
            // 
            this.lblOriginalValue.AutoSize = true;
            this.lblOriginalValue.Location = new System.Drawing.Point(44, 80);
            this.lblOriginalValue.Name = "lblOriginalValue";
            this.lblOriginalValue.Size = new System.Drawing.Size(98, 18);
            this.lblOriginalValue.TabIndex = 0;
            this.lblOriginalValue.Text = "原本的值：";
            // 
            // txtOriginalValue
            // 
            this.txtOriginalValue.Location = new System.Drawing.Point(216, 77);
            this.txtOriginalValue.Name = "txtOriginalValue";
            this.txtOriginalValue.Size = new System.Drawing.Size(283, 29);
            this.txtOriginalValue.TabIndex = 1;
            // 
            // lblModifiedValue
            // 
            this.lblModifiedValue.AutoSize = true;
            this.lblModifiedValue.Location = new System.Drawing.Point(44, 160);
            this.lblModifiedValue.Name = "lblModifiedValue";
            this.lblModifiedValue.Size = new System.Drawing.Size(134, 18);
            this.lblModifiedValue.TabIndex = 2;
            this.lblModifiedValue.Text = "修改過後的值：";
            // 
            // lblOutputValue
            // 
            this.lblOutputValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOutputValue.Location = new System.Drawing.Point(216, 141);
            this.lblOutputValue.Name = "lblOutputValue";
            this.lblOutputValue.Size = new System.Drawing.Size(283, 48);
            this.lblOutputValue.TabIndex = 3;
            // 
            // lblModifyingValue
            // 
            this.lblModifyingValue.AutoSize = true;
            this.lblModifyingValue.Location = new System.Drawing.Point(44, 240);
            this.lblModifyingValue.Name = "lblModifyingValue";
            this.lblModifyingValue.Size = new System.Drawing.Size(116, 18);
            this.lblModifyingValue.TabIndex = 4;
            this.lblModifyingValue.Text = "修改中的值：";
            // 
            // lblModifyingValueContent
            // 
            this.lblModifyingValueContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModifyingValueContent.Location = new System.Drawing.Point(216, 221);
            this.lblModifyingValueContent.Name = "lblModifyingValueContent";
            this.lblModifyingValueContent.Size = new System.Drawing.Size(283, 48);
            this.lblModifyingValueContent.TabIndex = 5;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(216, 302);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(161, 57);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "開始";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(433, 302);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(161, 57);
            this.Exit.TabIndex = 7;
            this.Exit.Text = "離開";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblModifyingValueContent);
            this.Controls.Add(this.lblModifyingValue);
            this.Controls.Add(this.lblOutputValue);
            this.Controls.Add(this.lblModifiedValue);
            this.Controls.Add(this.txtOriginalValue);
            this.Controls.Add(this.lblOriginalValue);
            this.Name = "Form1";
            this.Text = "傳值示範";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Exit;
    }
}

