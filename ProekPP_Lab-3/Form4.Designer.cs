namespace LR_3_PR
{
    partial class Form4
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.gbCtoF = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.btnToFahrenheit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFahrenheitResult = new System.Windows.Forms.Label();
            this.gbFtoC = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnToCelsius = new System.Windows.Forms.Button();
            this.lblCelsiusResult = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.gbCtoF.SuspendLayout();
            this.gbFtoC.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(120, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(187, 17);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Конвертация температуры";
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.btnBack);
            this.panelMain.Controls.Add(this.btnClear);
            this.panelMain.Controls.Add(this.label6);
            this.panelMain.Controls.Add(this.label5);
            this.panelMain.Controls.Add(this.gbFtoC);
            this.panelMain.Controls.Add(this.gbCtoF);
            this.panelMain.Location = new System.Drawing.Point(30, 70);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(480, 330);
            this.panelMain.TabIndex = 1;
            // 
            // gbCtoF
            // 
            this.gbCtoF.Controls.Add(this.lblFahrenheitResult);
            this.gbCtoF.Controls.Add(this.label2);
            this.gbCtoF.Controls.Add(this.btnToFahrenheit);
            this.gbCtoF.Controls.Add(this.txtCelsius);
            this.gbCtoF.Controls.Add(this.label1);
            this.gbCtoF.Location = new System.Drawing.Point(20, 20);
            this.gbCtoF.Name = "gbCtoF";
            this.gbCtoF.Size = new System.Drawing.Size(440, 100);
            this.gbCtoF.TabIndex = 0;
            this.gbCtoF.TabStop = false;
            this.gbCtoF.Text = "Цельсий → Фаренгейт";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Градусы Цельсия:";
            // 
            // txtCelsius
            // 
            this.txtCelsius.Location = new System.Drawing.Point(150, 27);
            this.txtCelsius.Name = "txtCelsius";
            this.txtCelsius.Size = new System.Drawing.Size(100, 20);
            this.txtCelsius.TabIndex = 1;
            // 
            // btnToFahrenheit
            // 
            this.btnToFahrenheit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnToFahrenheit.Location = new System.Drawing.Point(300, 25);
            this.btnToFahrenheit.Name = "btnToFahrenheit";
            this.btnToFahrenheit.Size = new System.Drawing.Size(40, 25);
            this.btnToFahrenheit.TabIndex = 2;
            this.btnToFahrenheit.Text = "→";
            this.btnToFahrenheit.UseVisualStyleBackColor = false;
            this.btnToFahrenheit.Click += new System.EventHandler(this.btnToFahrenheit_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(255, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "°C";
            // 
            // lblFahrenheitResult
            // 
            this.lblFahrenheitResult.AutoSize = true;
            this.lblFahrenheitResult.Location = new System.Drawing.Point(360, 30);
            this.lblFahrenheitResult.Name = "lblFahrenheitResult";
            this.lblFahrenheitResult.Size = new System.Drawing.Size(41, 13);
            this.lblFahrenheitResult.TabIndex = 4;
            this.lblFahrenheitResult.Text = "0.00 °F";
            // 
            // gbFtoC
            // 
            this.gbFtoC.Controls.Add(this.lblCelsiusResult);
            this.gbFtoC.Controls.Add(this.btnToCelsius);
            this.gbFtoC.Controls.Add(this.label4);
            this.gbFtoC.Controls.Add(this.txtFahrenheit);
            this.gbFtoC.Controls.Add(this.label3);
            this.gbFtoC.Location = new System.Drawing.Point(20, 130);
            this.gbFtoC.Name = "gbFtoC";
            this.gbFtoC.Size = new System.Drawing.Size(440, 100);
            this.gbFtoC.TabIndex = 1;
            this.gbFtoC.TabStop = false;
            this.gbFtoC.Text = "Фаренгейт → Цельсий";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Градусы Фаренгейта:";
            // 
            // txtFahrenheit
            // 
            this.txtFahrenheit.Location = new System.Drawing.Point(160, 27);
            this.txtFahrenheit.Name = "txtFahrenheit";
            this.txtFahrenheit.Size = new System.Drawing.Size(100, 20);
            this.txtFahrenheit.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(265, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "°F";
            // 
            // btnToCelsius
            // 
            this.btnToCelsius.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnToCelsius.Location = new System.Drawing.Point(300, 25);
            this.btnToCelsius.Name = "btnToCelsius";
            this.btnToCelsius.Size = new System.Drawing.Size(40, 25);
            this.btnToCelsius.TabIndex = 3;
            this.btnToCelsius.Text = "→";
            this.btnToCelsius.UseVisualStyleBackColor = false;
            // 
            // lblCelsiusResult
            // 
            this.lblCelsiusResult.AutoSize = true;
            this.lblCelsiusResult.Location = new System.Drawing.Point(360, 30);
            this.lblCelsiusResult.Name = "lblCelsiusResult";
            this.lblCelsiusResult.Size = new System.Drawing.Size(42, 13);
            this.lblCelsiusResult.TabIndex = 4;
            this.lblCelsiusResult.Text = "0.00 °C";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 240);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "°F = °C × 9/5 + 32";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(200, 240);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "°C = (°F - 32) × 5/9";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnClear.Location = new System.Drawing.Point(150, 270);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 25);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить всё";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnBack.Location = new System.Drawing.Point(270, 270);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 25);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Назад в меню";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form4";
            this.Text = "Термометр: Конвертация температуры";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.gbCtoF.ResumeLayout(false);
            this.gbCtoF.PerformLayout();
            this.gbFtoC.ResumeLayout(false);
            this.gbFtoC.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.GroupBox gbCtoF;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnToFahrenheit;
        private System.Windows.Forms.GroupBox gbFtoC;
        private System.Windows.Forms.Label lblFahrenheitResult;
        private System.Windows.Forms.Label lblCelsiusResult;
        private System.Windows.Forms.Button btnToCelsius;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
    }
}