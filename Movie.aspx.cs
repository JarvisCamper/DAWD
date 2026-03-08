using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace Ticket_Management
{
    public partial class Movie : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"INSERT INTO MOVIE
                                     (MOVIEID, TITLE, DURATION, LANGUAGE, GENRE, RELEASEDATE)
                                     VALUES (:movieId, :title, :duration, :language, :genre, :releaseDate)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":movieId", OracleDbType.Varchar2).Value = txtMovieID.Text.Trim();
                        cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                        cmd.Parameters.Add(":duration", OracleDbType.Varchar2).Value = txtDuration.Text.Trim();
                        cmd.Parameters.Add(":language", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                        cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                        cmd.Parameters.Add(":releaseDate", OracleDbType.Date).Value = Convert.ToDateTime(txtReleaseDate.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.CssClass = "text-sm font-medium text-green-600";
                lblMessage.Text = "Movie inserted successfully.";
                ClearForm();
                LoadMovies();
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

                    string query = @"UPDATE MOVIE
                                     SET TITLE = :title,
                                         DURATION = :duration,
                                         LANGUAGE = :language,
                                         GENRE = :genre,
                                         RELEASEDATE = :releaseDate
                                     WHERE MOVIEID = :movieId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                        cmd.Parameters.Add(":duration", OracleDbType.Varchar2).Value = txtDuration.Text.Trim();
                        cmd.Parameters.Add(":language", OracleDbType.Varchar2).Value = txtLanguage.Text.Trim();
                        cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = txtGenre.Text.Trim();
                        cmd.Parameters.Add(":releaseDate", OracleDbType.Date).Value = Convert.ToDateTime(txtReleaseDate.Text.Trim());
                        cmd.Parameters.Add(":movieId", OracleDbType.Varchar2).Value = txtMovieID.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                            lblMessage.Text = "Movie updated successfully.";
                            ClearForm();
                            LoadMovies();
                        }
                        else
                        {
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                            lblMessage.Text = "Movie not found.";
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
            string movieId = e.CommandArgument.ToString();

            if (e.CommandName == "EditMovie")
            {
                LoadMovieForEdit(movieId);
            }
            else if (e.CommandName == "DeleteMovie")
            {
                DeleteMovie(movieId);
            }
        }

        private void LoadMovieForEdit(string movieId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = "SELECT MOVIEID, TITLE, DURATION, LANGUAGE, GENRE, RELEASEDATE FROM MOVIE WHERE MOVIEID = :movieId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":movieId", OracleDbType.Varchar2).Value = movieId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtMovieID.Text = dr["MOVIEID"].ToString();
                                txtTitle.Text = dr["TITLE"].ToString();
                                txtDuration.Text = dr["DURATION"].ToString();
                                txtLanguage.Text = dr["LANGUAGE"].ToString();
                                txtGenre.Text = dr["GENRE"].ToString();

                                if (dr["RELEASEDATE"] != DBNull.Value)
                                {
                                    txtReleaseDate.Text = Convert.ToDateTime(dr["RELEASEDATE"]).ToString("yyyy-MM-dd");
                                }

                                lblMessage.CssClass = "text-sm font-medium text-amber-600";
                                lblMessage.Text = "Movie loaded. You can now update it.";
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

        private void DeleteMovie(string movieId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = "DELETE FROM MOVIE WHERE MOVIEID = :movieId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":movieId", OracleDbType.Varchar2).Value = movieId;
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                            lblMessage.Text = "Movie deleted successfully.";
                            ClearForm();
                            LoadMovies();
                        }
                        else
                        {
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                            lblMessage.Text = "Movie not found.";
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

        private void LoadMovies()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "SELECT MOVIEID, TITLE, DURATION, LANGUAGE, GENRE, RELEASEDATE FROM MOVIE ORDER BY MOVIEID";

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
            txtMovieID.Text = "";
            txtTitle.Text = "";
            txtDuration.Text = "";
            txtLanguage.Text = "";
            txtGenre.Text = "";
            txtReleaseDate.Text = "";
        }
    }
}