using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public partial class BestSeller : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //DataSet is an in-memory cache of data retrieved from a data source
        //step 1: create Dataset with a GET method

        DataSet dataadventure = GetDataAdventure();
        DataSet dataaction = GetDataAction();
        DataSet datachill = GetDataChill();
        DataSet datacomputer = get_lol();
        DataSet dataconsole = GetDataConsole();


        //DataSource is used to pull the data from the database and populate them
        //step 8: pull data using DataSource
        Repeater1.DataSource = dataadventure;
        Repeater2.DataSource = dataaction;
        Repeater3.DataSource = datachill;
        Repeater4.DataSource = datacomputer;
        Repeater5.DataSource = dataconsole;



        //step 9: bind the data to the repeater
        Repeater1.DataBind();
        Repeater2.DataBind();
        Repeater3.DataBind();
        Repeater4.DataBind();
        Repeater5.DataBind();
    }

    private DataSet GetDataAdventure()
    {
        //step 2: retrieve connection info from web.config
        string SunnyCS = ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString;

        //step 3: define a connection to the database
        using (SqlConnection conn = new SqlConnection(SunnyCS))
        {
            //step 4: create a command to retrieve data from a table in your database
            SqlDataAdapter cmd = new SqlDataAdapter("SELECT * FROM BS_skins", conn);

            //step 5: create a new DataSet
            DataSet dataadventure = new DataSet();

            //step 6: pass the retrieved data into the newly created Dataset
            cmd.Fill(dataadventure);

            //step 7: return
            return dataadventure;
        }
    }

    private DataSet GetDataAction()
    {
        string SunnyCS = ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(SunnyCS))
        {
            SqlDataAdapter cmd = new SqlDataAdapter("SELECT * FROM BS_var1", conn);
            DataSet dataaction = new DataSet();
            cmd.Fill(dataaction);
            return dataaction;
        }
    }

    private DataSet GetDataChill()
    {
        string SunnyCS = ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(SunnyCS))
        {
            SqlDataAdapter cmd = new SqlDataAdapter("SELECT * FROM BS_var2", conn);
            DataSet datachill = new DataSet();
            cmd.Fill(datachill);
            return datachill;
        }
    }

    private DataSet get_lol()
    {
        string SunnyCS = ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(SunnyCS))
        {
            SqlDataAdapter cmd = new SqlDataAdapter("SELECT * FROM BS_LOL", conn);
            DataSet lolskins = new DataSet();
            cmd.Fill(lolskins);
            return lolskins;
        }
    }

    private DataSet GetDataConsole()
    {
        string SunnyCS = ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(SunnyCS))
        {
            SqlDataAdapter cmd = new SqlDataAdapter("SELECT * FROM BS_mlbb", conn);
            DataSet dataconsole = new DataSet();
            cmd.Fill(dataconsole);
            return dataconsole;
        }
    }
}







