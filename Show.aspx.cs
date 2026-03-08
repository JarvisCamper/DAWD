using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace Ticket_Management
{
    public partial class Show : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                LoadHalls();
                LoadShows();
            }
        }

        private void LoadMovies()
        {
            ddlMovie.Items.Clear();
            ddlMovie.Items.Add(new ListItem("-- Select Movie --", ""));

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();
                string query = "SELECT MOVIEID, TITLE FROM MOVIE ORDER BY TITLE";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string movieId = dr["MOVIEID"].ToString();
                        string title = dr["TITLE"].ToString();

                        ddlMovie.Items.Add(new ListItem(title + " (" + movieId + ")", movieId));
                    }
                }
            }

            ddlMovie.SelectedIndex = 0;
        }

        private void LoadHalls()
        {
            ddlHall.Items.Clear();
            ddlHall.Items.Add(new ListItem("-- Select Hall --", ""));

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();
                string query = @"
                    SELECT H.HALLID,
                           H.HALLNUMBER || ' - ' || T.THEATRENAME || ' (' || T.THEATRECITYHALL || ')' AS HALLDISPLAY
                    FROM HALL H
                    JOIN THEATRE T ON H.THEATREID = T.THEATREID
                    ORDER BY H.HALLNUMBER";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string hallId = dr["HALLID"].ToString();
                        string hallDisplay = dr["HALLDISPLAY"].ToString();

                        ddlHall.Items.Add(new ListItem(hallDisplay, hallId));
                    }
                }
            }

            ddlHall.SelectedIndex = 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                DateTime showDate = Convert.ToDateTime(txtShowDate.Text.Trim());
                DateTime showTime = Convert.ToDateTime(txtShowTime.Text.Trim());

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        INSERT INTO ""SHOW""
                        (SHOWID, MOVIEID, HALLID, SHOWDATE, SHOWTIME, ISPUBLICHOLIDAY, ISNEWRELEASE)
                        VALUES
                        (:showId, :movieId, :hallId, :showDate, :showTime, :isPublicHoliday, :isNewRelease)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;
                        cmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = txtShowID.Text.Trim();
                        cmd.Parameters.Add(":movieId", OracleDbType.Varchar2).Value = ddlMovie.SelectedValue;
                        cmd.Parameters.Add(":hallId", OracleDbType.Varchar2).Value = ddlHall.SelectedValue;
                        cmd.Parameters.Add(":showDate", OracleDbType.Date).Value = showDate;
                        cmd.Parameters.Add(":showTime", OracleDbType.Date).Value = showTime;
                        cmd.Parameters.Add(":isPublicHoliday", OracleDbType.Varchar2).Value = ddlPublicHoliday.SelectedValue;
                        cmd.Parameters.Add(":isNewRelease", OracleDbType.Varchar2).Value = ddlNewRelease.SelectedValue;

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.CssClass = "text-sm font-medium text-green-600";
                lblMessage.Text = "Show inserted successfully.";
                ClearForm();
                LoadMovies();
                LoadHalls();
                LoadShows();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                DateTime showDate = Convert.ToDateTime(txtShowDate.Text.Trim());
                DateTime showTime = Convert.ToDateTime(txtShowTime.Text.Trim());

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        UPDATE ""SHOW""
                        SET MOVIEID = :movieId,
                            HALLID = :hallId,
                            SHOWDATE = :showDate,
                            SHOWTIME = :showTime,
                            ISPUBLICHOLIDAY = :isPublicHoliday,
                            ISNEWRELEASE = :isNewRelease
                        WHERE SHOWID = :showId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;
                        cmd.Parameters.Add(":movieId", OracleDbType.Varchar2).Value = ddlMovie.SelectedValue;
                        cmd.Parameters.Add(":hallId", OracleDbType.Varchar2).Value = ddlHall.SelectedValue;
                        cmd.Parameters.Add(":showDate", OracleDbType.Date).Value = showDate;
                        cmd.Parameters.Add(":showTime", OracleDbType.Date).Value = showTime;
                        cmd.Parameters.Add(":isPublicHoliday", OracleDbType.Varchar2).Value = ddlPublicHoliday.SelectedValue;
                        cmd.Parameters.Add(":isNewRelease", OracleDbType.Varchar2).Value = ddlNewRelease.SelectedValue;
                        cmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = txtShowID.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                            lblMessage.Text = "Show updated successfully.";
                            ClearForm();
                            LoadMovies();
                            LoadHalls();
                            LoadShows();
                        }
                        else
                        {
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                            lblMessage.Text = "Show not found.";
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
            string showId = e.CommandArgument.ToString();

            if (e.CommandName == "EditShow")
            {
                LoadShowForEdit(showId);
            }
            else if (e.CommandName == "DeleteShow")
            {
                DeleteShow(showId);
            }
        }

        private void LoadShowForEdit(string showId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        SELECT SHOWID, MOVIEID, HALLID, SHOWDATE, SHOWTIME, ISPUBLICHOLIDAY, ISNEWRELEASE
                        FROM ""SHOW""
                        WHERE SHOWID = :showId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = showId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtShowID.Text = dr["SHOWID"].ToString();
                                ddlMovie.SelectedValue = dr["MOVIEID"].ToString();
                                ddlHall.SelectedValue = dr["HALLID"].ToString();

                                if (dr["SHOWDATE"] != DBNull.Value)
                                    txtShowDate.Text = Convert.ToDateTime(dr["SHOWDATE"]).ToString("yyyy-MM-dd");

                                if (dr["SHOWTIME"] != DBNull.Value)
                                    txtShowTime.Text = Convert.ToDateTime(dr["SHOWTIME"]).ToString("HH:mm");

                                ddlPublicHoliday.SelectedValue = dr["ISPUBLICHOLIDAY"].ToString();
                                ddlNewRelease.SelectedValue = dr["ISNEWRELEASE"].ToString();

                                lblMessage.CssClass = "text-sm font-medium text-amber-600";
                                lblMessage.Text = "Show loaded. You can now update it.";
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

        private void DeleteShow(string showId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = "DELETE FROM \"SHOW\" WHERE SHOWID = :showId";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":showId", OracleDbType.Varchar2).Value = showId;
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                            lblMessage.Text = "Show deleted successfully.";
                            ClearForm();
                            LoadMovies();
                            LoadHalls();
                            LoadShows();
                        }
                        else
                        {
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                            lblMessage.Text = "Show not found.";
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

        private void LoadShows()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT S.SHOWID,
                           M.TITLE AS MOVIE,
                           H.HALLNUMBER || ' - ' || T.THEATRENAME || ' (' || T.THEATRECITYHALL || ')' AS HALLDISPLAY,
                           TO_CHAR(S.SHOWDATE, 'YYYY-MM-DD') AS SHOWDATE,
                           TO_CHAR(S.SHOWTIME, 'HH:MI AM') AS SHOWTIME,
                           S.ISPUBLICHOLIDAY,
                           S.ISNEWRELEASE
                    FROM ""SHOW"" S
                    JOIN MOVIE M ON S.MOVIEID = M.MOVIEID
                    JOIN HALL H ON S.HALLID = H.HALLID
                    JOIN THEATRE T ON H.THEATREID = T.THEATREID
                    ORDER BY S.SHOWID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtShowID.Text))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please enter Show ID.";
                return false;
            }

            if (ddlMovie.SelectedIndex == 0)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please select a movie.";
                return false;
            }

            if (ddlHall.SelectedIndex == 0)
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please select a hall.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtShowDate.Text))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please select Show Date.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtShowTime.Text))
            {
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                lblMessage.Text = "Please select Show Time.";
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtShowID.Text = "";
            txtShowDate.Text = "";
            txtShowTime.Text = "";
            ddlMovie.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            ddlPublicHoliday.SelectedIndex = 0;
            ddlNewRelease.SelectedIndex = 0;
        }
    }
}