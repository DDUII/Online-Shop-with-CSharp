using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Text;
using System.Data;
using Stripe;
using EllipticCurve;

public partial class Payment : BasePage
{
    public string clientsecret = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCart();

            string newvalue = lbl_TotalPrice2.Text.Replace("$", "").Replace(".", "").Replace(",", "");
            var options = new PaymentIntentCreateOptions
            {
                Amount = long.Parse(newvalue),
                Currency = "sgd",
                PaymentMethodTypes = new List<string>
                {
                    "card",
                },
            };
            StripeConfiguration.ApiKey = "YOUR_STRIPE_SECRET_KEY";
            var service = new PaymentIntentService();
            var paymentIntent = service.Create(options);
            clientsecret = paymentIntent.ClientSecret; ;
        }

        else 
        { 

        }
    }

    protected void LoadCart()
    {

        decimal shipping = 0.0m;
        decimal subtotal = 0.0m;
        decimal total = 0.0m;

        foreach (ShoppingCartItem item in ShoppingCart.Instance.Items)
        {
            subtotal = subtotal + item.TotalPrice;
        }
        if (subtotal < 30 && subtotal > 0)
        {
            shipping = 5.0m;
            total = subtotal + shipping;
        }

        if (subtotal == 0)
        {
            shipping = 0.0m;
        }

        if (subtotal > 30)
        {
            shipping = 0.0m;
            total = subtotal + shipping;
        }

        lbl_TotalPrice.Text = subtotal.ToString("C");
        lbl_TotalPrice2.Text = total.ToString("C");
        lbl_ShippingPrice.Text = shipping.ToString("C");
        lblSS.Text = shipping.ToString("C");
    }

    protected void rbSS_CheckedChanged(object sender, EventArgs e)
    {
        decimal shipping = 0.0m;
        decimal subtotal = 0.0m;
        decimal total = 0.0m;

        foreach (ShoppingCartItem item in ShoppingCart.Instance.Items)
        {
            subtotal = subtotal + item.TotalPrice;
        }
        if (subtotal < 30 && subtotal > 0)
        {
            shipping = 5.0m;
            total = subtotal + shipping;
        }

        if (subtotal == 0)
        {
            shipping = 0.0m;
        }

        if (subtotal > 30)
        {
            shipping = 0.0m;
            total = subtotal + shipping;
        }

        lbl_TotalPrice.Text = subtotal.ToString("C");
        lbl_TotalPrice2.Text = total.ToString("C");
        lbl_ShippingPrice.Text = shipping.ToString("C");
        lblSS.Text = shipping.ToString("C");
    }

    protected void rbES_CheckedChanged(object sender, EventArgs e)
    {
        decimal shipping = 0.0m;
        decimal subtotal = 0.0m;
        decimal total = 0.0m;

        foreach (ShoppingCartItem item in ShoppingCart.Instance.Items)
        {
            subtotal = subtotal + item.TotalPrice;
        }
        if (subtotal < 30 && subtotal > 0 && rbES.Checked == false)
        {
            shipping = 5.0m;
            total = subtotal + shipping;
        }

        if (subtotal == 0 && rbES.Checked == true)
        {
            shipping = 0.0m;
        }

        if (subtotal > 30 && rbES.Checked == false)
        {
            shipping = 0.0m;
            total = subtotal + shipping;
        }

        if (subtotal > 0 && rbES.Checked == true)
        {
            shipping = 9.99m;
            total = subtotal + 9.99m;
        }

        lbl_TotalPrice.Text = subtotal.ToString("C");
        lbl_TotalPrice2.Text = total.ToString("C");
        lbl_ShippingPrice.Text = shipping.ToString("C");
    }


   
}