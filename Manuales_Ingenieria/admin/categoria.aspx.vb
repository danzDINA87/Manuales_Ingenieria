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

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar" Then
            ' Si el texto del botón es "Actualizar", llama al método de actualización
            btnActualizar_Click(sender, e)

        Else
            ' Si el texto es "Guardar", ejecuta el guardado normal
            GuardarCategoria()

        End If
    End Sub

    Private Sub GuardarCategoria()
        Dim tipoCategoria As String = txtCategoria.Text.Trim()

        If String.IsNullOrEmpty(tipoCategoria) Then
            MostrarToastr("error", "Categoría no puede estar vacía.")
            txtCategoria.Focus()
            CargarCategoria()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Verificar si la categoría ya existe
                Dim queryVerificar As String = "SELECT COUNT(*) FROM categorias WHERE nombre_categoria = @Nombre AND estatus = 0"
                Using cmdVerificar As New SqlCommand(queryVerificar, con)
                    cmdVerificar.Parameters.AddWithValue("@Nombre", tipoCategoria)
                    Dim existe As Integer = Convert.ToInt32(cmdVerificar.ExecuteScalar())

                    If existe > 0 Then
                        MostrarToastr("error", "Esta categoría ya existe. No se puede guardar.")
                        txtCategoria.Focus()
                        txtCategoria.Text = ""
                        txtIdCategoria.Text = ""
                        CargarCategoria()
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        Return
                    End If
                End Using

                ' Insertar nueva categoría
                Dim queryInsertar As String = "INSERT INTO categorias (fk_id_usuario_creador, nombre_categoria, fecha_creacion, estatus) VALUES (@Usuario, @Nombre, @Fecha, @Estatus)"
                Using cmdInsertar As New SqlCommand(queryInsertar, con)
                    cmdInsertar.Parameters.AddWithValue("@Usuario", 1)
                    cmdInsertar.Parameters.AddWithValue("@Nombre", tipoCategoria)
                    cmdInsertar.Parameters.AddWithValue("@Fecha", DateTime.Now)
                    cmdInsertar.Parameters.AddWithValue("@Estatus", 0)

                    cmdInsertar.ExecuteNonQuery()
                End Using

                ' Limpiar y actualizar
                txtCategoria.Text = ""
                txtIdCategoria.Text = ""
                CargarCategoria()
                MostrarToastr("success", "Categoría guardada correctamente.")
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                UpdatePanel1.Update()
            Catch ex As Exception
                MostrarToastr("error", "Error al guardar: " & ex.Message.Replace("'", ""))
            End Try
        End Using
    End Sub

    ' Método para eliminar (cambiar estatus a 1)
    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim idCategoria As String = txtIdCategoria.Text.Trim()

        ' Validar que haya seleccionado una categoría
        If String.IsNullOrEmpty(idCategoria) Then
            MostrarToastr("Error", "Debe seleccionar una categoría para eliminar.")
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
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
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        Return
                    End If
                End Using

                ' Actualizar el estatus a 1 (inactivo)
                Dim query As String = "UPDATE categorias SET estatus = 1 WHERE id_categoria = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Id", idCategoria)
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        CargarCategoria()
                        MostrarToastr("success", "Categoría eliminada correctamente.")
                        txtCategoria.Text = ""
                        txtIdCategoria.Text = ""
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        UpdatePanel1.Update()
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

    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)
        Dim idCategoria As String = txtIdCategoria.Text.Trim()
        Dim nombreCategoria As String = txtCategoria.Text.Trim()

        ' Validaciones
        If String.IsNullOrEmpty(idCategoria) Then
            MostrarToastr("error", "Debe seleccionar una categoría para actualizar.")
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If

        If String.IsNullOrEmpty(nombreCategoria) Then
            MostrarToastr("error", "Debe ingresar un nombre de categoría.")
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If


        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Actualizar solo el campo de nombre_categoria
                Dim query As String = "UPDATE categorias SET nombre_categoria = @Nombre WHERE id_categoria = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Nombre", nombreCategoria)
                    cmd.Parameters.AddWithValue("@Id", idCategoria)

                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        CargarCategoria()
                        MostrarToastr("success", "Categoría actualizada correctamente.")
                        txtCategoria.Text = ""
                        txtIdCategoria.Text = ""
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        UpdatePanel1.Update()
                        btnEliminar.Enabled = False
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""

                    Else
                        MostrarToastr("error", "No se encontró la categoría seleccionada.")
                    End If
                End Using

            Catch ex As Exception
                MostrarToastr("error", "Error al actualizar: " & ex.Message.Replace("'", ""))
            End Try
        End Using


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
        Dim script As String = $"toastr.{tipo}('{mensaje}');"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), Guid.NewGuid().ToString(), script, True)
    End Sub


    Sub cargaCategoria(id_categoria As Integer)
        sqlMain.SelectCommand = "select id_categoria, nombre_categoria from categorias where id_categoria= '" & id_categoria & "'"
        Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
        For Each drv As DataRowView In dv
            txtCategoria.Text = drv("nombre_categoria").ToString
            txtIdCategoria.Text = drv("id_categoria").ToString
        Next
        ' Cambiar el texto y acción del botón (modo actualizar)
        btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar"
        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
        btnGuardar.CommandName = "Actualizar"
        btnEliminar.Enabled = True
    End Sub


End Class