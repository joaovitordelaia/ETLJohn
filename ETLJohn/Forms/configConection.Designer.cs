namespace ETLJohn.Forms
{
    partial class configConection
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
            this.txtServer = new System.Windows.Forms.TextBox();
            this.txtDatabaseName = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtIntegred = new System.Windows.Forms.TextBox();
            this.lbServer = new System.Windows.Forms.Label();
            this.lbDataBase = new System.Windows.Forms.Label();
            this.lbUser = new System.Windows.Forms.Label();
            this.lbPassword = new System.Windows.Forms.Label();
            this.lbSecurity = new System.Windows.Forms.Label();
            this.btnCreateConnection = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.cbSQLtype = new System.Windows.Forms.ComboBox();
            this.lbSQLtypes = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(245, 45);
            this.txtServer.Multiline = true;
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(189, 30);
            this.txtServer.TabIndex = 0;
            // 
            // txtDatabaseName
            // 
            this.txtDatabaseName.Location = new System.Drawing.Point(245, 119);
            this.txtDatabaseName.Multiline = true;
            this.txtDatabaseName.Name = "txtDatabaseName";
            this.txtDatabaseName.Size = new System.Drawing.Size(189, 30);
            this.txtDatabaseName.TabIndex = 1;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(245, 256);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(189, 30);
            this.txtPassword.TabIndex = 3;
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(245, 187);
            this.txtUser.Multiline = true;
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(189, 30);
            this.txtUser.TabIndex = 2;
            // 
            // txtIntegred
            // 
            this.txtIntegred.Location = new System.Drawing.Point(245, 324);
            this.txtIntegred.Multiline = true;
            this.txtIntegred.Name = "txtIntegred";
            this.txtIntegred.Size = new System.Drawing.Size(189, 30);
            this.txtIntegred.TabIndex = 4;
            // 
            // lbServer
            // 
            this.lbServer.AutoSize = true;
            this.lbServer.Location = new System.Drawing.Point(242, 29);
            this.lbServer.Name = "lbServer";
            this.lbServer.Size = new System.Drawing.Size(142, 13);
            this.lbServer.TabIndex = 5;
            this.lbServer.Text = "Servidor (Instancia/Servidor)";
            // 
            // lbDataBase
            // 
            this.lbDataBase.AutoSize = true;
            this.lbDataBase.Location = new System.Drawing.Point(242, 103);
            this.lbDataBase.Name = "lbDataBase";
            this.lbDataBase.Size = new System.Drawing.Size(90, 13);
            this.lbDataBase.TabIndex = 6;
            this.lbDataBase.Text = "Banco de Dados:";
            // 
            // lbUser
            // 
            this.lbUser.AutoSize = true;
            this.lbUser.Location = new System.Drawing.Point(242, 171);
            this.lbUser.Name = "lbUser";
            this.lbUser.Size = new System.Drawing.Size(46, 13);
            this.lbUser.TabIndex = 7;
            this.lbUser.Text = "Usuario:";
            // 
            // lbPassword
            // 
            this.lbPassword.AutoSize = true;
            this.lbPassword.Location = new System.Drawing.Point(242, 240);
            this.lbPassword.Name = "lbPassword";
            this.lbPassword.Size = new System.Drawing.Size(41, 13);
            this.lbPassword.TabIndex = 8;
            this.lbPassword.Text = "Senha:";
            // 
            // lbSecurity
            // 
            this.lbSecurity.AutoSize = true;
            this.lbSecurity.Location = new System.Drawing.Point(242, 308);
            this.lbSecurity.Name = "lbSecurity";
            this.lbSecurity.Size = new System.Drawing.Size(145, 13);
            this.lbSecurity.TabIndex = 9;
            this.lbSecurity.Text = "Segurança (True p/ winAuth)";
            // 
            // btnCreateConnection
            // 
            this.btnCreateConnection.Location = new System.Drawing.Point(70, 402);
            this.btnCreateConnection.Name = "btnCreateConnection";
            this.btnCreateConnection.Size = new System.Drawing.Size(181, 48);
            this.btnCreateConnection.TabIndex = 10;
            this.btnCreateConnection.Text = "Criar Conexão";
            this.btnCreateConnection.UseVisualStyleBackColor = true;
            this.btnCreateConnection.Click += new System.EventHandler(this.btnCreateConnection_Click);
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(288, 402);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(181, 48);
            this.btnTest.TabIndex = 11;
            this.btnTest.Text = "Testar Conexão";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // cbSQLtype
            // 
            this.cbSQLtype.FormattingEnabled = true;
            this.cbSQLtype.Items.AddRange(new object[] {
            "SQL Server",
            "MySQL ",
            "PostgreSQL ",
            "Firebird"});
            this.cbSQLtype.Location = new System.Drawing.Point(21, 54);
            this.cbSQLtype.Name = "cbSQLtype";
            this.cbSQLtype.Size = new System.Drawing.Size(189, 21);
            this.cbSQLtype.TabIndex = 12;
            // 
            // lbSQLtypes
            // 
            this.lbSQLtypes.AutoSize = true;
            this.lbSQLtypes.Location = new System.Drawing.Point(18, 38);
            this.lbSQLtypes.Name = "lbSQLtypes";
            this.lbSQLtypes.Size = new System.Drawing.Size(132, 13);
            this.lbSQLtypes.TabIndex = 13;
            this.lbSQLtypes.Text = "Escolha a Versão do SQL:";
            // 
            // configConection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(521, 481);
            this.Controls.Add(this.lbSQLtypes);
            this.Controls.Add(this.cbSQLtype);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnCreateConnection);
            this.Controls.Add(this.lbSecurity);
            this.Controls.Add(this.lbPassword);
            this.Controls.Add(this.lbUser);
            this.Controls.Add(this.lbDataBase);
            this.Controls.Add(this.lbServer);
            this.Controls.Add(this.txtIntegred);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.txtDatabaseName);
            this.Controls.Add(this.txtServer);
            this.Name = "configConection";
            this.Text = "configConection";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.TextBox txtDatabaseName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtIntegred;
        private System.Windows.Forms.Label lbServer;
        private System.Windows.Forms.Label lbDataBase;
        private System.Windows.Forms.Label lbUser;
        private System.Windows.Forms.Label lbPassword;
        private System.Windows.Forms.Label lbSecurity;
        private System.Windows.Forms.Button btnCreateConnection;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.ComboBox cbSQLtype;
        private System.Windows.Forms.Label lbSQLtypes;
    }
}