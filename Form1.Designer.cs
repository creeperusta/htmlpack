namespace htmlpack
{
    partial class Form1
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
            this.datashow = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // datashow
            // 
            this.datashow.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.datashow.ForeColor = System.Drawing.Color.Crimson;
            this.datashow.Location = new System.Drawing.Point(277, 243);
            this.datashow.Name = "datashow";
            this.datashow.Size = new System.Drawing.Size(230, 76);
            this.datashow.TabIndex = 0;
            this.datashow.Text = "data show";
            this.datashow.UseVisualStyleBackColor = true;
            this.datashow.Click += new System.EventHandler(this.datashow_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.datashow);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button datashow;
    }
}

