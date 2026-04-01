namespace LR_3_PR
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbInput = new System.Windows.Forms.GroupBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbRules = new System.Windows.Forms.GroupBox();
            this.lstRules = new System.Windows.Forms.ListBox();
            this.gbResult = new System.Windows.Forms.GroupBox();
            this.panelResult = new System.Windows.Forms.Panel();
            this.lblFinalAmount = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblOriginalAmount = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.gbInput.SuspendLayout();
            this.gbRules.SuspendLayout();
            this.gbResult.SuspendLayout();
            this.panelResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(120, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(142, 17);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Калькулятор скидок";
            // 
            // gbInput
            // 
            this.gbInput.Controls.Add(this.btnCalculate);
            this.gbInput.Controls.Add(this.txtAmount);
            this.gbInput.Controls.Add(this.label1);
            this.gbInput.Location = new System.Drawing.Point(50, 70);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(400, 100);
            this.gbInput.TabIndex = 1;
            this.gbInput.TabStop = false;
            this.gbInput.Text = "Ввод данных";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCalculate.Location = new System.Drawing.Point(150, 60);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 30);
            this.btnCalculate.TabIndex = 2;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            // 
            // txtAmount
            // 
            this.txtAmount.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtAmount.Location = new System.Drawing.Point(150, 27);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(150, 20);
            this.txtAmount.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Сумма покупки (₽):";
            // 
            // gbRules
            // 
            this.gbRules.Controls.Add(this.lstRules);
            this.gbRules.Location = new System.Drawing.Point(50, 180);
            this.gbRules.Name = "gbRules";
            this.gbRules.Size = new System.Drawing.Size(400, 120);
            this.gbRules.TabIndex = 2;
            this.gbRules.TabStop = false;
            this.gbRules.Text = "Правила скидок";
            // 
            // lstRules
            // 
            this.lstRules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lstRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstRules.FormattingEnabled = true;
            this.lstRules.ItemHeight = 16;
            this.lstRules.Items.AddRange(new object[] {
            "До 1000 ₽ → скидка 0%",
            "От 1000 ₽ до 5000 ₽ → скидка 5%",
            "выше 5000 ₽ → скидка 10%"});
            this.lstRules.Location = new System.Drawing.Point(20, 20);
            this.lstRules.Name = "lstRules";
            this.lstRules.Size = new System.Drawing.Size(360, 68);
            this.lstRules.TabIndex = 0;
            this.lstRules.SelectedIndexChanged += new System.EventHandler(this.lstRules_SelectedIndexChanged);
            // 
            // gbResult
            // 
            this.gbResult.Controls.Add(this.panelResult);
            this.gbResult.Location = new System.Drawing.Point(50, 310);
            this.gbResult.Name = "gbResult";
            this.gbResult.Size = new System.Drawing.Size(400, 80);
            this.gbResult.TabIndex = 3;
            this.gbResult.TabStop = false;
            this.gbResult.Text = "Результат расчета";
            // 
            // panelResult
            // 
            this.panelResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panelResult.Controls.Add(this.lblFinalAmount);
            this.panelResult.Controls.Add(this.lblDiscount);
            this.panelResult.Controls.Add(this.lblOriginalAmount);
            this.panelResult.Location = new System.Drawing.Point(10, 20);
            this.panelResult.Name = "panelResult";
            this.panelResult.Size = new System.Drawing.Size(380, 50);
            this.panelResult.TabIndex = 0;
            // 
            // lblFinalAmount
            // 
            this.lblFinalAmount.AutoSize = true;
            this.lblFinalAmount.Location = new System.Drawing.Point(200, 15);
            this.lblFinalAmount.Name = "lblFinalAmount";
            this.lblFinalAmount.Size = new System.Drawing.Size(65, 13);
            this.lblFinalAmount.TabIndex = 2;
            this.lblFinalAmount.Text = "ИТОГО: 0 ₽";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Location = new System.Drawing.Point(10, 25);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(64, 13);
            this.lblDiscount.TabIndex = 1;
            this.lblDiscount.Text = "Скидка: 0%";
            // 
            // lblOriginalAmount
            // 
            this.lblOriginalAmount.AutoSize = true;
            this.lblOriginalAmount.Location = new System.Drawing.Point(10, 5);
            this.lblOriginalAmount.Name = "lblOriginalAmount";
            this.lblOriginalAmount.Size = new System.Drawing.Size(62, 13);
            this.lblOriginalAmount.TabIndex = 0;
            this.lblOriginalAmount.Text = "Сумма: 0 ₽";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBack.Location = new System.Drawing.Point(350, 400);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 30);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Назад в меню";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.gbResult);
            this.Controls.Add(this.gbRules);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form2";
            this.Text = "Калькулятор скидок";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.gbRules.ResumeLayout(false);
            this.gbResult.ResumeLayout(false);
            this.panelResult.ResumeLayout(false);
            this.panelResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox gbRules;
        private System.Windows.Forms.ListBox lstRules;
        private System.Windows.Forms.GroupBox gbResult;
        private System.Windows.Forms.Panel panelResult;
        private System.Windows.Forms.Label lblFinalAmount;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblOriginalAmount;
        private System.Windows.Forms.Button btnBack;
    }
}