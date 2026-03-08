using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;

namespace Ticket_Management
{
    public partial class MovieTheatherCityHallOccupancyPerformer : System.Web.UI.Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        private void LoadMovies()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "SELECT MOVIEID, TITLE FROM MOVIE ORDER BY TITLE";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "TITLE";
                    ddlMovie.DataValueField = "MOVIEID";
                    ddlMovie.DataBind();

                    ddlMovie.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Movie --", ""));
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.CssClass = "text-sm font-medium";

            if (string.IsNullOrEmpty(ddlMovie.SelectedValue))
            {
                lblMessage.Text = "Please select a movie.";
                lblMessage.CssClass = "text-sm font-medium text-red-600";
                gvOccupancy.DataSource = null;
                gvOccupancy.DataBind();
                return;
            }

            LoadOccupancyData(ddlMovie.SelectedValue);
        }

        private void LoadOccupancyData(string movieId)
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    SELECT *
                    FROM
                    (
                        SELECT
                            TH.THEATRECITYHALL,
                            TH.THEATRENAME,
                            M.TITLE AS MOVIE_TITLE,
                            H.HALLNUMBER,
                            H.HALLCAPACITY,
                            COUNT(T.TICKETID) AS PAID_TICKETS,
                            ROUND((COUNT(T.TICKETID) * 100) / TO_NUMBER(H.HALLCAPACITY), 2) AS OCCUPANCY_PERCENTAGE
                        FROM MOVIE M
                        JOIN ""SHOW"" S ON M.MOVIEID = S.MOVIEID
                        JOIN HALL H ON S.HALLID = H.HALLID
                        JOIN THEATRE TH ON H.THEATREID = TH.THEATREID
                        JOIN TICKET T ON S.SHOWID = T.SHOWID
                        JOIN BOOKING B ON T.BOOKINGID = B.BOOKINGID
                        WHERE M.MOVIEID = :MOVIEID
                          AND UPPER(T.TICKETSTATUS) = 'PAID'
                        GROUP BY
                            TH.THEATRECITYHALL,
                            TH.THEATRENAME,
                            M.TITLE,
                            H.HALLNUMBER,
                            H.HALLCAPACITY
                        ORDER BY ROUND((COUNT(T.TICKETID) * 100) / TO_NUMBER(H.HALLCAPACITY), 2) DESC
                    )
                    WHERE ROWNUM <= 3";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":MOVIEID", OracleDbType.Varchar2).Value = movieId;

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvOccupancy.DataSource = dt;
                        gvOccupancy.DataBind();

                        if (dt.Rows.Count > 0)
                        {
                            lblMessage.Text = "Occupancy records loaded successfully.";
                            lblMessage.CssClass = "text-sm font-medium text-green-600";
                        }
                        else
                        {
                            lblMessage.Text = "No paid ticket occupancy records found for the selected movie.";
                            lblMessage.CssClass = "text-sm font-medium text-red-600";
                        }
                    }
                }
            }
        }
    }
}