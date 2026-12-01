namespace Наследование_Увайс_3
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
            this.buttonAddDeportament = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonAddDeportament
            // 
            this.buttonAddDeportament.Location = new System.Drawing.Point(145, 89);
            this.buttonAddDeportament.Name = "buttonAddDeportament";
            this.buttonAddDeportament.Size = new System.Drawing.Size(75, 23);
            this.buttonAddDeportament.TabIndex = 0;
            this.buttonAddDeportament.Text = "button1";
            this.buttonAddDeportament.UseVisualStyleBackColor = true;
            this.buttonAddDeportament.Click += new System.EventHandler(this.buttonAddDeportament_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonAddDeportament);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonAddDeportament;
    }
}

