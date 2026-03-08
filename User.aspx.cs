using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace Ticket_Management
{
    public partial class User : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = "INSERT INTO \"User\" (USERID, USERNAME, ADDRESS, EMAIL) VALUES (:p1, :p2, :p3, :p4)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add("p1", OracleDbType.Varchar2).Value = txtUserID.Text.Trim();
                        cmd.Parameters.Add("p2", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                        cmd.Parameters.Add("p3", OracleDbType.Varchar2).Value = txtAddress.Text.Trim();
                        cmd.Parameters.Add("p4", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.Text = "User inserted successfully.";

                            txtUserID.Text = "";
                            txtUsername.Text = "";
                            txtAddress.Text = "";
                            txtEmail.Text = "";

                            LoadUsers();
                        }
                        else
                        {
                            lblMessage.Text = "Insert failed.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        private void LoadUsers()
        {
            string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "SELECT USERID, USERNAME, ADDRESS, EMAIL FROM \"User\"";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }
    }
}