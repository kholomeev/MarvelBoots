namespace WindowsFormsApp.UserControls
{
    partial class OrderUserControl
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.idLabel = new System.Windows.Forms.Label();
            this.dateLabel = new System.Windows.Forms.Label();
            this.clientLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // idLabel
            // 
            this.idLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.idLabel.Location = new System.Drawing.Point(3, 0);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(41, 16);
            this.idLabel.TabIndex = 3;
            this.idLabel.Text = "label1";
            this.idLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // dateLabel
            // 
            this.dateLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.dateLabel.Location = new System.Drawing.Point(3, 16);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(41, 16);
            this.dateLabel.TabIndex = 4;
            this.dateLabel.Text = "label1";
            this.dateLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // clientLabel
            // 
            this.clientLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.clientLabel.Location = new System.Drawing.Point(3, 32);
            this.clientLabel.Name = "clientLabel";
            this.clientLabel.Size = new System.Drawing.Size(41, 16);
            this.clientLabel.TabIndex = 5;
            this.clientLabel.Text = "label1";
            this.clientLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // statusLabel
            // 
            this.statusLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.statusLabel.Location = new System.Drawing.Point(3, 48);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(41, 16);
            this.statusLabel.TabIndex = 6;
            this.statusLabel.Text = "label1";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.statusLabel);
            this.panel3.Controls.Add(this.clientLabel);
            this.panel3.Controls.Add(this.dateLabel);
            this.panel3.Controls.Add(this.idLabel);
            this.panel3.Location = new System.Drawing.Point(15, 19);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(711, 70);
            this.panel3.TabIndex = 8;
            this.panel3.Click += new System.EventHandler(this.panel3_Click);
            // 
            // OrderUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.Name = "OrderUserControl";
            this.Size = new System.Drawing.Size(740, 158);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label clientLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Panel panel3;
    }
}
