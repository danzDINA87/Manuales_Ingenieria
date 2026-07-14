<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="dashboard.aspx.vb" Inherits="Manuales_Ingenieria.dashboard" %>


<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Dashboard - AdminMA</title>
        <link rel="icon" type="image/png" href="source/img/ms-icon-144x144.png">

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <!-- AdminLTE CSS -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/admin-lte@3.2/dist/css/adminlte.min.css" />
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Toastr -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.css" rel="stylesheet" />
    <!-- DataTables Bootstrap CSS -->
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.5/css/dataTables.bootstrap5.min.css" />

    <link href="source/css/table-search.css" rel="stylesheet" />
    <link href="source/css/boton.css" rel="stylesheet" />
    <link href="source/css/adminlte.min.css" rel="stylesheet" />


</head>
<body class="hold-transition sidebar-mini sidebar-collapse" onload="RunSearchTableJS()">

    <form id="form1" runat="server">
        <asp:SqlDataSource ID="sqlMain" runat="server" ConnectionString="<%$ ConnectionStrings:sqlConnectioncustom %>"></asp:SqlDataSource>
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>

        <div class="wrapper">
            <!-- Navbar -->
            <!-- Navbar -->
            <nav class="main-header navbar navbar-expand navbar-white navbar-light text-sm">
                <ul class="navbar-nav">
                    <li class="nav-item">
                        <a class="nav-link" data-widget="pushmenu" href="#" role="button"><i class="fas fa-bars"></i></a>
                    </li>
                </ul>
                <!-- Right navbar links -->
                <ul class="navbar-nav ml-auto">
                    <li class="nav-item">
                        <asp:LinkButton ID="btnCerrarSesion" runat="server" CssClass="nav-link mr-3" OnClick="btnCerrarSesion_Click">
                       <i class="fas fa-sign-out-alt"></i> Cerrar sesión
                        </asp:LinkButton>
                    </li>
                </ul>
            </nav>



            <aside class="main-sidebar sidebar-dark-primary elevation-4">
                <a href="index.aspx" class="brand-link text-sm">
                    <img src="source/img/d_dina_logo.svg" alt="AdminLTE Logo" class="brand-image img-circle elevation-3" style="opacity: .8">
                    <span class="brand-text font-weight-light">Admin MA</span>
                </a>

                <div class="sidebar">
                    <div class="user-panel mt-3 pb-3 mb-3 d-flex">
                        <div class="image">
                            <img src="source/img/profile/1.jpg" class="img-circle elevation-2" alt="User Image">
                        </div>
                        <div class="info">
                            <asp:Label ID="lblUsuario" runat="server" />
                        </div>
                    </div>
                    <nav class="mt-2">
                        <ul class="nav nav-pills nav-sidebar flex-column nav-compact nav-child-indent" data-widget="treeview" role="menu" data-accordion="false">
                            <!-- Side Menu -->
                            <%=Session("SIDE_MENU")%>
                            <!-- / Side Menu -->
                        </ul>
                    </nav>
                </div>
            </aside>

            <!-- Main Content -->
            <div class="content-wrapper">
                <!-- Header -->
                <div class="content-header" style="padding-bottom: 0px;">
                    <div class="container-fluid">
                        <div class="row mb-2">
                            <div class="col-sm-6">
                                <h1 class="m-0 text-dark">Dashboard <small>Admin MA</small></h1>
                            </div>
                            <div class="col-sm-6">
                                <ol class="breadcrumb float-sm-right">
                                    <li class="breadcrumb-item active">Dashboard</li>
                                </ol>
                            </div>
                        </div>
                    </div>
                </div>
                <section class="content">
                    <div class="container-fluid">

                        <div class="card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-8">

                                        <ul class="nav nav-tabs" id="custom-content-below-tab" role="tablist">
                                            <li class="nav-item">
                                                <a class="nav-link active" id="worker-tab" data-bs-toggle="pill" href="#worker" role="tab" aria-controls="worker" aria-selected="true">Unidades Activas</a>
                                            </li>
                                            ñ
                                        </ul>
                                        <div class="tab-content" id="custom-content-below-tabContent">
                                            <div class="tab-pane fade active show" id="worker" role="tabpanel" aria-labelledby="worker-tab">
                                                <style>
                                                    #search_worker > tbody > tr > td:nth-child(1) {
                                                        width: 5% !important;
                                                    }

                                                    #search_worker > tbody > tr > td:nth-child(2) {
                                                        width: 10% !important;
                                                        text-align: center !important;
                                                    }

                                                    #search_worker > tbody > tr > td:nth-child(3) {
                                                        width: 40% !important;
                                                    }

                                                    #search_worker > tbody > tr > td:nth-child(4) {
                                                        width: 30% !important;
                                                    }

                                                    #search_worker > tbody > tr > td:nth-child(5) {
                                                        width: 10% !important;
                                                    }

                                                    #search_worker > tbody > tr > td:nth-child(6) {
                                                        width: 5% !important;
                                                    }

                                                    .form-inline {
                                                        display: block;
                                                    }
                                                </style>
                                                <table id="search_worker" class="table-search">
                                                    <thead>
                                                        <tr>
                                                            <th>ID</th>
                                                            <th>CATEGORIA</th>
                                                            <th>NOMBRE DE UNIDAD</th>
                                                            <th>ESLOGAN</th>

                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <%= CONTENIDO_TABLA_BUSQUEDA %>
                                                    </tbody>
                                                    <tfoot>
                                                        <tr>
                                                            <th>ID</th>
                                                            <th>CATEGORIA</th>
                                                            <th>NOMBRE DE UNIDAD</th>
                                                            <th>ESLOGAN</th>
                                                        </tr>
                                                    </tfoot>

                                                </table>
                                            </div>

                                        </div>

                                    </div>

                                </div>
                            </div>

                        </div>

                    </div>

                </section>


            </div>

            <!-- Footer -->
            <% Response.WriteFile("web_section/footer.html")%>
        </div>


        <!-- Scripts existentes -->
        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/admin-lte@3.2/dist/js/adminlte.min.js"></script>
        <!-- DataTables -->
        <script src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.5/js/dataTables.bootstrap5.min.js"></script>
        <!-- Toastr -->
        <script src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.js"></script>



        <script>
            function RunSearchTableJS() {
                $('#search_worker').DataTable({
                    paging: true,
                    info: true,
                    pageLength: 3,
                    lengthChange: false
                });
            }



        </script>



    </form>

</body>
</html>
