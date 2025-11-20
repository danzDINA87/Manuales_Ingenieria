Imports System.Data.SqlClient

Imports System.Configuration
Imports System.IO
Public Class units

    Inherits System.Web.UI.Page

    Public CONTENIDO_TABLA_BUSQUEDA As String = ""
    Public CONTENIDO_TABLA_MANUALES As String = ""

    Private connectionString As String = ConfigurationManager.ConnectionStrings("sqlConnectioncustom").ConnectionString
    ' Cargar categorías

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
        ' Obtiene el ID desde la URL (puede venir vacío)
        ID = CType(Request.QueryString("id"), String)

        If Not IsPostBack Then
            ' Cargar tablas base
            CargarUnidades()
            CargarCategorias()

            ' Si hay un ID en la URL, carga la info de la unidad y sus manuales
            If Not String.IsNullOrEmpty(ID) Then
                cargarinformacion(ID)

                ' Convertir ID a entero y cargar los manuales de esa unidad
                Dim idUnidad As Integer
                If Integer.TryParse(ID, idUnidad) Then
                    CargarManuales(idUnidad)
                End If

            End If
        End If
    End Sub



    ' Metodo para guardar o actualizar dependiendo la condicion 
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar" Then
            ' Si el texto del botón es "Actualizar", llama al método de actualización
            btnActualizar_Click(sender, e)

        Else
            ' Si el texto es "Guardar", ejecuta el guardado normal
            GuardarUnidad()

        End If
    End Sub

    ' Método para guardar
    Private Sub GuardarUnidad()
        Dim Unidad As String = txtUnidad.Text.Trim()
        Dim Eslogan As String = txtEslogan.Text.Trim()
        Dim urlImagen As String = String.Empty ' URL que se guardará en BD
        Dim categoriaId As Integer

        '  Ruta física dentro del proyecto (carpeta admin/imagenes)
        Dim rutaCarpeta As String = Server.MapPath("~/admin/imagenes/")

        Try

            If fuImagen.HasFile Then
                Dim extension As String = Path.GetExtension(fuImagen.FileName)
                Dim nombreBase As String = "unidad"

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
                Dim nombreImagen As String = nombreBase & nuevoNumero & extension
                Dim rutaCompleta As String = Path.Combine(rutaCarpeta, nombreImagen)

                ' Guardar físicamente
                fuImagen.SaveAs(rutaCompleta)

                '  Ruta para guardar en la BD (relativa, visible por navegador)
                urlImagen = "/admin/imagenes/" & nombreImagen
            End If


            If String.IsNullOrEmpty(Unidad) Then
                MostrarToastr("warning", "El nombre de unidad no puede estar vacío.")
                txtUnidad.Focus()
                CargarUnidades()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            End If

            If String.IsNullOrEmpty(ddlCategoria.SelectedValue) Then
                MostrarToastr("warning", "Debe seleccionar una categoría.")
                ddlCategoria.Focus()
                CargarUnidades()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            Else
                categoriaId = Convert.ToInt32(ddlCategoria.SelectedValue)
            End If

            If String.IsNullOrWhiteSpace(Eslogan) Then
                MostrarToastr("warning", "El Eslogan no puede estar vacío.")
                txtEslogan.Focus()
                CargarUnidades()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            End If

            If String.IsNullOrEmpty(txtIdUnidad.Text) AndAlso Not fuImagen.HasFile Then
                MostrarToastr("warning", "Debe seleccionar una imagen .")
                fuImagen.Focus()
                CargarUnidades()
                ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                Return
            End If

            Using con As New SqlConnection(connectionString)
                con.Open()

                ' Verificar duplicado
                Dim queryVerificar As String = "SELECT COUNT(*) FROM unidades WHERE nombre_unidad = @Nombre AND estatus = 0"
                Using cmdVerificar As New SqlCommand(queryVerificar, con)
                    cmdVerificar.Parameters.AddWithValue("@Nombre", Unidad)
                    Dim existe As Integer = Convert.ToInt32(cmdVerificar.ExecuteScalar())
                    If existe > 0 Then
                        MostrarToastr("warning", "Esta unidad ya existe.")
                        LimpiarCampos()
                        CargarUnidades()
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        Return
                    End If
                End Using

                ' Insertar registro
                Dim queryInsertar As String = "
                INSERT INTO unidades 
                    (fk_id_usuario_creador, fk_id_categoria, nombre_unidad, slogan, fecha_creacion, estatus, url)
                VALUES 
                    (@Usuario, @Categoria, @Nombre, @Slogan, @Fecha, @Estatus, @Url)
            "

                Using cmdInsertar As New SqlCommand(queryInsertar, con)
                    cmdInsertar.Parameters.AddWithValue("@Usuario", 1)
                    cmdInsertar.Parameters.AddWithValue("@Categoria", categoriaId)
                    cmdInsertar.Parameters.AddWithValue("@Nombre", Unidad)
                    cmdInsertar.Parameters.AddWithValue("@Slogan", Eslogan)
                    cmdInsertar.Parameters.AddWithValue("@Fecha", DateTime.Now)
                    cmdInsertar.Parameters.AddWithValue("@Estatus", 0)
                    cmdInsertar.Parameters.AddWithValue("@Url", urlImagen)
                    cmdInsertar.ExecuteNonQuery()
                End Using
            End Using


            MostrarToastr("success", "Unidad guardada correctamente.")
            LimpiarCampos()
            CargarUnidades()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)

        Catch ex As Exception
            MostrarToastr("error", "Error al guardar: " & ex.Message.Replace("'", ""))
            LimpiarCampos()
            CargarUnidades()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
        End Try
    End Sub

    ' Método para eliminar (cambiar estatus a 1)
    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim idUnidad As String = txtIdUnidad.Text.Trim()
        ' Validar que haya seleccionado una categoría
        If String.IsNullOrEmpty(idUnidad) Then
            MostrarToastr("warning", "Debe seleccionar una Unidad para eliminar.")
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If

        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Verificar si la categoría está asignada a alguna unidad
                Dim validarQuery As String = "SELECT COUNT(*) FROM manuales WHERE fk_id_unidad = @Id AND estatus = 0"
                Using validarCmd As New SqlCommand(validarQuery, con)
                    validarCmd.Parameters.AddWithValue("@Id", idUnidad)
                    Dim cantidadUnidades As Integer = Convert.ToInt32(validarCmd.ExecuteScalar())

                    If cantidadUnidades > 0 Then
                        MostrarToastr("warning", "No se puede eliminar la Unidad porque está asignada a una o más  manuales.")
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        CargarUnidades()
                        CargarManuales(idUnidad)
                        Return
                    End If
                End Using

                ' Actualizar el estatus a 1 (inactivo)
                Dim query As String = "UPDATE unidades SET estatus = 1 WHERE id = @Id"
                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Id", idUnidad)
                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()
                    If filasAfectadas > 0 Then
                        CargarUnidades()
                        MostrarToastr("success", "Categoría eliminada correctamente.")
                        LimpiarCampos()
                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        UpdatePanel1.Update()
                        btnEliminar.Enabled = False
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""
                        imgServidor.Visible = False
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

    'carga Declare elementos en el campo categoria
    Private Sub CargarCategorias()
        Using con As New SqlConnection(connectionString)
            con.Open()
            Dim query As String = "SELECT id_categoria, nombre_categoria FROM categorias WHERE estatus = 0"
            Using cmd As New SqlCommand(query, con)
                Using reader = cmd.ExecuteReader()
                    ddlCategoria.DataSource = reader
                    ddlCategoria.DataTextField = "nombre_categoria"
                    ddlCategoria.DataValueField = "id_categoria"
                    ddlCategoria.DataBind()
                End Using
            End Using
        End Using
        ddlCategoria.Items.Insert(0, New ListItem("-Seleccione-", "")) 'opción por defecto
    End Sub

    ' Cargar Unidades a la tabla 


    Private Sub CargarUnidades()
        Using con As New SqlConnection(connectionString)
            ' Consulta con INNER JOIN
            Dim query As String = "
            SELECT u.id,
                   u.fk_id_categoria,
                   c.nombre_categoria,
                   u.nombre_unidad,
                   u.slogan,
                   u.fecha_creacion
            FROM unidades u
            INNER JOIN categorias c ON u.fk_id_categoria = c.id_categoria
            WHERE u.estatus = 0 
            ORDER BY u.fecha_creacion DESC
        "
            Using cmd As New SqlCommand(query, con)
                Try
                    CONTENIDO_TABLA_BUSQUEDA = ""
                    sqlMain.SelectCommand = query
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)
                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_BUSQUEDA &= "<tr ondblclick='$(location).attr(""href"",""units.aspx?id=" & drv("id").ToString & """);'>" &
                        "<td>" & drv("id").ToString & "</td>" &
                        "<td>" & drv("nombre_categoria").ToString & "</td>" &
                        "<td>" & drv("nombre_unidad").ToString & "</td>" &
                        "<td>" & drv("slogan").ToString & "</td>" &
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


    Private Sub CargarManuales(Optional idUnidad As Integer = 0)
        Using con As New SqlConnection(connectionString)
            ' Consulta con filtro por unidad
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
        "

            ' Si llega un id de unidad, filtra los manuales por esa unidad
            If idUnidad > 0 Then
                query &= " AND u.fk_id_unidad = @idUnidad"
            End If

            query &= " ORDER BY u.fecha_creacion DESC"

            Using cmd As New SqlCommand(query, con)
                Try
                    ' Agregar parámetro si se filtra
                    If idUnidad > 0 Then
                        cmd.Parameters.AddWithValue("@idUnidad", idUnidad)
                    End If

                    sqlMain.SelectCommand = query
                    sqlMain.SelectParameters.Clear()

                    If idUnidad > 0 Then
                        sqlMain.SelectParameters.Add("idUnidad", idUnidad.ToString())
                    End If

                    CONTENIDO_TABLA_MANUALES = ""
                    Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)

                    For Each drv As DataRowView In dv
                        CONTENIDO_TABLA_MANUALES &= "<tr ondblclick='$(location).attr(""href"",""manuales.aspx?id=" & drv("id").ToString & """);'>" &
                        "<td>" & drv("id").ToString & "</td>" &
                        "<td>" & drv("tipo_manual").ToString & "</td>" &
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
        Dim script As String = $"setTimeout(function() {{ toastr.{tipo}('{mensaje.Replace("'", "\'")}'); }}, 100);"
        ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), Guid.NewGuid().ToString(), script, True)
    End Sub

    'metododo para al darle doble click se carga la informacion

    Sub cargarinformacion(id As Integer)
        sqlMain.SelectCommand = "SELECT id, fk_id_categoria, nombre_unidad, slogan, url FROM unidades WHERE id = '" & id & "'"
        Dim dv As DataView = DirectCast(sqlMain.Select(DataSourceSelectArguments.Empty), DataView)

        For Each drv As DataRowView In dv
            txtIdUnidad.Text = drv("id").ToString()
            ddlCategoria.Text = drv("fk_id_categoria").ToString()
            txtUnidad.Text = drv("nombre_unidad").ToString()
            txtEslogan.Text = drv("slogan").ToString()

            '  Cargar imagen guardada (si existe)
            ' Dentro de cargarinformacion(id)
            If Not IsDBNull(drv("url")) AndAlso Not String.IsNullOrEmpty(drv("url").ToString()) Then
                Dim urlImagen As String = drv("url").ToString()
                imgServidor.ImageUrl = urlImagen & "?v=" & DateTime.Now.Ticks.ToString()
                imgServidor.Visible = True
            Else
                imgServidor.ImageUrl = ""
                imgServidor.Visible = False
            End If
        Next
        ' Cambiar el texto y acción del botón (modo actualizar)
        btnGuardar.Text = "<i class='fas fa-save'></i> Actualizar"
        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
        btnGuardar.CommandName = "Actualizar"
        btnEliminar.Enabled = True
    End Sub


    'metodo para limpiar campos
    Private Sub LimpiarCampos()
        ' Limpiar TextBox
        txtUnidad.Text = ""
        txtEslogan.Text = ""
        txtIdUnidad.Text = ""
        ' Resetear DropDownList
        ddlCategoria.SelectedIndex = 0
    End Sub
    Protected Sub btnActualizar_Click(sender As Object, e As EventArgs)
        Dim idUnidad As String = txtIdUnidad.Text.Trim()
        Dim Unidad As String = txtUnidad.Text.Trim()
        Dim Eslogan As String = txtEslogan.Text.Trim()
        Dim categoriaId As Integer
        Dim urlImagen As String = String.Empty

        ' Ruta dentro del proyecto
        Dim rutaCarpeta As String = Server.MapPath("~/admin/imagenes/")

        ' Validaciones
        If String.IsNullOrEmpty(idUnidad) Then
            MostrarToastr("warning", "Debe seleccionar una unidad para actualizar.")
            CargarManuales(idUnidad)
            CargarUnidades()
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If

        If String.IsNullOrEmpty(Unidad) Then
            MostrarToastr("warning", "El nombre de unidad no puede estar vacío.")
            CargarUnidades()
            CargarManuales(idUnidad)
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            txtUnidad.Focus()
            Return
        End If

        If String.IsNullOrEmpty(ddlCategoria.SelectedValue) Then
            MostrarToastr("warning", "Debe seleccionar una categoría.")
            CargarUnidades()
            CargarManuales(idUnidad)
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            ddlCategoria.Focus()
            Return
        Else
            categoriaId = Convert.ToInt32(ddlCategoria.SelectedValue)
        End If

        If String.IsNullOrWhiteSpace(Eslogan) Then
            MostrarToastr("warning", "El Eslogan no puede estar vacío.")
            txtEslogan.Focus()
            CargarUnidades()
            CargarManuales(idUnidad)
            ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
            Return
        End If

        ' Si el usuario sube una nueva imagen
        If fuImagen.HasFile Then
            Dim extension As String = Path.GetExtension(fuImagen.FileName)
            Dim nombreBase As String = "unidad"

            ' Buscar el número más alto entre los archivos existentes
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

            ' Crear nuevo nombre y guardar en disco
            Dim nuevoNumero As Integer = maxNumero + 1
            Dim nombreImagen As String = nombreBase & nuevoNumero & extension
            Dim rutaCompleta As String = Path.Combine(rutaCarpeta, nombreImagen)
            fuImagen.SaveAs(rutaCompleta)

            ' Nueva URL relativa para la BD
            urlImagen = "/admin/imagenes/" & nombreImagen

            ' Limpiar imagen antigua del formulario
            imgServidor.ImageUrl = ""
            imgServidor.Visible = False
        End If

        ' Actualizar datos en BD
        Using con As New SqlConnection(connectionString)
            Try
                con.Open()

                ' Si se subió una nueva imagen, actualizar el campo url también
                Dim query As String
                If Not String.IsNullOrEmpty(urlImagen) Then
                    query = "UPDATE unidades 
                         SET fk_id_categoria = @Categoria, 
                             nombre_unidad = @Nombre, 
                             slogan = @Slogan, 
                             url = @Url 
                         WHERE id = @Id"
                Else
                    query = "UPDATE unidades 
                         SET fk_id_categoria = @Categoria, 
                             nombre_unidad = @Nombre, 
                             slogan = @Slogan 
                         WHERE id = @Id"
                End If

                Using cmd As New SqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@Categoria", categoriaId)
                    cmd.Parameters.AddWithValue("@Nombre", Unidad)
                    cmd.Parameters.AddWithValue("@Slogan", Eslogan)
                    cmd.Parameters.AddWithValue("@Id", idUnidad)

                    If Not String.IsNullOrEmpty(urlImagen) Then
                        cmd.Parameters.AddWithValue("@Url", urlImagen)
                    End If

                    Dim filasAfectadas As Integer = cmd.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        MostrarToastr("success", "Unidad actualizada correctamente.")

                        ' Limpiar campos y recargar tabla
                        LimpiarCampos()
                        CargarUnidades()

                        ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "", "RunSearchTableJS();", True)
                        UpdatePanel1.Update()
                        imgServidor.Visible = False
                        btnEliminar.Enabled = False
                        btnGuardar.Text = "<i class='fas fa-save'></i> Guardar"
                        btnGuardar.CssClass = "btn btn-primary btn-flat btn-sm text-white"
                        btnGuardar.CommandName = ""


                    Else
                        MostrarToastr("error", "No se encontró la unidad seleccionada.")
                    End If
                End Using

            Catch ex As Exception
                MostrarToastr("error", "Error al actualizar: " & ex.Message.Replace("'", ""))
            End Try
        End Using
    End Sub

End Class