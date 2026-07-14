Imports System.Data.SqlClient
Imports System.Configuration

Partial Class categoria
    Inherits System.Web.UI.Page


    Public CONTENIDO_TABLA_BUSQUEDA As String = ""
    Public CONTENIDO_TABLA_UNIDADES As String = ""



    Private connectionString As String = ConfigurationManager.ConnectionStrings("sqlConnectioncustom").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' Verificar si el usuario inició sesión
        If Session("nombreUsuario") Is Nothing Then
            Response.Redirect("/Index.aspx")
            Exit Sub
        End If

        '  Mostrar el nombre en el encabezado
        lblUsuario.Text = Session("nombreUsuario").ToString()

        ' Cargar menú lateral SIMPLE
        Dim acc As New Access()
        Session("SIDE_MENU") = acc.LoadSideMenu()


        Dim ID As String = Request.QueryString("id")

        If Not IsPostBack Then
            ' Siempre cargamos la tabla de categorías 
            CargarCategoria()

            ' Si viene un ID en la URL, cargamos los datos específicos de esa categoría
            If Not String.IsNullOrEmpty(ID) Then
                ' Cargar detalles de la categoría seleccionada
                cargaCategoria(ID)

                ' Convertir ID a entero para usarlo en la carga de unidades
                Dim idCategoria As Integer
                If Integer.TryParse(ID, idCategoria) Then
                    CargarUnidades(idCategoria)
                End If
            End If
        End If
    End Sub
    Protected Sub btnCerrarSesion_Click(sender As Object, e As EventArgs)
        CerrarSesion() ' Llamamos al método que creamos
    End Sub
    Public Sub CerrarSesion()
        ' Limpiar la sesión
        Session.Abandon()
        Session.Clear()

        ' Si usas Forms Authentication
        ' System.Web.Security.FormsAuthentication.SignOut()
        ' Redirigir al login
        Response.Redirect("~/logout.aspx")
    End Sub



    Private Sub RefrescarTabla()
        CargarCategoria()
        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
        UpdatePanel1.Update()
    End Sub



    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        GuardarOActualizarCategoria()
    End Sub


    Private Sub GuardarOActualizarCategoria()

        Dim idCategoria As String = txtIdCategoria.Text.Trim()
        Dim nombreCategoria As String = txtCategoria.Text.Trim()

        ' Validación común
        If String.IsNullOrWhiteSpace(nombreCategoria) Then
            MostrarToastr("error", "El nombre de categoría no puede estar vacío.")
            txtCategoria.Focus()
            RefrescarTabla()
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Si es nueva categoría (insert)
                If String.IsNullOrWhiteSpace(idCategoria) Then

                    ' Verificar existencia
                    Dim queryExiste As String = "
                    SELECT COUNT(*) 
                    FROM categorias 
                    WHERE nombre_categoria = @Nombre AND estatus = 0
                "

                    Using cmdExiste As New SqlCommand(queryExiste, con)
                        cmdExiste.Parameters.AddWithValue("@Nombre", nombreCategoria)

                        If Convert.ToInt32(cmdExiste.ExecuteScalar()) > 0 Then
                            MostrarToastr("error", "La categoría ya existe.")
                            LimpiarFormulario()
                            RefrescarTabla()
                            Return
                        End If
                    End Using

                    ' Insertar
                    Dim queryInsert As String = "
                    INSERT INTO categorias (fk_id_usuario_creador, nombre_categoria, fecha_creacion, estatus)
                    VALUES (@Usuario, @Nombre, @Fecha, @Estatus);
                    SELECT SCOPE_IDENTITY();
                "

                    Using cmdInsert As New SqlCommand(queryInsert, con)
                        cmdInsert.Parameters.AddWithValue("@Usuario", 1)
                        cmdInsert.Parameters.AddWithValue("@Nombre", nombreCategoria)
                        cmdInsert.Parameters.AddWithValue("@Fecha", DateTime.Now)
                        cmdInsert.Parameters.AddWithValue("@Estatus", 0)

                        Dim nuevoId As Integer = Convert.ToInt32(cmdInsert.ExecuteScalar())

                        cargaCategoria(nuevoId)
                        MostrarToastr("success", "Categoría guardada correctamente.")
                    End Using

                Else
                    ' Actualizar
                    Dim queryUpdate As String = "
                    UPDATE categorias 
                    SET nombre_categoria = @Nombre 
                    WHERE id_categoria = @Id
                "
                    Using cmdUpdate As New SqlCommand(queryUpdate, con)
                        cmdUpdate.Parameters.AddWithValue("@Nombre", nombreCategoria)
                        cmdUpdate.Parameters.AddWithValue("@Id", idCategoria)

                        If cmdUpdate.ExecuteNonQuery() > 0 Then
                            MostrarToastr("success", "Categoría actualizada correctamente.")
                            cargaCategoria(idCategoria)
                            CargarUnidades(idCategoria)
                        Else
                            MostrarToastr("error", "No se encontró la categoría seleccionada.")
                        End If
                    End Using
                End If

                RefrescarTabla()

            Catch ex As Exception
                MostrarToastr("error", "Error: " & ex.Message.Replace("'", ""))
            End Try
        End Using
    End Sub

    ' Método para eliminar (cambiar estatus a 1)
    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim idCategoria As String = txtIdCategoria.Text.Trim()

        ' Validar que haya seleccionado una categoría
        If String.IsNullOrEmpty(idCategoria) Then
            MostrarToastr("Error", "Debe seleccionar una categoría para eliminar.")
            RefrescarTabla()
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Verificar si la categoría está asignada a alguna unidad
                Dim validarQuery As String = "SELECT COUNT(*) FROM unidades WHERE fk_id_categoria = @Id AND estatus = 0"
                Using validarCmd As New SqlCommand(validarQuery, con)
                    validarCmd.Parameters.AddWithValue("@Id", idCategoria)
                    Dim cantidadUnidades As Integer = Convert.ToInt32(validarCmd.ExecuteScalar())

                    If cantidadUnidades > 0 Then
                        MostrarToastr("error", "No se puede eliminar la categoría porque está asignada a una o más unidades.")
                        RefrescarTabla()
                        CargarUnidades(idCategoria)
                        Return
                    End If
                End Using

                ' Actualizar el estatus a 1 (inactivo)
                Dim query As String = "UPDATE categorias SET estatus = 1 WHERE id_categoria = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Id", idCategoria)
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        RefrescarTabla()
                        MostrarToastr("success", "Categoría eliminada correctamente.")
                        LimpiarFormulario()

                        btnEliminar.Enabled = False
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""
                    Else
                        MostrarToastr("error", "No se encontró la categoría seleccionada.")
                    End If
                End Using

            Catch ex As Exception
                MostrarToastr("error", "Error al eliminar: " & ex.Message.Replace("'", ""))
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End Using
    End Sub

    Private Sub LimpiarFormulario()
        txtCategoria.Text = ""
        txtIdCategoria.Text = ""
        txtCategoria.Focus()
    End Sub

    ' Cargar categorías
    Private Sub CargarCategoria()
        Using con As New SqlConnection(connectionString)
            Dim query As String = "SELECT id_categoria, nombre_categoria, fecha_creacion FROM categorias WHERE estatus = 0 ORDER BY fecha_creacion DESC"

            Using cmd As New SqlCommand(query, con)
                Dim dt As New DataTable()

                Try
                    'Fill Table
                    CONTENIDO_TABLA_BUSQUEDA = ""
                    sqlMain.SelectCommand = query
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_BUSQUEDA &= "<tr ondblclick='$(location).attr(""href"",""categoria.aspx?id=" & drv("id_categoria").ToString & """);'>" &
                             "<td>" & drv("id_categoria").ToString & "</td>" &
                             "<td>" & drv("nombre_categoria").ToString & "</td>" &
                             "<td>" & Convert.ToDateTime(drv("fecha_creacion")).ToString("dd/MM/yyyy HH:mm") & "</td>" &
                             "</tr>"

                    Next
                    '/Fill Table
                Catch ex As Exception
                    MostrarToastr("error", "Error al cargar categorías: " & ex.Message.Replace("'", ""))
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End Using
        End Using
    End Sub

    'caragr unidades 
    Private Sub CargarUnidades(Optional idCategoria As Integer = 0)
        Using con As New SqlConnection(connectionString)
            ' Consulta con JOIN correcto
            Dim query As String = "
            SELECT 
                u.id,
                u.fk_id_categoria,
                c.nombre_categoria,
                u.nombre_unidad,
                u.slogan,
                u.fecha_creacion
            FROM unidades u
            INNER JOIN categorias c 
                ON u.fk_id_categoria = c.id_categoria
            WHERE u.estatus = 0
        "

            ' Si llega un id de categoría, agrega el filtro
            If idCategoria > 0 Then
                query &= " AND u.fk_id_categoria = @idCategoria"
            End If

            query &= " ORDER BY u.fecha_creacion DESC"

            Using cmd As New SqlCommand(query, con)
                Try
                    ' Agregar parámetro si se filtra
                    If idCategoria > 0 Then
                        cmd.Parameters.AddWithValue("@idCategoria", idCategoria)
                    End If

                    ' Asignar consulta al SqlDataSource
                    sqlMain.SelectCommand = query
                    sqlMain.SelectParameters.Clear()

                    If idCategoria > 0 Then
                        sqlMain.SelectParameters.Add("idCategoria", idCategoria.ToString())
                    End If

                    ' Ejecutar consulta
                    CONTENIDO_TABLA_UNIDADES = ""
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)

                    ' Construir la tabla HTML
                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_UNIDADES &= "<tr ondblclick='$(location).attr(""href"",""units.aspx?id=" & drv("id").ToString & """);'>" &
                        "<td>" & drv("id").ToString & "</td>" &
                        "<td>" & drv("nombre_unidad").ToString & "</td>" &
                        "<td>" & Convert.ToDateTime(drv("fecha_creacion")).ToString("dd/MM/yyyy HH:mm") & "</td>" &
                        "</tr>"
                    Next

                Catch ex As Exception
                    MostrarToastr("error", "Error al cargar unidades: " & ex.Message.Replace("'", ""))
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End Using
        End Using
    End Sub

    ' Función reutilizable para mostrar Toastr
    Private Sub MostrarToastr(tipo As String, mensaje As String)
        Dim script As String = $"setTimeout(function() {{ toastr.{tipo}('{mensaje.Replace("'", "\'")}'); }}, 100);"
        ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), Guid.NewGuid().ToString(), script, True)
    End Sub

    'Al darle doble click se carga la informacional formualrio 
    Sub cargaCategoria(id_categoria As Integer)
        sqlMain.SelectCommand = "select id_categoria, nombre_categoria from categorias where id_categoria= '" & id_categoria & "'"
        Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
        For Each drv As DataRowView In dv
            txtCategoria.Text = drv("nombre_categoria").ToString
            txtIdCategoria.Text = drv("id_categoria").ToString
        Next
        ' Cambiar el texto y acción del botón (modo actualizar)
        ' Cambiar el texto y acción del botón (modo actualizar)
        btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar"
        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
        btnGuardar.CommandName = "Actualizar"
        btnEliminar.Enabled = True
    End Sub


End Class