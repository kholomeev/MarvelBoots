
namespace WindowsFormsApp.UserControls
{
    partial class OrderProductUserControl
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
            this.manufacturerLabel = new System.Windows.Forms.Label();
            this.sizeLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.photoPictureBox = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.idLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.priceLabel = new System.Windows.Forms.Label();
            this.deleteButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.photoPictureBox)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // manufacturerLabel
            // 
            this.manufacturerLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.manufacturerLabel.Location = new System.Drawing.Point(0, 0);
            this.manufacturerLabel.Name = "manufacturerLabel";
            this.manufacturerLabel.Size = new System.Drawing.Size(454, 33);
            this.manufacturerLabel.TabIndex = 1;
            this.manufacturerLabel.Text = "label1";
            this.manufacturerLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // sizeLabel
            // 
            this.sizeLabel.AutoSize = true;
            this.sizeLabel.Location = new System.Drawing.Point(0, 33);
            this.sizeLabel.Name = "sizeLabel";
            this.sizeLabel.Size = new System.Drawing.Size(35, 13);
            this.sizeLabel.TabIndex = 2;
            this.sizeLabel.Text = "label2";
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(0, 46);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(35, 13);
            this.stockLabel.TabIndex = 3;
            this.stockLabel.Text = "label3";
            // 
            // photoPictureBox
            // 
            this.photoPictureBox.Location = new System.Drawing.Point(20, 20);
            this.photoPictureBox.Name = "photoPictureBox";
            this.photoPictureBox.Size = new System.Drawing.Size(116, 121);
            this.photoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.photoPictureBox.TabIndex = 0;
            this.photoPictureBox.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.deleteButton);
            this.panel1.Controls.Add(this.idLabel);
            this.panel1.Controls.Add(this.totalLabel);
            this.panel1.Location = new System.Drawing.Point(607, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(118, 121);
            this.panel1.TabIndex = 6;
            // 
            // idLabel
            // 
            this.idLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.idLabel.Location = new System.Drawing.Point(77, 105);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(41, 16);
            this.idLabel.TabIndex = 3;
            this.idLabel.Text = "label1";
            this.idLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // totalLabel
            // 
            this.totalLabel.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.totalLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.totalLabel.Location = new System.Drawing.Point(0, 0);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(118, 33);
            this.totalLabel.TabIndex = 2;
            this.totalLabel.Text = "label1";
            this.totalLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.priceLabel);
            this.panel2.Controls.Add(this.manufacturerLabel);
            this.panel2.Controls.Add(this.sizeLabel);
            this.panel2.Controls.Add(this.stockLabel);
            this.panel2.Location = new System.Drawing.Point(147, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(454, 121);
            this.panel2.TabIndex = 7;
            // 
            // priceLabel
            // 
            this.priceLabel.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.priceLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.priceLabel.Location = new System.Drawing.Point(0, 59);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(454, 62);
            this.priceLabel.TabIndex = 4;
            this.priceLabel.Text = "label1";
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.deleteButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteButton.Location = new System.Drawing.Point(0, 49);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(20);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(118, 23);
            this.deleteButton.TabIndex = 4;
            this.deleteButton.Text = "Удалить";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // OrderProductUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.photoPictureBox);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.Name = "OrderProductUserControl";
            this.Size = new System.Drawing.Size(740, 158);
            ((System.ComponentModel.ISupportInitialize)(this.photoPictureBox)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox photoPictureBox;
        private System.Windows.Forms.Label manufacturerLabel;
        private System.Windows.Forms.Label sizeLabel;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Button deleteButton;
    }
}
