namespace ETLJohn
{
    partial class menu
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
            this.btnConnectionConfig = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnConnectionConfig
            // 
            this.btnConnectionConfig.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnConnectionConfig.Location = new System.Drawing.Point(163, 182);
            this.btnConnectionConfig.Name = "btnConnectionConfig";
            this.btnConnectionConfig.Size = new System.Drawing.Size(150, 51);
            this.btnConnectionConfig.TabIndex = 0;
            this.btnConnectionConfig.Text = "Configurar Conexão";
            this.btnConnectionConfig.UseVisualStyleBackColor = true;
            this.btnConnectionConfig.Click += new System.EventHandler(this.btnConnectionConfig_Click);
            // 
            // menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(498, 463);
            this.Controls.Add(this.btnConnectionConfig);
            this.Name = "menu";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConnectionConfig;
    }
}

