using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Web.UI.DataVisualization.Charting;

public partial class Admin_Charts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ChartData();
            ChartTypes();
        }


    }
    private void ChartTypes()
    {
        foreach (int chartType in Enum.GetValues(typeof(SeriesChartType)))
        {
            ListItem li = new ListItem(Enum.GetName(typeof(SeriesChartType),
                chartType), chartType.ToString());
            DropDownList2.Items.Add(li);
        }
    }

    protected void chartidk(object sender, EventArgs e)
    {
        ChartData();
        this.chartinggraph.Series["data"].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), DropDownList2.SelectedValue);

    }

    private void ChartData()
    {
        string cs = ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString;
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlCommand cmd = new
                SqlCommand("Select totalamount, datetime from ORDERS ORDER BY datetime ASC", con);
            con.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            Series series = chartinggraph.Series["data"];
            while (rdr.Read())
            {
                series.Points.AddXY(rdr["datetime"].ToString(),
                    rdr["totalamount"]);
            }
        }
    }

}
    
