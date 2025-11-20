Imports System.Data.SqlClient
Imports System.IO

Public Class manuales
    Inherits System.Web.UI.Page
    Public CONTENIDO_TABLA_BUSQUEDA As String = ""
    Public CONTENIDO_TABLA_UNIDADES As String = ""
    Private connectionString As String = ConfigurationManager.ConnectionStrings("sqlConnectioncustom").ConnectionString
    'metodo para activar el cessar sesion 
    Protected Sub btnCerrarSesion_Click(sender As Object, e As EventArgs)
        CerrarSesion() ' Llamamos al método que creamos
    End Sub
    'metodo cerrar sesion
    Public Sub CerrarSesion()
        ' Limpiar la sesión
        Session.Abandon()
        Session.Clear()

        ' Si usas Forms Authentication
        ' System.Web.Security.FormsAuthentication.SignOut()

        ' Redirigir al login
        Response.Redirect("~/logout.aspx")
    End Sub


    ' Cargar categorías
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        ' Verificar si el usuario inició sesión
        If Session("nombreUsuario") Is Nothing Then
            Response.Redirect("/Index.aspx")
            Exit Sub
        End If

        '  Mostrar el nombre en el encabezado
        ' Cargar menú lateral SIMPLE
        Dim acc As New Access()
        Session("SIDE_MENU") = acc.LoadSideMenu()
        lblUsuario.Text = Session("nombreUsuario").ToString()

        ID = CType(Request.QueryString("id"), String)

        If Not IsPostBack Then
            CargarManuales()
            CargarTipos()
            CargarUnidades()
            'Load Worker
            If ID <> "" Then cargarinformacion(ID)


        End If
    End Sub

    ' Metodo para guardar o actualizar dependiendo la condicion 
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar" Then
            ' Si el texto del botón es "Actualizar", llama al método de actualización
            btnActualizar_Click(sender, e)
        Else
            ' Si el texto es "Guardar", ejecuta el guardado normal
            GuardarManuales()

        End If
    End Sub
    'metodo guardar
    Private Sub GuardarManuales()

        Dim urlDocumento As String = String.Empty ' URL que se guardará en BD
        Dim manualId As Integer
        Dim unidadId As Integer

        '  Ruta física dentro del proyecto (carpeta admin/imagenes)
        Dim rutaCarpeta As String = Server.MapPath("~/admin/documentos/")

        Try

            If fuDocumento.HasFile Then
                Dim extension As String = Path.GetExtension(fuDocumento.FileName)
                Dim nombreBase As String = "manual"

                ' Buscar el número más alto en los archivos existentes
                Dim archivosExistentes = Directory.GetFiles(rutaCarpeta, nombreBase & "*.*")
                Dim maxNumero As Integer = 0
                For Each archivo In archivosExistentes
                    Dim nombreArchivo As String = Path.GetFileNameWithoutExtension(archivo)
                    If nombreArchivo.StartsWith(nombreBase) Then
                        Dim numeroStr As String = nombreArchivo.Substring(nombreBase.Length)
                        Dim numero As Integer
                        If Integer.TryParse(numeroStr, numero) AndAlso numero > maxNumero Then
                            maxNumero = numero
                        End If
                    End If
                Next

                ' Crear el nuevo nombre usando el siguiente número
                Dim nuevoNumero As Integer = maxNumero + 1
                Dim nombreDocumento As String = nombreBase & nuevoNumero & extension
                Dim rutaCompleta As String = Path.Combine(rutaCarpeta, nombreDocumento)

                ' Guardar físicamente
                fuDocumento.SaveAs(rutaCompleta)

                '  Ruta para guardar en la BD (relativa, visible por navegador)
                urlDocumento = "/admin/documentos/" & nombreDocumento
            End If


            If String.IsNullOrEmpty(ddlUnidad.SelectedValue) Then
                MostrarToastr("error", "Debe seleccionar una unidad.")
                ddlUnidad.Focus()
                CargarManuales()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            Else
                unidadId = Convert.ToInt32(ddlUnidad.SelectedValue)
            End If

            If String.IsNullOrEmpty(ddlManual.SelectedValue) Then
                MostrarToastr("error", "Debe seleccionar un tipo de manual .")
                ddlManual.Focus()
                CargarManuales()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            Else
                manualId = Convert.ToInt32(ddlManual.SelectedValue)
            End If

            If String.IsNullOrEmpty(txtIdManual.Text) AndAlso Not fuDocumento.HasFile Then
                MostrarToastr("error", "Debe seleccionar una documento .")
                fuDocumento.Focus()
                CargarManuales()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            End If




            Using con As New SqlConnection(connectionString)
                con.Open()



                ' Insertar registro
                Dim queryInsertar As String = "
                INSERT INTO manuales
                    (fk_id_unidad,fk_id_tipo_manual,fk_id_usuario_creador, fecha_creacion, estatus, url)
                VALUES 
                    (@Unidad,@Manual, @Usuario, @Fecha, @Estatus, @Url)
            "

                Using cmdInsertar As New SqlCommand(queryInsertar, con)
                    cmdInsertar.Parameters.AddWithValue("@Unidad", unidadId)
                    cmdInsertar.Parameters.AddWithValue("@Manual", manualId)
                    cmdInsertar.Parameters.AddWithValue("@Usuario", 1)
                    cmdInsertar.Parameters.AddWithValue("@Fecha", DateTime.Now)
                    cmdInsertar.Parameters.AddWithValue("@Estatus", 0)
                    cmdInsertar.Parameters.AddWithValue("@Url", urlDocumento)
                    cmdInsertar.ExecuteNonQuery()
                End Using
            End Using
            MostrarToastr("success", "Manual  asignado  correctamente.")
            LimpiarCampos()
            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)

        Catch ex As Exception
            MostrarToastr("error", "Error al guardar: " & ex.Message.Replace("'", ""))

            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
        End Try
    End Sub
    'Metodo eliminar
    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim idManual As String = txtIdManual.Text.Trim()
        ' Validar que haya seleccionado una categoría
        If String.IsNullOrEmpty(idManual) Then
            MostrarToastr("error", "Debe seleccionar una asignacion  para eliminar.")
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            CargarManuales()

            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Actualizar el estatus a 1 (inactivo)
                Dim query As String = "UPDATE manuales SET estatus = 1 WHERE id = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Id", idManual)
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()
                    If filasAfectadas > 0 Then

                        MostrarToastr("success", "Categoría eliminada correctamente.")
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        CargarManuales()
                        UpdatePanel1.Update()
                        btnEliminar.Enabled = False
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""
                        pdfVistaPrevia.Style("display") = "none"
                        LimpiarCampos()
                    Else
                        MostrarToastr("error", "No se encontró la categoría seleccionada.")
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        CargarManuales()
                    End If
                End Using
            Catch ex As Exception
                MostrarToastr("error", "Error al eliminar: " & ex.Message.Replace("'", ""))
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                CargarManuales()
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End Using
    End Sub

    'Cragr unidades
    Private Sub CargarUnidades()
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim query As String = "SELECT id, nombre_unidad FROM unidades WHERE estatus = 0"
            Using cmd As New SqlCommand(query, con)
                Using reader = cmd.ExecuteReader()
                    ddlUnidad.DataSource = reader
                    ddlUnidad.DataTextField = "nombre_unidad"
                    ddlUnidad.DataValueField = "id"
                    ddlUnidad.DataBind()
                End Using
            End Using
        End Using
        ddlUnidad.Items.Insert(0, New ListItem("-Seleccione-", "")) 'opción por defecto
    End Sub
    'Cargar tipo de manual

    Private Sub CargarTipos(Optional ByVal unidadId As Integer = 0)
        Using con As New SqlConnection(connectionString)
            con.Open()

            Dim query As String = "
                SELECT id, tipo_manual 
                FROM tipo_manual 
                WHERE estatus = 0
            "

            If unidadId > 0 Then
                query &= "
                    AND id NOT IN (
                        SELECT fk_id_tipo_manual 
                        FROM manuales 
                        WHERE fk_id_unidad = @UnidadId AND estatus = 0
                    )"
            End If

            Using cmd As New SqlCommand(query, con)
                If unidadId > 0 Then
                    cmd.Parameters.AddWithValue("@UnidadId", unidadId)
                End If
                Using reader = cmd.ExecuteReader()
                    ddlManual.DataSource = reader
                    ddlManual.DataTextField = "tipo_manual"
                    ddlManual.DataValueField = "id"
                    ddlManual.DataBind()
                End Using
            End Using
        End Using
        ddlManual.Items.Insert(0, New ListItem("-Seleccione-", ""))
    End Sub


    Protected Sub ddlUnidad_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlUnidad.SelectedIndexChanged
        If Not String.IsNullOrEmpty(ddlUnidad.SelectedValue) Then
            Dim unidadId As Integer = Convert.ToInt32(ddlUnidad.SelectedValue)
            CargarTipos(unidadId)
            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
        Else
            CargarTipos()
            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
        End If
    End Sub

    ' Cargar Unidades a la tabla 
    Private Sub CargarManuales()
        Using con As New SqlConnection(connectionString)
            ' Consulta con INNER JOIN
            Dim query As String = "
           SELECT 
                u.id,
                u.fk_id_unidad,
                uni.nombre_unidad,
                u.fk_id_tipo_manual,
                tm.tipo_manual,
                u.fecha_creacion
            FROM manuales u
            INNER JOIN unidades uni 
                ON u.fk_id_unidad = uni.id
            INNER JOIN tipo_manual tm 
                ON u.fk_id_tipo_manual = tm.id
            WHERE u.estatus = 0
            ORDER BY u.fecha_creacion DESC
        "

            Using cmd As New SqlCommand(query, con)
                Try
                    CONTENIDO_TABLA_BUSQUEDA = ""
                    sqlMain.SelectCommand = query
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)

                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_BUSQUEDA &= "<tr ondblclick='$(location).attr(""href"",""manuales.aspx?id=" & drv("id").ToString & """);'>" &
                        "<td>" & drv("id").ToString & "</td>" &
                        "<td>" & drv("nombre_unidad").ToString & "</td>" &
                        "<td>" & drv("tipo_manual").ToString & "</td>" &
                        "<td>" & Convert.ToDateTime(drv("fecha_creacion")).ToString("dd/MM/yyyy HH:mm") & "</td>" &
                        "</tr>"
                    Next

                Catch ex As Exception
                    MostrarToastr("error", "Error al cargar Manuales aignados: " & ex.Message.Replace("'", ""))
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End Using
        End Using
    End Sub

    'Funcion para caragr informacion de la tabla al formualrio
    Sub cargarinformacion(id As Integer)
        sqlMain.SelectCommand = "SELECT id, fk_id_unidad,fk_id_tipo_manual, url FROM manuales WHERE id = '" & id & "'"
        Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
        For Each drv As DataRowView In dv
            txtIdManual.Text = drv("id").ToString()
            ddlUnidad.Text = drv("fk_id_unidad").ToString()
            ddlManual.Text = drv("fk_id_tipo_manual").ToString()
            ' Cargar imagen guardada (si existe)
            ' Dentro de cargarinformacion(id)
            If Not IsDBNull(drv("url")) AndAlso Not String.IsNullOrEmpty(drv("url").ToString()) Then
                Dim urlDocumento As String = drv("url").ToString()
                pdfVistaPrevia.Src = urlDocumento & "?v=" & DateTime.Now.Ticks.ToString()
                pdfVistaPrevia.Style("display") = "block"
            Else
                pdfVistaPrevia.Src = "#"
                pdfVistaPrevia.Style("display") = "none"
            End If
        Next
        ' Cambiar el texto y acción del botón (modo actualizar)
        btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar"
        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
        btnGuardar.CommandName = "Actualizar"
        btnEliminar.Enabled = True
    End Sub
    ' Función reutilizable para mostrar Toastr
    Private Sub MostrarToastr(tipo As String, mensaje As String)
        Dim script As String = $"setTimeout(function() {{ toastr.{tipo}('{mensaje.Replace("'", "\'")}'); }}, 100);"
        ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), Guid.NewGuid().ToString(), script, True)
    End Sub
    'Metodo actualizar
    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)
        Dim urlDocumento As String = String.Empty ' URL que se guardará en BD
        Dim idManual As String = txtIdManual.Text.Trim()
        Dim manualId As Integer
        Dim unidadId As Integer

        ' Ruta dentro del proyecto
        Dim rutaCarpeta As String = Server.MapPath("~/admin/documentos/")

        ' Validaciones
        If String.IsNullOrEmpty(idManual) Then
            MostrarToastr("error", "Debe seleccionar una asignacion para actualizar.")
            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If


        If String.IsNullOrEmpty(ddlUnidad.SelectedValue) Then
            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            MostrarToastr("error", "Debe seleccionar una Unidad.")
            ddlUnidad.Focus()
            Return
        Else
            unidadId = Convert.ToInt32(ddlUnidad.SelectedValue)
        End If

        If String.IsNullOrEmpty(ddlManual.SelectedValue) Then
            CargarManuales()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            MostrarToastr("error", "Debe seleccionar una tipo de manual.")
            ddlManual.Focus()
            Return
        Else
            manualId = Convert.ToInt32(ddlManual.SelectedValue)
        End If


        ' Si el usuario sube una nuevo doucmento 

        If fuDocumento.HasFile Then
            Dim extension As String = Path.GetExtension(fuDocumento.FileName)
            Dim nombreBase As String = "manual"

            ' Buscar el número más alto en los archivos existentes
            Dim archivosExistentes = Directory.GetFiles(rutaCarpeta, nombreBase & "*.*")
            Dim maxNumero As Integer = 0
            For Each archivo In archivosExistentes
                Dim nombreArchivo As String = Path.GetFileNameWithoutExtension(archivo)
                If nombreArchivo.StartsWith(nombreBase) Then
                    Dim numeroStr As String = nombreArchivo.Substring(nombreBase.Length)
                    Dim numero As Integer
                    If Integer.TryParse(numeroStr, numero) AndAlso numero > maxNumero Then
                        maxNumero = numero
                    End If
                End If
            Next

            ' Crear el nuevo nombre usando el siguiente número
            Dim nuevoNumero As Integer = maxNumero + 1
            Dim nombreDocumento As String = nombreBase & nuevoNumero & extension
            Dim rutaCompleta As String = Path.Combine(rutaCarpeta, nombreDocumento)

            ' Guardar físicamente
            fuDocumento.SaveAs(rutaCompleta)

            '  Ruta para guardar en la BD (relativa, visible por navegador)
            urlDocumento = "/admin/documentos/" & nombreDocumento
        End If


        ' Actualizar datos en BD


        Using con As New SqlConnection(connectionString)
                    Try
                        con.Open()

                Dim validarQuery As String = "SELECT COUNT(*) FROM manuales 
                                          WHERE fk_id_unidad = @Unidad 
                                          AND fk_id_tipo_manual = @Manual 
                                          AND id <> @Id 
                                          AND estatus = 0"

                Using cmdValidar As New SqlCommand(validarQuery, con)
                    cmdValidar.Parameters.AddWithValue("@Unidad", unidadId)
                    cmdValidar.Parameters.AddWithValue("@Manual", manualId)
                    cmdValidar.Parameters.AddWithValue("@Id", idManual)

                    Dim existe As Integer = Convert.ToInt32(cmdValidar.ExecuteScalar())

                    If existe > 0 Then

                        MostrarToastr("error", "Ya existe un manual activo asignado a esta Unidad con el mismo tipo.")
                        CargarManuales()
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        Return
                    End If
                End Using




                ' Si se subió una nueva imagen, actualizar el campo url también
                Dim query As String
                        If Not String.IsNullOrEmpty(urlDocumento) Then
                            query = "UPDATE manuales 
                     SET fk_id_unidad = @Unidad, 
                         fk_id_tipo_manual  = @Manual,                              
                         url = @Url 
                     WHERE id = @Id"
                        Else
                            query = "UPDATE manuales
                     SET fk_id_unidad = @Unidad, 
                         fk_id_tipo_manual  = @Manual     
                     WHERE id = @Id"
                        End If

                        Using cmd As New SqlCommand(query, con)
                            cmd.Parameters.AddWithValue("@Unidad", unidadId)
                            cmd.Parameters.AddWithValue("@Manual", manualId)
                            cmd.Parameters.AddWithValue("@Id", idManual)

                            If Not String.IsNullOrEmpty(urlDocumento) Then
                                cmd.Parameters.AddWithValue("@Url", urlDocumento)
                            End If

                            Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                            If filasAfectadas > 0 Then
                                MostrarToastr("success", "Asignación de manual actualizada correctamente.")
                                CargarManuales()
                                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                                UpdatePanel1.Update()
                                pdfVistaPrevia.Style("display") = "none"
                                btnEliminar.Enabled = False
                                btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                                btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                                btnGuardar.CommandName = ""
                                LimpiarCampos()
                            Else
                                MostrarToastr("error", "No se encontró la unidad seleccionada.")
                                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                                CargarManuales()
                            End If
                        End Using

                    Catch ex As Exception
                        MostrarToastr("error", "Error al actualizar: " & ex.Message.Replace("'", ""))
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        CargarManuales()
                    End Try
                End Using

    End Sub
    'metodo limpiar campos
    Private Sub LimpiarCampos()

        txtIdManual.Text = ""
        ' Resetear DropDownList
        ddlManual.SelectedIndex = 0
        ddlUnidad.SelectedIndex = 0
    End Sub



End Class