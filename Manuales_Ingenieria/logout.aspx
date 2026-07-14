<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="logout.aspx.vb" Inherits="Manuales_Ingenieria.logout" %>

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
<body style="background-color: rgba(255, 255, 255, 0.00);">

    <div class="limiter">
        <!-- Imagen arriba del formulario -->

        <div class="container-login100" style="background-image: url('source/login/images/back-ground.svg'); background-color: black;">
            <div class="wrap-login100 p-t-30 p-b-50">

                <div class="login-image-container">
                    <img src="source/login/images/logo.svg" alt="Logo" style="max-width: 350px; border-radius: 10px; padding: 15px;">
                </div>

                <form id="formLogin" runat="server" class="login100-form validate-form p-b-33 p-t-0">
                    <h2 class="login100-form-title">MANUALES DEL PRODUCTO</h2>




                    <div class="container-login100-form-btn m-t-32">
                        <h3>SESION CERRADA</h3>
                        <br />
                        <br />

                        <div class="wrap-input100 validate-input" data-validate="Enter username">
                        </div>



                        <a href="index.aspx" class="login100-form-btn">Iniciar Sesion</a>
                    </div>


                    <asp:Literal ID="litMensaje" runat="server"></asp:Literal>
                </form>

            </div>
        </div>
    </div>



    <div id="dropDownSelect1"></div>

    <!--===============================================================================================-->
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
