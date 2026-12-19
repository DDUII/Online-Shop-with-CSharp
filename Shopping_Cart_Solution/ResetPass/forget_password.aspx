<%@ Page Language="C#" AutoEventWireup="true" CodeFile="forget_password.aspx.cs" Inherits="forget_password" %>


<head runat="server">
    <title></title>

    <link href="//maxcdn.bootstrapcdn.com/bootstrap/3.3.0/css/bootstrap.min.css" rel="stylesheet">
    <script src="//maxcdn.bootstrapcdn.com/bootstrap/3.3.0/js/bootstrap.min.js"></script>
    <script src="//code.jquery.com/jquery-1.11.1.min.js"></script>

    <style>

        .panel-body{
            width:100%;
            border: 2px solid purple;
        }

    .form-gap {
    padding-top: 80px;
}




.pass_show{position: relative} 

.pass_show .ptxt { 
    position: absolute; 
    top: 50%; 
    right: 10px; 
    z-index: 1; 
    color: #f36c01; 
    margin-top: -10px; 
    cursor: pointer; 
    transition: .3s ease all; 

}


.pass_show .ptxt:hover{
    color: #A020F0;

} 

input[type=submit] {
  background-color: #A020F0;
  color: white;
}

.container1 {
  background-color: #f1f1f1;
      border: 2px solid purple;

}
#message {
  display:none;
  background: #f1f1f1;
  color: #000;
  position: relative;
  padding: 20px;
  margin-top: 10px;
}
#message p {
  padding: 10px 35px;
  font-size: 18px;
}
.valid {
  color: green;
}

.valid:before {
  position: relative;
  left: -35px;
  content: "✔";

}

.invalid {
  color: red;
}

.invalid:before {
  position: relative;
  left: -35px;
  content: "✖";
}


</style>

    <script>
        $(document).ready(function () {
            $('.pass_show').append('<span class="ptxt">Show</span>');
        });


        $(document).on('click', '.pass_show .ptxt', function () {

            $(this).text($(this).text() == "Show" ? "Hide" : "Show");

            $(this).prev().attr('type', function (index, attr) { return attr == 'password' ? 'text' : 'password'; });

        });




    </script>
</head>







 <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.5.0/css/font-awesome.min.css">



<div style="display: flex;align-items: center;justify-content: center;height: 100vh;flex: 1 1 0;align-content: center; background-image: url(/images/background2.jpg);">

  <div style="flex: 1;">
    <!--  reset password HTML code here -->
      <div class="form-gap"></div>
<div class="container">
  <div class="row">
    <div class="col-md-4 col-md-offset-4">
            <div class="panel panel-default">
              <div class="panel-body">
                <div class="text-center">
                  <h3><i class="fa fa-lock fa-4x"></i></h3>
                  <h2 class="text-center">Reset Your Password</h2>
                  <p>Change Your password</p>
                  <div class="panel-body2">

                      <form runat="server">
                          <label>New Password</label>
                          <div class="form-group pass_show">
                              <input type="password" id="pwdtextbox" value="" class="form-control" placeholder="New Password" runat="server" pattern="(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{8,}" />
                          </div>
                          <label>Confirm Password</label>
                          <div class="form-group pass_show">
                              <input type="password" id="comfirmpwd" value="" class="form-control" placeholder="Confirm Password" runat="server" />

                          </div>

                          <asp:CompareValidator
                              ID="CompareValidatorPW"
                              runat="server"
                              ErrorMessage="Passwords do not match."
                              ControlToValidate="comfirmpwd"
                              ControlToCompare="pwdtextbox"
                              Operator="Equal" Type="String"
                              ForeColor="Red">
                          </asp:CompareValidator>
                          <br />

                          <div class="form-group" runat="server">
                              <asp:Button ID="Button1" runat="server" class="btn btn-lg btn-primary btn-block" OnClick="Button1_Click" Text="Reset Password" />
                          </div>
                    </form>
                </div>



                    <input type="hidden" class="hide" name="token" id="token" value="">
                </div>
              </div>
            </div>
    </div>
  </div>
</div>

                                              <div id="message">
                              <p>Password must contain the following:</p>
                              <p id="letter" class="invalid">A <b>lowercase</b> letter</p>
                              <p id="capital" class="invalid">A <b>capital (uppercase)</b> letter</p>
                              <p id="number" class="invalid">A <b>number</b></p>
                              <p id="length" class="invalid">Minimum <b>8 characters</b></p>
                          </div>

  </div>
</div>




 
                    <script>
                        var myInput = document.getElementById("pwdtextbox");
                        var letter = document.getElementById("letter");
                        var capital = document.getElementById("capital");
                        var number = document.getElementById("number");
                        var length = document.getElementById("length");

                        // When the user clicks on the password field, show the message box
                        myInput.onfocus = function () {
                            document.getElementById("message").style.display = "block";
                        }

                        // When the user clicks outside of the password field, hide the message box
                        myInput.onblur = function () {
                            document.getElementById("message").style.display = "none";
                        }

                        // When the user starts to type something inside the password field
                        myInput.onkeyup = function () {
                            // Validate lowercase letters
                            var lowerCaseLetters = /[a-z]/g;
                            if (myInput.value.match(lowerCaseLetters)) {
                                letter.classList.remove("invalid");
                                letter.classList.add("valid");
                            } else {
                                letter.classList.remove("valid");
                                letter.classList.add("invalid");
                            }

                            // Validate capital letters
                            var upperCaseLetters = /[A-Z]/g;
                            if (myInput.value.match(upperCaseLetters)) {
                                capital.classList.remove("invalid");
                                capital.classList.add("valid");
                            } else {
                                capital.classList.remove("valid");
                                capital.classList.add("invalid");
                            }

                            // Validate numbers
                            var numbers = /[0-9]/g;
                            if (myInput.value.match(numbers)) {
                                number.classList.remove("invalid");
                                number.classList.add("valid");
                            } else {
                                number.classList.remove("valid");
                                number.classList.add("invalid");
                            }

                            // Validate length
                            if (myInput.value.length >= 8) {
                                length.classList.remove("invalid");
                                length.classList.add("valid");
                            } else {
                                length.classList.remove("valid");
                                length.classList.add("invalid");
                            }
                        }
                    </script>
</div>
