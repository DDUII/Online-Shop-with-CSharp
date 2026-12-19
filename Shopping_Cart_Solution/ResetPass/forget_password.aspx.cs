using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Salt_Password_Sample;

public partial class forget_password : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            //get the uid number
            var result = System.Web.HttpUtility.ParseQueryString(HttpContext.Current.Request.Url.Query);
            string uid = (result["uid"]);

            if (String.IsNullOrEmpty(uid))
            {
                uid = "NULL";
            }


            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);


            bool exists = false;

            conn.Open();

            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [changerequest] WHERE Id = @uid", conn))
            {
                //checks if the uid exists in the database table
                cmd.Parameters.AddWithValue("@uid", uid);
                exists = (int)cmd.ExecuteScalar() > 0;
            }

            string status = string.Empty;
            string email = string.Empty;
            DateTime datetime = DateTime.MinValue;

            string querystatus = "SELECT * FROM changerequest WHERE Id = @uid";
            SqlCommand changestatus = new SqlCommand(querystatus, conn);
            changestatus.Parameters.AddWithValue("@uid", uid);

            SqlDataReader reader = changestatus.ExecuteReader();

            
            
            while (reader.Read())
            {
                status = reader["used"].ToString();
                email = reader["email"].ToString();
                datetime = Convert.ToDateTime(reader["datetime"]);
            }
            
            reader.Close();
            conn.Close();            
            


            DateTime expireddate = datetime.AddMinutes(60);

            System.Diagnostics.Debug.WriteLine(expireddate);
            System.Diagnostics.Debug.WriteLine("not expired: " + (DateTime.Now < expireddate));
            System.Diagnostics.Debug.WriteLine("exist :" + exists);
            System.Diagnostics.Debug.WriteLine("status :" + status +" "+(status == "N"));
            System.Diagnostics.Debug.WriteLine(((exists) && (status == "N") && (datetime < expireddate)));


            //if the email exists, send an alert
            if ((exists) && (status == "N") && (DateTime.Now < expireddate))
            {

            }

            else
            {
                Response.Redirect("../invalidlink.aspx");
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SunnyCS"].ConnectionString);

        conn.Open();
        var result = System.Web.HttpUtility.ParseQueryString(HttpContext.Current.Request.Url.Query);
        string uid = (result["uid"]);


        string querystatus = "SELECT email FROM changerequest WHERE Id = @uid";
        SqlCommand emailcom = new SqlCommand(querystatus, conn);
        emailcom.Parameters.AddWithValue("@uid", uid);
        string email = emailcom.ExecuteScalar().ToString();

        conn.Close();


        System.Diagnostics.Debug.WriteLine("uid is" +  uid + "email is" + email);

        System.Diagnostics.Debug.WriteLine("pwd = comfirm pwd:" + (pwdtextbox.Value == comfirmpwd.Value));

        if (pwdtextbox.Value == comfirmpwd.Value)
        {

            conn.Open();
            string updatepassword = "UPDATE REGISTRATION SET Password=@password WHERE Email=@email";
            SqlCommand updatepasscom = new SqlCommand(updatepassword, conn);
            string ePass = Hash.ComputeHash(pwdtextbox.Value, "SHA512", null);
            updatepasscom.Parameters.AddWithValue("@password", ePass);
            updatepasscom.Parameters.AddWithValue("@email", email);
            updatepasscom.ExecuteNonQuery();


            System.Diagnostics.Debug.WriteLine(pwdtextbox.Value);
            System.Diagnostics.Debug.WriteLine(ePass);


            //Change Status of changerequest to Y(Used)
            string updatequery = "UPDATE changerequest SET used=@status WHERE Id=@uid";
            SqlCommand updatestatus = new SqlCommand(updatequery, conn);
            updatestatus.Parameters.AddWithValue("@status", "Y");
            updatestatus.Parameters.AddWithValue("@uid", uid);
            updatestatus.ExecuteNonQuery();
            conn.Close();


            //Event Logging Reset Password
            DateTime datetimenow = DateTime.Now;
            string updatelogging = "INSERT INTO eventlogging (event, email, datetime)" + "values (@event, @email, @datetime)";
            SqlCommand logs = new SqlCommand(updatelogging, conn);
            logs.Parameters.AddWithValue("@event", "Resetted Password");
            logs.Parameters.AddWithValue("@email", email);
            logs.Parameters.AddWithValue("@datetime", datetimenow);
            conn.Open();
            logs.ExecuteNonQuery();
            conn.Close();



            Response.Redirect("../home");

        }
        else
        {
            Response.Write("<script>alert('Please enter the correct password');</script>");
        }

    }
}