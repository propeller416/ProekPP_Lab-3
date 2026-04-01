namespace LR_3_PR
{
    partial class Form3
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.gbRequirements = new System.Windows.Forms.GroupBox();
            this.panelLength = new System.Windows.Forms.Panel();
            this.lblLengthText = new System.Windows.Forms.Label();
            this.lblLengthStatus = new System.Windows.Forms.Label();
            this.panelDigits = new System.Windows.Forms.Panel();
            this.lblDigitsText = new System.Windows.Forms.Label();
            this.lblDigitsStatus = new System.Windows.Forms.Label();
            this.gbStrength = new System.Windows.Forms.GroupBox();
            this.panelStrength = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblStrength = new System.Windows.Forms.Label();
            this.progressStrength = new System.Windows.Forms.ProgressBar();
            this.btnBack = new System.Windows.Forms.Button();
            this.gbInput.SuspendLayout();
            this.gbRequirements.SuspendLayout();
            this.panelLength.SuspendLayout();
            this.panelDigits.SuspendLayout();
            this.gbStrength.SuspendLayout();
            this.panelStrength.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(100, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(207, 17);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Проверка надежности пароля";
            // 
            // gbInput
            // 
            this.gbInput.Controls.Add(this.btnCheck);
            this.gbInput.Controls.Add(this.chkShowPassword);
            this.gbInput.Controls.Add(this.txtPassword);
            this.gbInput.Controls.Add(this.label1);
            this.gbInput.Location = new System.Drawing.Point(50, 70);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(450, 100);
            this.gbInput.TabIndex = 1;
            this.gbInput.TabStop = false;
            this.gbInput.Text = "Ввод пароля";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите пароль:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(140, 27);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 20);
            this.txtPassword.TabIndex = 1;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(140, 55);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(114, 17);
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Показать пароль";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // btnCheck
            // 
            this.btnCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCheck.Location = new System.Drawing.Point(350, 25);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(80, 50);
            this.btnCheck.TabIndex = 3;
            this.btnCheck.Text = "Проверить пароль";
            this.btnCheck.UseVisualStyleBackColor = false;
            // 
            // gbRequirements
            // 
            this.gbRequirements.Controls.Add(this.panelDigits);
            this.gbRequirements.Controls.Add(this.panelLength);
            this.gbRequirements.Location = new System.Drawing.Point(50, 180);
            this.gbRequirements.Name = "gbRequirements";
            this.gbRequirements.Size = new System.Drawing.Size(450, 100);
            this.gbRequirements.TabIndex = 2;
            this.gbRequirements.TabStop = false;
            this.gbRequirements.Text = "Требования к паролю";
            // 
            // panelLength
            // 
            this.panelLength.Controls.Add(this.lblLengthStatus);
            this.panelLength.Controls.Add(this.lblLengthText);
            this.panelLength.Location = new System.Drawing.Point(20, 25);
            this.panelLength.Name = "panelLength";
            this.panelLength.Size = new System.Drawing.Size(400, 30);
            this.panelLength.TabIndex = 0;
            // 
            // lblLengthText
            // 
            this.lblLengthText.AutoSize = true;
            this.lblLengthText.Location = new System.Drawing.Point(10, 5);
            this.lblLengthText.Name = "lblLengthText";
            this.lblLengthText.Size = new System.Drawing.Size(163, 13);
            this.lblLengthText.TabIndex = 0;
            this.lblLengthText.Text = "✓ Длина не менее 8 символов";
            // 
            // lblLengthStatus
            // 
            this.lblLengthStatus.AutoSize = true;
            this.lblLengthStatus.Location = new System.Drawing.Point(350, 5);
            this.lblLengthStatus.Name = "lblLengthStatus";
            this.lblLengthStatus.Size = new System.Drawing.Size(19, 13);
            this.lblLengthStatus.TabIndex = 1;
            this.lblLengthStatus.Text = "❌";
            // 
            // panelDigits
            // 
            this.panelDigits.Controls.Add(this.lblDigitsStatus);
            this.panelDigits.Controls.Add(this.lblDigitsText);
            this.panelDigits.Location = new System.Drawing.Point(20, 60);
            this.panelDigits.Name = "panelDigits";
            this.panelDigits.Size = new System.Drawing.Size(400, 30);
            this.panelDigits.TabIndex = 1;
            // 
            // lblDigitsText
            // 
            this.lblDigitsText.AutoSize = true;
            this.lblDigitsText.Location = new System.Drawing.Point(10, 5);
            this.lblDigitsText.Name = "lblDigitsText";
            this.lblDigitsText.Size = new System.Drawing.Size(121, 13);
            this.lblDigitsText.TabIndex = 0;
            this.lblDigitsText.Text = "✓ Хотя бы одна цифра";
            // 
            // lblDigitsStatus
            // 
            this.lblDigitsStatus.AutoSize = true;
            this.lblDigitsStatus.Location = new System.Drawing.Point(350, 5);
            this.lblDigitsStatus.Name = "lblDigitsStatus";
            this.lblDigitsStatus.Size = new System.Drawing.Size(19, 13);
            this.lblDigitsStatus.TabIndex = 1;
            this.lblDigitsStatus.Text = "❌";
            // 
            // gbStrength
            // 
            this.gbStrength.Controls.Add(this.panelStrength);
            this.gbStrength.Location = new System.Drawing.Point(50, 290);
            this.gbStrength.Name = "gbStrength";
            this.gbStrength.Size = new System.Drawing.Size(450, 100);
            this.gbStrength.TabIndex = 3;
            this.gbStrength.TabStop = false;
            this.gbStrength.Text = "Оценка надёжности";
            // 
            // panelStrength
            // 
            this.panelStrength.Controls.Add(this.progressStrength);
            this.panelStrength.Controls.Add(this.lblStrength);
            this.panelStrength.Controls.Add(this.label2);
            this.panelStrength.Location = new System.Drawing.Point(20, 25);
            this.panelStrength.Name = "panelStrength";
            this.panelStrength.Size = new System.Drawing.Size(400, 60);
            this.panelStrength.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Надёжность пароля:";
            // 
            // lblStrength
            // 
            this.lblStrength.AutoSize = true;
            this.lblStrength.Location = new System.Drawing.Point(180, 5);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(19, 13);
            this.lblStrength.TabIndex = 1;
            this.lblStrength.Text = "——";
            // 
            // progressStrength
            // 
            this.progressStrength.Location = new System.Drawing.Point(20, 30);
            this.progressStrength.Maximum = 2;
            this.progressStrength.Name = "progressStrength";
            this.progressStrength.Size = new System.Drawing.Size(360, 20);
            this.progressStrength.Step = 1;
            this.progressStrength.TabIndex = 2;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBack.Location = new System.Drawing.Point(400, 400);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 30);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Назад в меню";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.gbStrength);
            this.Controls.Add(this.gbRequirements);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form3";
            this.Text = "Проверка надежности пароля";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.gbRequirements.ResumeLayout(false);
            this.panelLength.ResumeLayout(false);
            this.panelLength.PerformLayout();
            this.panelDigits.ResumeLayout(false);
            this.panelDigits.PerformLayout();
            this.gbStrength.ResumeLayout(false);
            this.panelStrength.ResumeLayout(false);
            this.panelStrength.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.GroupBox gbRequirements;
        private System.Windows.Forms.Panel panelDigits;
        private System.Windows.Forms.Panel panelLength;
        private System.Windows.Forms.Label lblLengthStatus;
        private System.Windows.Forms.Label lblLengthText;
        private System.Windows.Forms.Label lblDigitsStatus;
        private System.Windows.Forms.Label lblDigitsText;
        private System.Windows.Forms.GroupBox gbStrength;
        private System.Windows.Forms.Panel panelStrength;
        private System.Windows.Forms.ProgressBar progressStrength;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBack;
    }
}