namespace zd5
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
            this.label1 = new System.Windows.Forms.Label();
            this.labelOriginal = new System.Windows.Forms.Label();
            this.labelShifted = new System.Windows.Forms.Label();
            this.btnShift = new System.Windows.Forms.Button();
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.listBoxOriginal = new System.Windows.Forms.ListBox();
            this.listBoxShifted = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(73, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите 5 чисел";
            // 
            // labelOriginal
            // 
            this.labelOriginal.AutoSize = true;
            this.labelOriginal.BackColor = System.Drawing.Color.Transparent;
            this.labelOriginal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOriginal.ForeColor = System.Drawing.Color.Red;
            this.labelOriginal.Location = new System.Drawing.Point(45, 130);
            this.labelOriginal.Name = "labelOriginal";
            this.labelOriginal.Size = new System.Drawing.Size(136, 16);
            this.labelOriginal.TabIndex = 1;
            this.labelOriginal.Text = "Исходный массив";
            // 
            // labelShifted
            // 
            this.labelShifted.AutoSize = true;
            this.labelShifted.BackColor = System.Drawing.Color.Transparent;
            this.labelShifted.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelShifted.ForeColor = System.Drawing.Color.Red;
            this.labelShifted.Location = new System.Drawing.Point(225, 130);
            this.labelShifted.Name = "labelShifted";
            this.labelShifted.Size = new System.Drawing.Size(146, 16);
            this.labelShifted.TabIndex = 2;
            this.labelShifted.Text = "Сдвинутый массив";
            // 
            // btnShift
            // 
            this.btnShift.BackColor = System.Drawing.Color.DarkSalmon;
            this.btnShift.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShift.ForeColor = System.Drawing.Color.Maroon;
            this.btnShift.Location = new System.Drawing.Point(140, 74);
            this.btnShift.Name = "btnShift";
            this.btnShift.Size = new System.Drawing.Size(164, 40);
            this.btnShift.TabIndex = 3;
            this.btnShift.Text = "Сдвинуть вправо";
            this.btnShift.UseVisualStyleBackColor = false;
            this.btnShift.Click += new System.EventHandler(this.btnShift_Click);
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(247, 40);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(100, 22);
            this.textBoxInput.TabIndex = 4;
            // 
            // listBoxOriginal
            // 
            this.listBoxOriginal.FormattingEnabled = true;
            this.listBoxOriginal.ItemHeight = 16;
            this.listBoxOriginal.Location = new System.Drawing.Point(39, 161);
            this.listBoxOriginal.Name = "listBoxOriginal";
            this.listBoxOriginal.Size = new System.Drawing.Size(172, 116);
            this.listBoxOriginal.TabIndex = 5;
            // 
            // listBoxShifted
            // 
            this.listBoxShifted.FormattingEnabled = true;
            this.listBoxShifted.ItemHeight = 16;
            this.listBoxShifted.Location = new System.Drawing.Point(228, 161);
            this.listBoxShifted.Name = "listBoxShifted";
            this.listBoxShifted.Size = new System.Drawing.Size(172, 116);
            this.listBoxShifted.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::zd5.Properties.Resources._3882f7255dabdbce58e9bee47c62de55;
            this.ClientSize = new System.Drawing.Size(440, 307);
            this.Controls.Add(this.listBoxShifted);
            this.Controls.Add(this.listBoxOriginal);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.btnShift);
            this.Controls.Add(this.labelShifted);
            this.Controls.Add(this.labelOriginal);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelOriginal;
        private System.Windows.Forms.Label labelShifted;
        private System.Windows.Forms.Button btnShift;
        private System.Windows.Forms.TextBox textBoxInput;
        private System.Windows.Forms.ListBox listBoxOriginal;
        private System.Windows.Forms.ListBox listBoxShifted;
    }
}

