using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace Ticket_Management
{
    public partial class TheaterCityHallMovie : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheatreCityHalls();
            }
        }

        private void LoadTheatreCityHalls()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "SELECT DISTINCT THEATRECITYHALL FROM THEATRE ORDER BY THEATRECITYHALL";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlTheatreCityHall.DataSource = dt;
                    ddlTheatreCityHall.DataTextField = "THEATRECITYHALL";
                    ddlTheatreCityHall.DataValueField = "THEATRECITYHALL";
                    ddlTheatreCityHall.DataBind();

                    ddlTheatreCityHall.Items.Insert(0, "-- Select Theater City Hall --");
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.CssClass = "text-sm font-medium";

            if (ddlTheatreCityHall.SelectedIndex == 0)
            {
                lblMessage.Text = "Please select a theater city hall.";
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                gvTheatreMovies.DataSource = null;
                gvTheatreMovies.DataBind();
                return;
            }

            LoadTheatreMovies(ddlTheatreCityHall.SelectedValue);
        }

        private void LoadTheatreMovies(string theatreCityHall)
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT 
                        TH.THEATREID,
                        TH.THEATRENAME,
                        TH.THEATRECITY,
                        TH.THEATRECITYHALL,
                        M.MOVIEID,
                        M.TITLE,
                        M.DURATION,
                        M.LANGUAGE,
                        M.GENRE,
                        TO_CHAR(M.RELEASEDATE, 'YYYY-MM-DD') AS RELEASEDATE,
                        S.SHOWID,
                        TO_CHAR(S.SHOWDATE, 'YYYY-MM-DD') AS SHOWDATE,
                        S.SHOWTIME,
                        S.ISPUBLICHOLIDAY,
                        S.ISNEWRELEASE,
                        H.HALLNUMBER
                    FROM THEATRE TH
                    JOIN HALL H ON TH.THEATREID = H.THEATREID
                    JOIN ""SHOW"" S ON H.HALLID = S.HALLID
                    JOIN MOVIE M ON S.MOVIEID = M.MOVIEID
                    WHERE TH.THEATRECITYHALL = :THEATRECITYHALL
                    ORDER BY S.SHOWDATE, S.SHOWTIME";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":THEATRECITYHALL", theatreCityHall);

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvTheatreMovies.DataSource = dt;
                        gvTheatreMovies.DataBind();

                        if (dt.Rows.Count > 0)
                        {
                            lblMessage.Text = "Movie and showtime records loaded successfully.";
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                        }
                        else
                        {
                            lblMessage.Text = "No records found for the selected theater city hall.";
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                        }
                    }
                }
            }
        }
    }
}