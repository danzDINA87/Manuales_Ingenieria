<%@ Page Language="vb" AutoEventWireup="false" CodeFile="index.aspx.vb" Inherits="Index" %>
<!DOCTYPE html>
<html lang="en">
<head>
    <title>Manuales de Producto | DINA</title>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!--===============================================================================================-->
    <link rel="icon" type="image/png" href="source/login/images/icons/favicon.png" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/vendor/bootstrap/css/bootstrap.min.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/fonts/font-awesome-4.7.0/css/font-awesome.min.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/fonts/Linearicons-Free-v1.0.0/icon-font.min.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/vendor/animate/animate.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/vendor/css-hamburgers/hamburgers.min.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/vendor/animsition/css/animsition.min.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/vendor/select2/select2.min.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/vendor/daterangepicker/daterangepicker.css">
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="source/login/css/util.css">
    <link rel="stylesheet" type="text/css" href="source/login/css/main.css">
        <!-- Toastr -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.css" rel="stylesheet" />
    <!--===============================================================================================-->
</head>
<body style="background-color:rgba(255, 255, 255, 0.00);">

    <div class="limiter">
        <!-- Imagen arriba del formulario  hgkjkljkjggfhjhjsdfnksdfs -->

        <div class="container-login100" style="background-image: url('source/login/images/back-ground.svg'); background-color: black;">
            <div class="wrap-login100 p-t-30 p-b-50">

                <div class="login-image-container">
                    <img src="source/login/images/logo.svg" alt="Logo" style="max-width: 350px; border-radius: 10px; padding: 15px;">
                </div>

                <form id="formLogin" runat="server" class="login100-form validate-form p-b-33 p-t-0">
                    <h2 class="login100-form-title">MANUALES DEL PRODUCTO</h2>

                    <div class="wrap-input100 validate-input" data-validate="Enter username">
                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="input100" placeholder="Usuario"></asp:TextBox>
                        <span class="focus-input100" data-placeholder="&#xe82a;"></span>
                    </div>

                    <div class="wrap-input100 validate-input" data-validate="Enter password">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="input100" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
                        <span class="focus-input100" data-placeholder="&#xe80f;"></span>
                    </div>

                    <div class="container-login100-form-btn m-t-32">
                        <asp:Button ID="btnLogin" runat="server" Text="Iniciar Sesion" CssClass="login100-form-btn" OnClick="btnLogin_Click" />
                    </div>

                    <asp:Literal ID="litMensaje" runat="server"></asp:Literal>
                </form>

            </div>
        </div>
    </div>



    <div id="dropDownSelect1"></div>

    <!--==================================================================================sfsdfsdfsd=============-->
    <script src="source/login/vendor/jquery/jquery-3.2.1.min.js"></script>
    <!--===============================================================================================-->
    <script src="source/login/vendor/animsition/js/animsition.min.js"></script>
    <!--===============================================================================================-->
    <script src="source/login/vendor/bootstrap/js/popper.js"></script>
    <script src="source/login/vendor/bootstrap/js/bootstrap.min.js"></script>
    <!--===============================================================================================-->
    <script src="source/login/vendor/select2/select2.min.js"></script>
    <!--===============================================================================================-->
    <script src="source/login/vendor/daterangepicker/moment.min.js"></script>
    <script src="source/login/vendor/daterangepicker/daterangepicker.js"></script>
    <!--===============================================================================================-->
    <script src="source/login/vendor/countdowntime/countdowntime.js"></script>
    <!--===============================================================================================-->
    <script src="source/login/js/main.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.js"></script>



</body>
</html>
