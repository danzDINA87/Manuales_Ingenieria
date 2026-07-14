<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="units.aspx.vb" Inherits="Manuales_Ingenieria.units" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Unidades - AdminMA</title>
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
    <form id="form1" runat="server" enctype="multipart/form-data">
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



            <!-- Content Wrapper -->
            <div class="content-wrapper">

                <div class="content-header" style="padding-bottom: 0px;">
                    <div class="container-fluid">
                        <div class="row mb-2">
                            <div class="col-sm-6">
                                <h1 class="m-0 text-dark">Registro de Unidades</h1>
                            </div>
                            <div class="col-sm-6">
                                <ol class="breadcrumb float-sm-right">
                                    <li class="breadcrumb-item"><a href="dashboard.aspx">Dashboard</a></li>
                                    <li class="breadcrumb-item active">Registro de Unidades</li>
                                </ol>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Main content -->
                <div class="content">
                    <div class="container-fluid">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <!-- Content Section - Diseño adaptado -->
                                <section class="content">
                                    <div class="row justify-content-center">
                                        <!-- Columna central con formulario -->
                                        <div class="col-md-6">
                                            <div class="card card-outline card-default">
                                                <div class="card-body pad">
                                                    <contenttemplate>
                                                        <div class="row mb-2">
                                                            <div class="col-md-5">
                                                                <div class="input-group input-group-sm">
                                                                    <span class="input-group-append">
                                                                        <button type="button" class="btn btn-success btn-flat" data-bs-toggle="modal" data-bs-target="#mdlTipomanual">
                                                                            ID Unidad
                                                                        </button>
                                                                    </span>
                                                                    <asp:TextBox ID="txtIdUnidad" runat="server" CssClass="form-control" placeholder="id4444" MaxLength="100" ReadOnly="true"></asp:TextBox>

                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row mb-2">
                                                            <div class="col-md-12">
                                                                <small>Campos Obligatorios *</small>
                                                            </div>
                                                        </div>

                                                        <!-- Nombre -->
                                                        <div class="row mb-2">
                                                            <div class="col-md-8">
                                                                <div class="input-group input-group-sm">
                                                                    <div class="input-group-prepend" onclick="$('#<%= txtUnidad.ClientID %>').focus();">
                                                                                        s      <span class="input-group-text">Nombre de unidad *</span>
                                                                    </div>
                                                                    <asp:TextBox ID="txtUnidad" runat="server" CssClass="form-control" placeholder="Ingrese el tipo de Unidad" MaxLength="100"></asp:TextBox>
                                                                </div>

                                                            </div>
                                                        </div>

                                                        <!-- Categoría -->
                                                        <div class="row mb-2">
                                                            <div class="col-md-8">
                                                                <div class="input-group input-group-sm">
                                                                    <div class="input-group-prepend">
                                                                        <span class="input-group-text">Categoría *</span>
                                                                    </div>
                                                                    <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-control">
                                                                        <asp:ListItem Text="-Seleccione-" Value="" />
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <!-- Eslogan -->
                                                        <div class="row mb-2">
                                                            <div class="col-md-8">
                                                                <div class="input-group input-group-sm">
                                                                    <div class="input-group-prepend">
                                                                        <span class="input-group-text">Eslogan *</span>
                                                                    </div>
                                                                    <asp:TextBox ID="txtEslogan" runat="server" CssClass="form-control" MaxLength="150" placeholder="Eslogan de la Unidad"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>


                                                        <div class="row mb-2">
                                                            <div class="col-md-8">
                                                                <label class="form-label">Imagen</label>
                                                                <asp:FileUpload ID="fuImagen" runat="server" CssClass="form-control" accept=".jpg" onchange="mostrarVistaPrevia(this)" />

                                                                <!-- Vista previa al subir nueva imagen -->
                                                                <img id="imgVistaPrevia" src="#" alt="Vista previa"
                                                                    style="display: none; max-width: 200px; margin-top: 10px; border: 1px solid #ddd; padding: 3px;" />

                                                                <!-- Imagen existente desde el servidor -->
                                                                <asp:Image ID="imgServidor" runat="server"
                                                                    CssClass="img-thumbnail mt-2" Width="200" Visible="false" />

                                                                <!-- Mensaje de sugerencia -->
                                                                <small style="color: #555;">Se recomienda tamaño: 340x189 px</small>
                                                            </div>
                                                        </div>
                                                        <hr />
                                                        <!-- Botones adaptados del diseño original -->

                                                        <asp:LinkButton runat="server" ID="btnGuardar"
                                                            CssClass="btn btn-primary btn-flat btn-sm">
                                                            <i class="fas fa-save"></i>Guardar
                                                        </asp:LinkButton>

                                                        <a href="units.aspx"
                                                            class="btn btn-info btn-flat btn-sm"
                                                            style="color: white;">
                                                            <i class='fa fa-file'></i>Nuevo
                                                        </a>

                                                        <asp:LinkButton ID="btnEliminar"
                                                            runat="server"
                                                            OnClick="btnEliminar_Click"
                                                            CssClass="btn btn-danger btn-flat btn-sm"
                                                            Enabled="false">
                                                            <i class="fas fa-trash"></i>Eliminar
                                                        </asp:LinkButton>
                                                    </contenttemplate>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="card card-outline card-default">
                                                <div class="card-body pad">

                                                    <div class="form-group float-right">
                                                        <div class="input-group input-group-sm">
                                                            <asp:LinkButton runat="server" ID="btnSearchEquipmentUnassigned" PostBackUrl="javascript:void(0);" data-toggle="modal" data-target="#mdlSearchEquipmentUnassigned"></asp:LinkButton>
                                                        </div>
                                                    </div>

                                                    Manual Asignado
           
                                                    <table id="units" class="table-search" style="">
                                                        <thead>
                                                            <tr>
                                                                <th>ID</th>
                                                                <th>Tipo Manual</th>
                                                                <th>Fecha de Registro</th>
                                                            </tr>

                                                        </thead>
                                                        <tbody>
                                                            <%=CONTENIDO_TABLA_MANUALES %>
                                                        </tbody>
                                                        <tfoot>
                                                            <tr>
                                                                <th>ID</th>
                                                                <th>Tipo Manual</th>
                                                                <th>Fecha de Registro</th>
                                                            </tr>
                                                        </tfoot>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </section>



                                <!-- Modal para mostrar la tabla de categorías - DENTRO del UpdatePanel -->
                                <div class="modal fade" id="mdlTipomanual" tabindex="-1" aria-labelledby="mdlTipomanualLabel" aria-hidden="true">
                                    <div class="modal-dialog modal-lg">
                                        <div class="modal-content">
                                            <div class="modal-header">
                                                <h5 class="modal-title" id="mdlTipomanualLabel">Lista de Unidades</h5>
                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                            </div>
                                            <div class="modal-body">
                                                <table id="search" class="table-search">
                                                    <thead>
                                                        <tr>
                                                            <th>ID</th>
                                                            <th>Categoria</th>
                                                            <th>Nombre unidad</th>
                                                            <th>Eslogan</th>
                                                            <th>Fecha de Registro</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <%=CONTENIDO_TABLA_BUSQUEDA %>
                                                    </tbody>
                                                    <tfoot>
                                                        <tr>
                                                            <th>ID</th>
                                                            <th>Categoria</th>
                                                            <th>Nombre unidad</th>
                                                            <th>Eslogan</th>
                                                            <th>Fecha de Registro</th>
                                                        </tr>
                                                    </tfoot>
                                                </table>
           
                </div>                                 </div>

                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnGuardar" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>

            </div>
            <!-- Footer -->
            <% Response.WriteFile("web_section/footer.html")%>
        </div>
    </form>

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

            $('#search').DataTable({
                "paging": true,
                "info": true,
                "iDisplayStart": 0,
                "aLengthMenu": [20, 50, 100],
                "select": true,
                "order": [[1, "desc"]]
            });
            $('#units').DataTable({
                "paging": true,
                "info": true,
                "iDisplayStart": 0,
                "aLengthMenu": [20, 50, 100],
                "select": true,
                "order": [[1, "desc"]]
            });
        }


    </script>
    <script>
        function mostrarVistaPrevia(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#imgVistaPrevia').attr('src', e.target.result).show();
                    $('#<%= imgServidor.ClientID %>').hide(); // ocultar imagen del servidor si el usuario selecciona una nueva
                }
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
</body>
</html>
