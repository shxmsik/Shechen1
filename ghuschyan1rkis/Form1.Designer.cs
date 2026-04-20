namespace Shechen1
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
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.userControl22 = new Shechen1.UserControl2();
            this.userControl21 = new Shechen1.UserControl2();
            this.SuspendLayout();
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(34, 69);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(46, 339);
            this.button4.TabIndex = 5;
            this.button4.Text = "<";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(1101, 69);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(46, 339);
            this.button5.TabIndex = 8;
            this.button5.Text = ">";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // userControl22
            // 
            this.userControl22.Location = new System.Drawing.Point(553, 60);
            this.userControl22.Name = "userControl22";
            this.userControl22.Size = new System.Drawing.Size(488, 485);
            this.userControl22.TabIndex = 10;
            // 
            // userControl21
            // 
            this.userControl21.Location = new System.Drawing.Point(114, 60);
            this.userControl21.Name = "userControl21";
            this.userControl21.Size = new System.Drawing.Size(488, 485);
            this.userControl21.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1185, 527);
            this.Controls.Add(this.userControl22);
            this.Controls.Add(this.userControl21);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Click += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private UserControl2 userControl21;
        private UserControl2 userControl22;
    }
}

