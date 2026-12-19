using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EmailVerify : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["email"] != null)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);
            conn.Open();
            string updateregistration = "UPDATE REGISTRATION SET Verified=@Verified WHERE email=@email";
            SqlCommand regcmd = new SqlCommand(updateregistration, conn);
            regcmd.Parameters.AddWithValue("@Verified", "Yes");
            regcmd.Parameters.AddWithValue("@email", Request.QueryString["email"]);
            regcmd.ExecuteNonQuery();

            // Redirect to desired URL after email verification
            Response.Redirect("http://localhost:10068/home");
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["email"] != null)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);
            conn.Open();
            string updateregistration = "UPDATE REGISTRATION SET Verified=@Verified WHERE email=@email";
            SqlCommand regcmd = new SqlCommand(updateregistration, conn);
            regcmd.Parameters.AddWithValue("@Verified", "Yes");
            regcmd.Parameters.AddWithValue("@email", Request.QueryString["email"]);
            regcmd.ExecuteNonQuery();

            // Redirect to desired URL after email verification
            Response.Redirect("http://localhost:10068/home");
        }

    }
}