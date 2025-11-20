Imports System.Data.SqlClient
Imports System.Configuration

Public Class tipo_manual
    Inherits System.Web.UI.Page

    Public CONTENIDO_TABLA_BUSQUEDA As String = ""

    Public CONTENIDO_TABLA_Manuales As String = ""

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
        ID = CType(Request.QueryString("id"), String)

        If Not IsPostBack Then
            CargarTipo()  ' Carga todos los tipos de manual

            ' Si hay un id en la URL, carga la información de ese tipo
            If ID <> "" Then
                cargaTipo(ID)  ' Tu método existente para cargar info del tipo
                CargarUnidades(Convert.ToInt32(ID))  ' Cargar solo las unidades asociadas a este tipo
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
            GuardarTipo()

        End If
    End Sub

    Private Sub GuardarTipo()
        Dim tipoManual As String = txtTipoManual.Text.Trim()

        If String.IsNullOrEmpty(tipoManual) Then
            MostrarToastr("error", "Tipo de manual  no puede estar vacío.")
            txtTipoManual.Focus()
            CargarTipo()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Verificar si la categoría ya existe
                Dim queryVerificar As String = "SELECT COUNT(*) FROM tipo_manual WHERE tipo_manual = @Nombre AND estatus = 0"
                Using cmdVerificar As New SqlCommand(queryVerificar, con)
                    cmdVerificar.Parameters.AddWithValue("@Nombre", tipoManual)
                    Dim existe As Integer = Convert.ToInt32(cmdVerificar.ExecuteScalar())

                    If existe > 0 Then
                        MostrarToastr("error", "Este tipo manual  ya existe. No se puede guardar.")
                        txtTipoManual.Focus()
                        txtTipoManual.Text = ""
                        txtIdManual.Text = ""
                        CargarTipo()
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        Return
                    End If
                End Using

                ' Insertar nueva categoría
                Dim queryInsertar As String = "INSERT INTO tipo_manual (fk_id_usuario_creador, tipo_manual, fecha_creacion, estatus) VALUES (@Usuario, @Nombre, @Fecha, @Estatus)"
                Using cmdInsertar As New SqlCommand(queryInsertar, con)
                    cmdInsertar.Parameters.AddWithValue("@Usuario", 1)
                    cmdInsertar.Parameters.AddWithValue("@Nombre", tipoManual)
                    cmdInsertar.Parameters.AddWithValue("@Fecha", DateTime.Now)
                    cmdInsertar.Parameters.AddWithValue("@Estatus", 0)

                    cmdInsertar.ExecuteNonQuery()
                End Using

                ' Limpiar y actualizar
                txtTipoManual.Text = ""
                txtIdManual.Text = ""
                CargarTipo()
                MostrarToastr("success", "Tipode Mnaual  guardado correctamente.")
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                UpdatePanel1.Update()
            Catch ex As Exception
                MostrarToastr("error", "Error al guardar: " & ex.Message.Replace("'", ""))
            End Try
        End Using
    End Sub

    ' Método para eliminar (cambiar estatus a 1)
    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim idtipo As String = txtIdManual.Text.Trim()

        ' Validar que haya seleccionado una categoría
        If String.IsNullOrEmpty(idtipo) Then
            MostrarToastr("error", "Debe seleccionar una tipo de manual  para eliminar.")
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Verificar si la categoría está asignada a alguna unidad
                Dim validarQuery As String = "SELECT COUNT(*) FROM manuales WHERE fk_id_tipo_manual = @Id AND estatus = 0"
                Using validarCmd As New SqlCommand(validarQuery, con)
                    validarCmd.Parameters.AddWithValue("@Id", idtipo)
                    Dim cantidadUnidades As Integer = Convert.ToInt32(validarCmd.ExecuteScalar())

                    If cantidadUnidades > 0 Then
                        MostrarToastr("error", "No se puede eliminar el tipo de manual  porque está asignado  a unidades .")
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        Return
                    End If
                End Using

                ' Actualizar el estatus a 1 (inactivo)
                Dim query As String = "UPDATE tipo_manual SET estatus = 1 WHERE id = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Id", idtipo)
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        MostrarToastr("success", "Categoría eliminada correctamente.")
                        txtIdManual.Text = ""
                        txtTipoManual.Text = ""
                        CargarTipo()
                        UpdatePanel1.Update()
                        btnEliminar.Enabled = False
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)

                    Else
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        MostrarToastr("error", "No se encontró el tipo de manual  seleccionado.")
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
        Dim idTipoManual As String = txtIdManual.Text.Trim()
        Dim nombreManual As String = txtTipoManual.Text.Trim()

        ' Validaciones
        If String.IsNullOrEmpty(idTipoManual) Then
            MostrarToastr("error", "Debe seleccionar un tipo de manual  para actualizar.")
            Return
        End If

        If String.IsNullOrEmpty(nombreManual) Then
            MostrarToastr("error", "Debe ingresar un nombre de Tipo de Manual .")
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Actualizar solo el campo de nombre_categoria
                Dim query As String = "UPDATE tipo_manual  SET tipo_manual = @Nombre WHERE id = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Nombre", nombreManual)
                    cmd.Parameters.AddWithValue("@Id", idTipoManual)

                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        CargarTipo()
                        MostrarToastr("success", "Tipo de Manual actualizado correctamente.")
                        txtIdManual.Text = ""
                        txtTipoManual.Text = ""
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        UpdatePanel1.Update()
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""
                        btnEliminar.Enabled = False

                    Else
                        MostrarToastr("error", "No se encontró el tipo de manual  seleccionado.")
                    End If
                End Using

            Catch ex As Exception
                MostrarToastr("error", "Error al actualizar: " & ex.Message.Replace("'", ""))
            End Try
        End Using


    End Sub
    ' Cargar categorías
    Private Sub CargarTipo()
        Using con As New SqlConnection(connectionString)
            Dim query As String = "SELECT id, tipo_manual, fecha_creacion FROM tipo_manual WHERE estatus = 0 ORDER BY fecha_creacion DESC"

            Using cmd As New SqlCommand(query, con)
                Dim dt As New DataTable()

                Try
                    'Fill Table
                    CONTENIDO_TABLA_BUSQUEDA = ""
                    sqlMain.SelectCommand = query
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_BUSQUEDA &= "<tr ondblclick='$(location).attr(""href"",""tipo_manual.aspx?id=" & drv("id").ToString & """);'>" &
                           "<td>" & drv("id").ToString & "</td>" &
                           "<td>" & drv("tipo_manual").ToString & "</td>" &
                           "<td>" & Convert.ToDateTime(drv("fecha_creacion")).ToString("dd/MM/yyyy HH:mm") & "</td>" &
                           "</tr>"
                    Next
                    '/Fill Table
                Catch ex As Exception
                    MostrarToastr("error", "Error al cargar tipo de manuales: " & ex.Message.Replace("'", ""))
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End Using
        End Using
    End Sub

    'caragr unidades 
    Private Sub CargarUnidades(Optional idTipo As Integer = 0)
        Using con As New SqlConnection(connectionString)
            ' Consulta base
            Dim query As String = "
            SELECT u.id, u.fk_id_unidad, uni.nombre_unidad, u.fk_id_tipo_manual, tm.tipo_manual, u.fecha_creacion
            FROM manuales u
            INNER JOIN unidades uni ON u.fk_id_unidad = uni.id
            INNER JOIN tipo_manual tm ON u.fk_id_tipo_manual = tm.id
            WHERE u.estatus = 0
        "

            ' Filtrar por tipo de manual si se proporciona
            If idTipo > 0 Then
                query &= " AND u.fk_id_tipo_manual = @idTipo"
            End If

            query &= " ORDER BY u.fecha_creacion DESC"

            Using cmd As New SqlCommand(query, con)
                Try
                    ' Agregar parámetro si aplica
                    If idTipo > 0 Then
                        cmd.Parameters.AddWithValue("@idTipo", idTipo)
                    End If

                    ' Ejecutar consulta
                    sqlMain.SelectCommand = cmd.CommandText
                    sqlMain.SelectParameters.Clear()
                    If idTipo > 0 Then
                        sqlMain.SelectParameters.Add("idTipo", idTipo.ToString())
                    End If

                    CONTENIDO_TABLA_Manuales = ""
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)

                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_Manuales &= "<tr ondblclick='$(location).attr(""href"",""manuales.aspx?id=" & drv("id").ToString & """);'>" &
                                                 "<td>" & drv("id").ToString & "</td>" &
                                                 "<td>" & drv("nombre_unidad").ToString & "</td>" &
                                                 "<td>" & Convert.ToDateTime(drv("fecha_creacion")).ToString("dd/MM/yyyy HH:mm") & "</td>" &
                                                 "</tr>"
                    Next

                Catch ex As Exception
                    MostrarToastr("error", "Error al cargar Manuales asignados: " & ex.Message.Replace("'", ""))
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


    Sub cargaTipo(id As Integer)
        sqlMain.SelectCommand = "select id, tipo_manual from tipo_manual where id= '" & id & "'"
        Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
        For Each drv As DataRowView In dv
            txtTipoManual.Text = drv("tipo_manual").ToString
            txtIdManual.Text = drv("id").ToString
        Next
        ' Cambiar el texto y acción del botón (modo actualizar)
        btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar"
        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
        btnGuardar.CommandName = "Actualizar"
        btnEliminar.Enabled = True
    End Sub


End Class