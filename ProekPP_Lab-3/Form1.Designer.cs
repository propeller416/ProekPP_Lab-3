namespace LR_3_PR
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnTask1 = new System.Windows.Forms.Button();
            this.btnTask2 = new System.Windows.Forms.Button();
            this.btnTask3 = new System.Windows.Forms.Button();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(90, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(197, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Выберите задачу:";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnTask3);
            this.panelButtons.Controls.Add(this.btnTask2);
            this.panelButtons.Controls.Add(this.btnTask1);
            this.panelButtons.Location = new System.Drawing.Point(50, 80);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(300, 150);
            this.panelButtons.TabIndex = 1;
            // 
            // btnTask1
            // 
            this.btnTask1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnTask1.Location = new System.Drawing.Point(20, 20);
            this.btnTask1.Name = "btnTask1";
            this.btnTask1.Size = new System.Drawing.Size(260, 30);
            this.btnTask1.TabIndex = 0;
            this.btnTask1.Text = "Задача 1: Калькулятор скидок";
            this.btnTask1.UseVisualStyleBackColor = false;
            // 
            // btnTask2
            // 
            this.btnTask2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnTask2.Location = new System.Drawing.Point(20, 60);
            this.btnTask2.Name = "btnTask2";
            this.btnTask2.Size = new System.Drawing.Size(260, 30);
            this.btnTask2.TabIndex = 1;
            this.btnTask2.Text = "Задача 2: Проверка пароля";
            this.btnTask2.UseVisualStyleBackColor = false;
            // 
            // btnTask3
            // 
            this.btnTask3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnTask3.Location = new System.Drawing.Point(20, 100);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(260, 30);
            this.btnTask3.TabIndex = 2;
            this.btnTask3.Text = "Задача 3: Термометр";
            this.btnTask3.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(484, 361);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Главное меню";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnTask3;
        private System.Windows.Forms.Button btnTask2;
        private System.Windows.Forms.Button btnTask1;
    }
}

