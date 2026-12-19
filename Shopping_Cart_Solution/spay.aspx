<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="spay.aspx.cs" Inherits="Payment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!DOCTYPE html>
    <html>
    <head>
        <script src="https://js.stripe.com/v3/"></script>
        <script>

        document.addEventListener("DOMContentLoaded", function() {
        var stripe = Stripe("YOUR_STRIPE_PUBLISHABLE_KEY");


           // Set up elements
           var elements = stripe.elements();
           var cardElement = elements.create('card');
           cardElement.mount('#card-element');



            // When the form is submitted...
               var form = document.getElementById("paymentform");
               form.addEventListener("submit", function(e) {
                 e.preventDefault();

              var name = (document.getElementById("fullname").value)

              //var name = (document.getElementById('<%= txtFirstName.ClientID %>').value)



                 // Tokenize payment details and confirm the payment intent.
                 stripe.confirmCardPayment(
                   "<%= clientsecret %>",
                   {
                     payment_method: {
                       card: cardElement,
                       billing_details: {
                         name:name,
                       }
                     }
                   }
                 ).then(function(result) {
                   if(result.error) {
                     alert(result.error.message);
                   } else {
                     console.log("successful payment!");

                       

                     window.location.href = ("success");


                     //form.submit();

                     //form.prop("action", $(this).data("success"));
                   }
                 })
               });
             });




        </script>
        <title>Payment</title>
        <style>
            .paymentcontainer {
                height: auto;
                width: 60%;
                float: left;
                margin-top: 43px;
                margin-bottom: 43px;
            }

            .topbanner {
                height: 60px;
                width: 100%;
                background-color: #F6DDCC;
                text-align: center;
                font-family: 'Poppins', sans-serif;
                font-size: 15px;
                color: black;
                padding: 5px;
                margin-bottom: 20px;
            }

            .shipping {
                height: 200px;
                width: 100%;
                border: 0.5px solid gray;
                padding: 20px;
            }

            .billing {
                height: 300px;
                width: 100%;
                border: 0.5px solid gray;
                padding: 20px;
            }

            .shippingtxt {
                width: 100%;
                height: 20px;
                border: 0.5px solid !important;
            }

            .rightcontainer {
                height: auto;
                width: 35%;
                float: right;
            }

            .ordersummary {
                width: 100%;
                height: 320px;
                float: right;
                border: 0.7px solid gray;
                margin-top: 43px;
                padding: 20px;
            }

            .checkoutbtn {
                width: 100%;
                height: 55px;
                border: none;
                background-color: #138D75;
                font-family: 'Poppins', sans-serif;
                font-size: 22px;
                text-align: center;
                color: white;
            }

                .checkoutbtn:hover {
                    background-color: #a83287;
                }

            .radiobuttonbox {
                width: 100%;
                height: 150px;
                float: right;
                border: 0.7px solid gray;
                margin-top: 20px;
                margin-bottom: 40px;
                padding: 20px;
            }

            @media only screen and (max-width: 600px) {
                .topbanner {
                    font-size: small;
                    padding: 8px;
                }

                .shippingtxt {
                    width: 100% !important;
                }

                .paymentcontainer {
                    width: 100%;
                    margin: 0;
                }

                .shipping {
                    width: 100%;
                    height: 500px;
                }

                .billing {
                    width: 100%;
                    height: 370px;
                }

                .ordersummary {
                    width: 100%;
                    height: auto;
                    float: left;
                }

                .rightcontainer {
                    width: auto;
                    height: auto;
                }
            }
        </style>
    </head>
    <body>

        <div class="paymentcontainer">
            <div class="topbanner">
                <p>You're just one click away from completing the order!</p>
            </div>

            <div class="shipping">
                <div class="title" style="text-align: left; font-family: 'Playfair Display', serif; font-size: 25px;">
                    Enter your contact information                                                          
                </div>

                <br />


                    <form id="paymentform">
                        <input type="text" id="fullname" name="fullname" placeholder="Name" required/><br><br>

                  <!-- 


                <asp:TextBox ID="txtFirstName" runat="server" CssClass="shippingtxt" PlaceHolder="Name"></asp:TextBox>
                <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator1"
                    runat="server"
                    ErrorMessage="Please enter your name."
                    ControlToValidate="txtFirstName"
                    Font-Size="Small"
                    ForeColor="Red">
                </asp:RequiredFieldValidator>


                <asp:TextBox ID="txtAddress" runat="server" CssClass="shippingtxt" PlaceHolder="Street Address"></asp:TextBox>
                <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator3"
                    runat="server"
                    ErrorMessage="Please enter your address."
                    ControlToValidate="txtAddress"
                    Font-Size="Small"
                    ForeColor="Red">
                </asp:RequiredFieldValidator>


              
                <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="shippingtxt"
                    PlaceHolder="Phone Number" Style="width: 49%; float: right; margin-top: 20px" required></asp:TextBox>
                    -->
            </div>
            <br />

            <div class="billing">
                <div class="title" style="text-align: left; font-family: 'Playfair Display', serif; font-size: 25px;">
                    Enter Card Details Here                                                       
                </div>
                

                
                <hr />

                                    <div id="card-element"> Card information here </div> 
                    <br />
                    <br />
                    <br />
                                <button class="checkoutbtn">Checkout</button>
                </form>




                <!-- 
                <span>Payment Intent ID: <%= clientsecret %></span>

                <asp:TextBox ID="txtCardNo" runat="server" CssClass="shippingtxt" PlaceHolder="Card Number" required></asp:TextBox>
                <asp:TextBox ID="txtNameOnCard" runat="server" CssClass="shippingtxt" PlaceHolder="Name on Card" required></asp:TextBox>
                <asp:TextBox ID="txtExpMonth" runat="server" CssClass="shippingtxt" PlaceHolder="Month of Expiry" Style="width: 49%; float: left" required></asp:TextBox>
                <asp:TextBox ID="txtExpYear" runat="server" CssClass="shippingtxt" PlaceHolder="Year of Expiry" Style="width: 49%; float: right" required></asp:TextBox>
                <asp:TextBox ID="txtSecCode" runat="server" CssClass="shippingtxt" PlaceHolder="Security Code" Style="width: 18%; float: left" required></asp:TextBox>

                    -->
            </div>

        </div>

        <div class="rightcontainer">
            <div class="ordersummary">
                <div class="title" style="text-align: center; font-family: 'Playfair Display', serif; font-size: 25px;">
                    Order Summary 
                </div>

                <div class="detailscript" style="font-family: 'Poppins', sans-serif; font-size: 13px; float: left;">
                    <p>Subtotal</p>
                    <p>Estimated Shipping</p>
                    <p>Estimated Tax</p>
                </div>

                <div class="pricescript" style="font-family: 'Poppins', sans-serif; font-size: 13px; float: right;">
                    <p>
                        <asp:Label ID="lbl_TotalPrice" runat="server" Text="$0.00"></asp:Label>
                    </p>

                    <p>
                        <asp:Label ID="lbl_ShippingPrice" runat="server" Text="$0.00"></asp:Label>
                    </p>

                    <p>$0.00</p>
                </div>

                <div class="checkout" style="width: 100%; float: left; border-top: 0.5px solid black; border-bottom: 0.5px solid black;">
                    <div class="ordertotal" style="font-size: 20px; font-weight: bold;">
                        <p style="float: left;">Order Total:</p>
                        <p style="float: right">
                            <asp:Label ID="lbl_TotalPrice2" runat="server" Text="Label"></asp:Label>
                        </p>
                    </div>
                    <asp:Button ID="btnSubmitOrder"  Text="SUBMIT ORDER" method="post" class="checkoutbtn" OnClick="btnSubmitOrder_Click()" />
                </div>




            </div>


            <div class="radiobuttonbox">
                <div class="title" style="text-align: center; font-family: 'Playfair Display', serif; font-size: 25px;">
                    Shipping Speed                                                     
                </div>
                <br />
                <div id="rb" style="float: left; font-family: 'Poppins', sans-serif; font-size: 13px; padding: 8px;">
                    <asp:RadioButton ID="rbSS" runat="server" AutoPostBack="True" Checked="True" GroupName="Shipping" OnCheckedChanged="rbSS_CheckedChanged" />
                    <asp:Label ID="Label1" runat="server" Text="Standard Shipping 5-7 Days" Font-Size="X-Small" for="rbSS" ></asp:Label>
                    <br />
                    <asp:RadioButton ID="rbES" runat="server" AutoPostBack="True" GroupName="Shipping" OnCheckedChanged="rbES_CheckedChanged" />
                    <asp:Label ID="Label2" runat="server" Text="Expedited Shipping 2-3 Days" Font-Size="X-Small" for="rbES" ></asp:Label>
                </div>

                <div id="rb2" style="float: right; font-family: 'Poppins', sans-serif; font-size: 13px; padding: 8px;">
                    <asp:Label ID="lblSS" runat="server" Text="Label"></asp:Label>
                    <br />
                    <asp:Label ID="lblES" runat="server" Text="$9.99"></asp:Label>
                </div>
            </div>
        </div>
    </body>
    </html>
</asp:Content>
