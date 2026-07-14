<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="index.aspx.vb" Inherits="Manuales_Ingenieria.index1" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->

    <title>Dina Documentacion de Produccion </title>
    <link rel="icon" type="image/png" href="source/img/ms-icon-144x144.png">

     

    <!-- Google font -->
    <link href="https://fonts.googleapis.com/css?family=Montserrat:400,500,700" rel="stylesheet">

    <!-- Bootstrap -->
    <link type="text/css" rel="stylesheet" href="source/css/bootstrap.min.css" />

    <!-- Slick -->
    <link type="text/css" rel="stylesheet" href="source/css/slick.css" />
    <link type="text/css" rel="stylesheet" href="source/css/slick-theme.css" />
    <link href="source/css/card.css" rel="stylesheet" />

    <!-- nouislider -->
    <link type="text/css" rel="stylesheet" href="source/css/nouislider.min.css" />

    <!-- Font Awesome Icon -->
    <link rel="stylesheet" href="source/css/font-awesome.min.css">

    <!-- Custom stlylesheet -->
    <link type="text/css" rel="stylesheet" href="source/css/style.css" />

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
		  <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
		  <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
		<![endif]-->

</head>

<body>

    <header>
        <!-- TOP HEADER -->
        <div id="top-header">
            <div class="container">

                <ul class="header-links pull-right">

                    <li></li>
                </ul>
            </div>
        </div>
        <!-- MAIN HEADER -->
        <div id="header">
            <!-- container -->
            <div class="container">
                <!-- row -->
                <div class="row">
                    <!-- LOGO -->
                    <div class="col-md-3">
                        <div class="header-logo">
                            <a href="#" class="logo">
                                <img src="source/img/dina2.png" />
                            </a>
                        </div>
                    </div>
                    <!-- /LOGO -->

                    <div class="col-md-6">
                        <div class="header-search">
                            <form runat="server">                               
                                <input class="input" placeholder="Busqueda" id="txtBuscar" runat="server">
                                <asp:Button ID="btnBuscar" CssClass="search-btn" runat="server" Text="Buscar" />
                            </form>
                        </div>
                    </div>


                    <!-- ACCOUNT -->
                    <div class="col-md-3 clearfix">
                        <div class="header-ctn">
                            <!-- Wishlist -->
                            <div>
                                <a id="liAdmin" runat="server" visible="false" href="dashboard.aspx">
                                    <i class="fa fa-cog "></i>
                                    <span>Administrador </span>
                                </a>
                            </div>
                            <!-- /Wishlist -->

                            <!-- Cart -->
                            <div class="dropdown">
                                <a id="A1" runat="server" href="../logout.aspx">
                                    <i class="fa fa-sign-out"></i>
                                    <span>Cerrar Sesión </span>
                                </a>
                            </div>


                            <!-- /Cart -->

                            <!-- Menu Toogle -->
                            <div class="menu-toggle">
                                <a href="#">
                                    <i class="fa fa-bars"></i>
                                    <span>Menu</span>
                                </a>
                            </div>
                            <!-- /Menu Toogle -->
                        </div>
                    </div>
                    <!-- /ACCOUNT -->
                </div>
                <!-- row -->
            </div>
            <!-- container -->
        </div>
        <!-- /MAIN HEADER -->
    </header>



    <!-- NAVIGATION -->
    <nav id="navigation">
        <!-- container -->
        <div class="container">
            <!-- responsive-nav -->
            <div id="responsive-nav">
                <!-- NAV -->
                <ul class="main-nav nav navbar-nav" runat="server" id="menuCategorias">
                    <li class="active"><a href="index.aspx">INICIO</a></li>
                </ul>

                <!-- /NAV -->
            </div>
            <!-- /responsive-nav -->
        </div>
        <!-- /container -->
    </nav>
        <!-- CARRUSEL SLICK -->
   <!-- CARRUSEL -->
<div class="slick-carousel" style="margin-bottom: 40px;">
    <div><img src="source/img/dinaaaa.png" alt="Slide 1"></div>
    <div><img src="source/img/dinaaa.png" alt="Slide 2"></div>
    <div><img src="source/img/dinaa.png" alt="Slide 3"></div>
</div>

    <!-- /container -->

    <asp:PlaceHolder ID="phSecciones" runat="server"></asp:PlaceHolder>
    
 

    <!-- /top footer -->

    <!-- bottom footer -->
    <div id="bottom-footer" class="section">
        <div class="container">
            <!-- row -->
            <div class="row">
                <div class="col-md-12 text-center">

                    <span class="copyright">
                        <!-- Link back to Colorlib can't be removed. Template is licensed under CC BY 3.0. -->
                        Copyright &copy;<script>document.write(new Date().getFullYear());</script>
                        All rights reserved |  <i aria-hidden="true"></i><a href="http://dina.com.mx" target="_blank">DINA</a>
                        <!-- Link back to Colorlib can't be removed. Template is licensed under CC BY 3.0. -->
                    </span>
                </div>
            </div>
            <!-- /row -->
        </div>
        <!-- /container -->
    </div>
    <!-- /bottom footer -->

    <!-- /FOOTER -->

    <!-- jQuery Plugins -->
    <script src="source/js/jquery.min.js"></script>
    <script src="source/js/bootstrap.min.js"></script>
    <script src="source/js/slick.min.js"></script>
    <script src="source/js/nouislider.min.js"></script>
    <script src="source/js/jquery.zoom.min.js"></script>
    <script src="source/js/main.js"></script>


    <script>
        $(document).ready(function () {
            $('a[href^="#"]').on('click', function (e) {
                e.preventDefault();
                var target = this.hash;
                $('html, body').animate({
                    scrollTop: $(target).offset().top
                }, 800);
            });
        });
    </script>
    <script>
        $(document).ready(function () {
            $('.slick-carousel').slick({
                infinite: true,       // Carrusel infinito
                slidesToShow: 1,      // Cuántas imágenes se muestran a la vez
                slidesToScroll: 1,    // Cuántas imágenes se mueven al hacer scroll
                autoplay: true,       // Cambio automático
                autoplaySpeed: 3000,  // Cada 3 segundos
                dots: true,           // Puntos indicadores
                arrows: false,         // Flechas de navegación
                adaptiveHeight: true  // Altura adaptativa según la imagen
            });
        });
    </script>


</body>
</html>
