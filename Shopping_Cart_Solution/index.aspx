<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!DOCTYPE html>
    <html>
    <head>
        <title>Caonima Skins</title>
        <link rel="stylesheet" type="text/css" href="/assets/css/index.css" />
    </head>
    <body>


        <br />
       <%-- <br />--%>
        <%--<div class="bookcontainer">
            <div class="zoneA">
                Caonima's TOP PICKS<br />
                <asp:Button ID="Button1" runat="server" Text="VIEW NOW" CssClass="bcbtn" />
            </div>
            <div class="zoneB"></div>
            <!-- <div class="zoneC"></div>-->
            <div class="zoneD"></div>
            <div class="zoneE" style ="background-size:auto;"></div>
            <div class="zoneA">
                Caonima's TOP PICKS<br />
                <asp:Button ID="btnIndexBS" runat="server" Text="VIEW NOW" CssClass="bcbtn" />
            </div>
        </div>--%>

<%--<hr />--%>


     <%--   <br />--%>

        <%--database driven carousel--%>
        <div class="slideshow-container">
            <asp:Repeater ID="Repeater1" runat="server">
                <ItemTemplate>
                    <div class="mySlides fade">
                        <asp:Image ID="Image1" runat="server" ImageUrl='<%#Eval("images")%>' Style="width: 100%"  Height="600px"/>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <a class="prev" onclick="plusSlides(-1)">&#10094;</a>
            <a class="next" onclick="plusSlides(1)">&#10095;</a>

        </div>

   
        <br />
        <div class="titletext">
            Hot Selling Launches
        </div>
        <br />
        <div class="bookcontainer2">
            <div class="zoneF"></div>
            <div class="zoneG"></div>
            <div class="zoneH"></div>
            <div class="zoneI"></div>
            <div class="zoneJ"></div>
            <div class="zoneK"></div>
            <div class="zoneL"></div>
            <div class="zoneM"></div>
            <div class="zoneN"></div>
            <div class="zoneO"></div>
        </div>



    <div class="titletext">
        Limited edition skins
    </div>


    <br />

    <div class="grid-container">
      <div class="grid-item">
        <img class="grid-image" src="images/dota20.jpg" alt="Image 1">
      </div>
      <div class="grid-item">
        <img class="grid-image" src="images/dota25.jpg" alt="Image 2">
      </div>
                  <div class="grid-item">
        <img class="grid-image" src="images/dota32.jpg" alt="Image 2">
      </div>
  
      <div class="grid-item">
        <img class="grid-image" src="images/dota23.jpg" alt="Image 3">
      </div>
      <div class="grid-item">
        <img class="grid-image" src="images/dota20.jpg" alt="Image 4">
      </div>
      <div class="grid-item">
        <img class="grid-image" src="images/dota31.jpg" alt="Image 5">
      </div>

    <div class="grid-item">
        <img class="grid-image" src="images/dota32.jpg" alt="Image 3">
      </div>
      <div class="grid-item">
        <img class="grid-image" src="images/dota29.png" alt="Image 4">
      </div>
      <div class="grid-item">
        <img class="grid-image" src="images/dota14.jpg" alt="Image 5">
      </div>
    </div>
<br />


        <div class="titletext">
             Trending Skins
        </div>


<div class="grid-container2">
  <div class="grid-item">
    <img class="grid-image" src="images/dota9.png" alt="Image 1">
  </div>
  <div class="grid-item">
    <img class="grid-image" src="images/dota14.jpg" alt="Image 2">
  </div>
  <div class="grid-item">
    <img class="grid-image" src="images/dota11.jpg" alt="Image 2">
  </div>
 

</div>

        <br />
        <br />



        <br />
        <br />
          <script>
              var slideIndex = 1;
              showSlides(slideIndex);

              function plusSlides(n) {
                  showSlides(slideIndex += n);
              }

              function currentSlide(n) {
                  showSlides(slideIndex = n);
              }

              function showSlides(n) {
                  var i;
                  var slides = document.getElementsByClassName("mySlides");
                  var dots = document.getElementsByClassName("dot");
                  if (n > slides.length) { slideIndex = 1 }
                  if (n < 1) { slideIndex = slides.length }
                  for (i = 0; i < slides.length; i++) {
                      slides[i].style.display = "none";
                  }
                  for (i = 0; i < dots.length; i++) {
                      dots[i].className = dots[i].className.replace(" active", "");
                  }
                  slides[slideIndex - 1].style.display = "block";
                  dots[slideIndex - 1].className += " active";
              }
          </script>

    </body>
    </html>
</asp:Content>