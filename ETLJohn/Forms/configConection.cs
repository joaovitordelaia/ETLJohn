using DevExpress.XtraPrinting.Native.WebClientUIControl;
using ETLJohn.Classes;
using FirebirdSql.Data.FirebirdClient;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ETLJohn.Forms
{
    public partial class configConection : Form
    {
        public static string _path;
        public static string _fileName = "ConfigConnections.json";
        public static string _connectionString = "";
        public static dataBaseGeneric _dataBase = new dataBaseGeneric();

        public configConection()
        {
            _path = Path.GetDirectoryName(Application.ExecutablePath);
            InitializeComponent();
        }

        private void btnCreateConnection_Click(object sender, EventArgs e)
        {
            try 
            {
                string server = txtServer.Text;
                string database = txtDatabaseName.Text;
                string user = txtUser.Text;
                string password = txtPassword.Text;
                string integrated = txtIntegred.Text;


                _dataBase = new dataBaseGeneric(server, database, user, password, integrated);
                CreateBondConnection();
                var json = JsonConvert.SerializeObject(_dataBase);
                File.WriteAllText(Path.Combine(_path, _fileName), json);
                MessageBox.Show("Connection String Created");

            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CreateBondConnection()
        {
            string databaseType = cbSQLtype.SelectedItem.ToString();
            string server = txtServer.Text;
            string database = txtDatabaseName.Text;
            string user = txtUser.Text;
            string password = txtPassword.Text;
            string integrated = txtIntegred.Text;

            _connectionString = CreatingStringConnection(databaseType, server, database, user, password, integrated);

            //_connectionString = $"Data source = {_dataBase.Server};Integrated Security ={_dataBase.IntegratedSecurity} ;Initial Catalog ={_dataBase.Database};User ID ={_dataBase.User};Password={_dataBase.Password};";

        }

        public string CreatingStringConnection(string dbType, string server, string database, string user, string password, string integrated)
        {
            switch(dbType)
            {
                case "SQL Server":
                    return $"Data Source={server};Initial Catalog={database};User ID={user};Password={password};Integrated Security={integrated};";
                case "MySQL":
                    return $"Server={server};Database={database};User={user};Password={password};";
                case "PostgreSQL":
                    return $"Host={server};Database={database};Username={user};Password={password}";
                case "Firebird":
                    return $"Database={database};DataSource={server};User={user};Password={password};";
                default:
                    throw new Exception("Database Invalid");
            }
        }

        public void TestingConnection(string sqlType, string connectionString)
        {
            switch(sqlType)
            {
                case "SQL Server":
                    using (var conn = new SqlConnection(connectionString)) { conn.Open(); }
                    break;
                case "MySQL":
                    using (var conn = new MySqlConnection(connectionString)) { conn.Open(); }
                    break;
                case "PostgreSQL":
                    using (var conn = new NpgsqlConnection(connectionString)) { conn.Open(); }
                    break;
                case "Firebird":
                    using (var conn = new FbConnection(connectionString)) { conn.Open(); }
                    break;
                default:
                    throw new Exception("Database Invalid");
            }
        }


        private void btnTest_Click(object sender, EventArgs e)
        {

            try
            {
                string SQLtype = cbSQLtype.SelectedItem.ToString();
                TestingConnection(SQLtype, _connectionString);
                MessageBox.Show("Worked Very Well!!");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Test Connection Failed \n " + ex.Message);
            }

            //try
            //{
            //    using (SqlConnection connection = new SqlConnection(_connectionString))
            //    {
            //        connection.Open();
            //        MessageBox.Show("Worked Very Well!!");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Test Connection Failed \n " + ex.Message);
            //}
        }
    }
}
