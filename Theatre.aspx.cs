using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace Ticket_Management
{
    public partial class Theatre : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheatres();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"INSERT INTO THEATRE
                                     (THEATREID, THEATRENAME, THEATRECITY, THEATRECITYHALL)
                                     VALUES (:theatreId, :theatreName, :theatreCity, :theatreCityHall)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":theatreId", OracleDbType.Varchar2).Value = txtTheatreID.Text.Trim();
                        cmd.Parameters.Add(":theatreName", OracleDbType.Varchar2).Value = txtTheatreName.Text.Trim();
                        cmd.Parameters.Add(":theatreCity", OracleDbType.Varchar2).Value = txtTheatreCity.Text.Trim();
                        cmd.Parameters.Add(":theatreCityHall", OracleDbType.Varchar2).Value = txtTheatreCityHall.Text.Trim();

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.CssClass = "text-sm font-medium text-green-600";
                lblMessage.Text = "Theatre inserted successfully.";
                ClearForm();
                LoadTheatres();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"UPDATE THEATRE
                                     SET THEATRENAME = :theatreName,
                                         THEATRECITY = :theatreCity,
                                         THEATRECITYHALL = :theatreCityHall
                                     WHERE THEATREID = :theatreId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":theatreName", OracleDbType.Varchar2).Value = txtTheatreName.Text.Trim();
                        cmd.Parameters.Add(":theatreCity", OracleDbType.Varchar2).Value = txtTheatreCity.Text.Trim();
                        cmd.Parameters.Add(":theatreCityHall", OracleDbType.Varchar2).Value = txtTheatreCityHall.Text.Trim();
                        cmd.Parameters.Add(":theatreId", OracleDbType.Varchar2).Value = txtTheatreID.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                            lblMessage.Text = "Theatre updated successfully.";
                            ClearForm();
                            LoadTheatres();
                        }
                        else
                        {
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                            lblMessage.Text = "Theatre not found.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Text = "";
        }

        protected void GridView1_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            string theatreId = e.CommandArgument.ToString();

            if (e.CommandName == "EditTheatre")
            {
                LoadTheatreForEdit(theatreId);
            }
            else if (e.CommandName == "DeleteTheatre")
            {
                DeleteTheatre(theatreId);
            }
        }

        private void LoadTheatreForEdit(string theatreId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"SELECT THEATREID, THEATRENAME, THEATRECITY, THEATRECITYHALL
                                     FROM THEATRE
                                     WHERE THEATREID = :theatreId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":theatreId", OracleDbType.Varchar2).Value = theatreId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtTheatreID.Text = dr["THEATREID"].ToString();
                                txtTheatreName.Text = dr["THEATRENAME"].ToString();
                                txtTheatreCity.Text = dr["THEATRECITY"].ToString();
                                txtTheatreCityHall.Text = dr["THEATRECITYHALL"].ToString();

                                lblMessage.CssClass = "text-sm font-medium text-amber-600";
                                lblMessage.Text = "Theatre loaded. You can now update it.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        private void DeleteTheatre(string theatreId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = "DELETE FROM THEATRE WHERE THEATREID = :theatreId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":theatreId", OracleDbType.Varchar2).Value = theatreId;
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                            lblMessage.Text = "Theatre deleted successfully.";
                            ClearForm();
                            LoadTheatres();
                        }
                        else
                        {
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                            lblMessage.Text = "Theatre not found.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        private void LoadTheatres()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"SELECT THEATREID, THEATRENAME, THEATRECITY, THEATRECITYHALL
                                 FROM THEATRE
                                 ORDER BY THEATREID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }

        private void ClearForm()
        {
            txtTheatreID.Text = "";
            txtTheatreName.Text = "";
            txtTheatreCity.Text = "";
            txtTheatreCityHall.Text = "";
        }
    }
}