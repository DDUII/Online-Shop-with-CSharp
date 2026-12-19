<%@ Application Language="C#" %>

<%@ Import Namespace="System.Web.Routing" %>
<%@ Import Namespace="System.Data" %>


<script runat="server">

    protected void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup
        RegisterRoutes(RouteTable.Routes);
    }

    static void RegisterRoutes(RouteCollection routes)
    {
        //routes.MapPageRoute("Uniquename", "Name to shown on Adddress bar AND for redirecting", "Physical Path to the page");

        routes.MapPageRoute("insertionskins", "insertionskins", "~/Admin-Insertskins.aspx");
        routes.MapPageRoute("bestseller", "bestseller", "~/BestSeller.aspx");

        routes.MapPageRoute("adminbestseller", "adminbestseller", "~/Admin-BestSeller.aspx");
        routes.MapPageRoute("AdminManageUsers", "AdminManageUsers", "~/Admin-Users.aspx");

        routes.MapPageRoute("AdminOrderSummary", "AdminOrderSummary", "~/Admin-ordersSum.aspx");

        routes.MapPageRoute("AdminAudit", "AdminAudit", "~/Admin-Audit.aspx");

        routes.MapPageRoute("searchL", "searchL", "~/searchL.aspx");
        routes.MapPageRoute("searchB", "searchB", "~/searchB.aspx");
        routes.MapPageRoute("AdminIndex", "AdminIndex", "~/Admin-index.aspx");
        routes.MapPageRoute("home", "home", "~/index.aspx");
        routes.MapPageRoute("homeLogin", "homeLogin", "~/index2.aspx");

        routes.MapPageRoute("Checkout", "Checkout", "~/payment.aspx");
        routes.MapPageRoute("CheckoutL", "CheckoutL", "~/payment2.aspx");

        routes.MapPageRoute("cart", "cart", "~/cart.aspx");
        routes.MapPageRoute("cartL", "cartL", "~/cart2.aspx");

        routes.MapPageRoute("StripesPayment", "StripesPayment", "~/spay.aspx");
        routes.MapPageRoute("StripesPaymentL", "StripesPaymentL", "~/spay2.aspx");

        routes.MapPageRoute("success", "success", "~/successpage.aspx");
        routes.MapPageRoute("success2", "success2", "~/successpage2.aspx");

    }



    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs

    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }

</script>
