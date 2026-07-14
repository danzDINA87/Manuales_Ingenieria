
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Web.UI.HtmlControls

Public Class index1
    Inherits System.Web.UI.Page

    ' Usa la misma conexión configurada en tu web.config
    Private connectionString As String = ConfigurationManager.ConnectionStrings("sqlConnectioncustom").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Verificar si el usuario viene del login
        If Session("esAdmin") Is Nothing Then
            ' Si no hay sesión, redirigir al login
            Response.Redirect("/Index.aspx")
            Exit Sub
        End If

        ' Mostrar u ocultar el botón según el rol
        If CBool(Session("esAdmin")) = True Then
            liAdmin.Visible = True   ' Mostrar si es administrador
        Else
            liAdmin.Visible = False  '  Ocultar si NO lo es
        End If

        ' Resto de tu código existente
        If Not IsPostBack Then
            ' Si todavía quieres llenar el menú de categorías
            CargarCategorias()

            ' Cargar las secciones con carruseles de unidades por categoría
            CargarSeccionesConCards()
        End If
    End Sub

    Private Sub CargarCategorias()
        Dim query As String = "SELECT id_categoria, nombre_categoria FROM categorias WHERE estatus = 0 ORDER BY nombre_categoria"

        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, con)
                Try
                    con.Open()
                    Dim reader As SqlDataReader = cmd.ExecuteReader()

                    ' Limpiar menú por si se recarga
                    menuCategorias.Controls.Clear()

                    ' Agregar siempre la opción de INICIO
                    Dim liInicio As New HtmlGenericControl("li")
                    liInicio.InnerHtml = "<a href='index.aspx'>INICIO</a>"
                    menuCategorias.Controls.Add(liInicio)

                    While reader.Read()
                        Dim idCat As Integer = Convert.ToInt32(reader("id_categoria"))
                        Dim nombreCat As String = reader("nombre_categoria").ToString()

                        Dim li As New HtmlGenericControl("li")
                        ' Enlace hacia la sección con el id
                        li.InnerHtml = $"<a href='#categoria-{idCat}'>{nombreCat}</a>"
                        menuCategorias.Controls.Add(li)
                    End While

                Catch ex As Exception
                    Response.Write("<script>alert('Error al cargar categorías: " & ex.Message.Replace("'", "") & "');</script>")
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End Using
        End Using
    End Sub
    Private Sub CargarSeccionesConCards()
        Dim queryUnidades As String = "
    SELECT u.id, u.nombre_unidad, u.slogan, u.url, c.nombre_categoria, c.id_categoria
    FROM unidades u
    INNER JOIN categorias c ON u.fk_id_categoria = c.id_categoria
    WHERE u.estatus = 0 AND c.estatus = 0
    ORDER BY c.nombre_categoria, u.fecha_creacion
    "

        Using con As New SqlConnection(connectionString)
            con.Open()

            ' Cargar unidades
            Dim dtUnidades As New DataTable()
            Using cmdUnidades As New SqlCommand(queryUnidades, con)
                dtUnidades.Load(cmdUnidades.ExecuteReader())
            End Using

            ' Cargar manuales
            Dim dtManuales As New DataTable()
            Dim queryManuales As String = "
        SELECT m.url, tm.tipo_manual, m.fk_id_unidad
        FROM manuales m
        INNER JOIN tipo_manual tm ON m.fk_id_tipo_manual = tm.id
        WHERE m.estatus = 0
        "
            Using cmdManuales As New SqlCommand(queryManuales, con)
                dtManuales.Load(cmdManuales.ExecuteReader())
            End Using

            ' Usar StringBuilder para una mayor eficiencia en la generación de HTML
            Dim categoriaActual As String = ""
            Dim seccionHTML As New StringBuilder()
            Dim contador As Integer = 0

            For Each filaUnidad As DataRow In dtUnidades.Rows
                Dim idUnidad As Integer = Convert.ToInt32(filaUnidad("id"))
                Dim nombreUnidad As String = filaUnidad("nombre_unidad").ToString()
                Dim slogan As String = filaUnidad("slogan").ToString()
                Dim urlImagen As String = filaUnidad("url").ToString()
                Dim nombreCategoria As String = filaUnidad("nombre_categoria").ToString()

                ' Si cambia la categoría, cerrar la anterior y abrir una nueva
                If categoriaActual <> nombreCategoria Then
                    If categoriaActual <> "" Then
                        seccionHTML.Append("</div></div></div></div></div>")
                        seccionHTML.Append("<div class='separator-line-red'></div>")
                    End If

                    categoriaActual = nombreCategoria
                    contador = 0
                    Dim categoriaId As String = "categoria-" & filaUnidad("id_categoria").ToString()
                    seccionHTML.AppendFormat("
<div class='section' id='{0}'>
    <div class='container'>
        <div class='row'>
            <div class='col-md-12'>
                <div class='section-title'>
                    <h3 class='title'>{1}</h3>
                </div>
            </div>
        </div>
        <div class='row'>
", categoriaId, nombreCategoria)
                End If

                ' Abrir fila cada 3 elementos
                If contador Mod 3 = 0 Then
                    seccionHTML.Append("<div class='row'>")
                End If

                seccionHTML.AppendFormat("
    <div class='col-md-4'>
        <div class='card-custom'>
            <img src='{0}' alt='{1}'>
            <div class='card-body-custom'>
                <h5>{1}</h5>
                <p>{2}</p>
            </div>
            <div class='card-manuales'>
", urlImagen, nombreUnidad, slogan)

                ' Manuales asociados
                Dim manualesUnidad = dtManuales.Select("fk_id_unidad = " & idUnidad)
                For Each filaManual As DataRow In manualesUnidad
                    Dim urlManual As String = filaManual("url").ToString()
                    Dim tipoManual As String = filaManual("tipo_manual").ToString()
                    seccionHTML.AppendFormat("<a href='{0}' target='_blank'>{1}</a>", urlManual, tipoManual)
                Next
                seccionHTML.Append("</div></div></div>")

                contador += 1

                ' Cerrar fila después de cada grupo de 3
                If contador Mod 3 = 0 Then
                    seccionHTML.Append("</div>")
                End If
            Next

            ' Cerrar última fila y sección
            If categoriaActual <> "" Then
                seccionHTML.Append("</div></div></div></div></div>")
            End If

            phSecciones.Controls.Clear()
            phSecciones.Controls.Add(New LiteralControl(seccionHTML.ToString()))
        End Using
    End Sub


    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        BuscarUnidades()
        CargarCategorias()
    End Sub
    Private Sub BuscarUnidades()
        Dim texto As String = txtBuscar.Value.Trim()

        If texto = "" Then
            CargarSeccionesConCards()
            Exit Sub
        End If

        Dim queryUnidades As String = "
SELECT DISTINCT u.id, u.nombre_unidad, u.slogan, u.url, 
       u.fecha_creacion, 
       c.nombre_categoria, c.id_categoria
FROM unidades u
INNER JOIN categorias c ON u.fk_id_categoria = c.id_categoria
LEFT JOIN manuales m ON m.fk_id_unidad = u.id AND m.estatus = 0
LEFT JOIN tipo_manual tm ON tm.id = m.fk_id_tipo_manual
WHERE u.estatus = 0 AND c.estatus = 0
AND (
        u.nombre_unidad LIKE @busqueda OR
        u.slogan LIKE @busqueda OR
        c.nombre_categoria LIKE @busqueda OR
        tm.tipo_manual LIKE @busqueda
)
ORDER BY c.nombre_categoria, u.fecha_creacion
"

        Dim dtUnidades As New DataTable()

        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(queryUnidades, con)
                cmd.Parameters.AddWithValue("@busqueda", "%" & texto & "%")

                Try
                    con.Open()
                    dtUnidades.Load(cmd.ExecuteReader())

                Catch ex As Exception
                    Response.Write("<script>alert('Error en búsqueda: " & ex.Message.Replace("'", "") & "');</script>")
                    Exit Sub
                End Try
            End Using
        End Using

        If dtUnidades.Rows.Count = 0 Then
            phSecciones.Controls.Clear()
            phSecciones.Controls.Add(New LiteralControl("<div style='text-align:center'><h3>No se encontraron resultados</h3></div>"))

            Exit Sub
        End If
        phSecciones.Controls.Clear()

        Dim cantidad As Integer = dtUnidades.Rows.Count
        Dim palabra As String = txtBuscar.Value.Trim()

        Dim textoResultado As String

        If cantidad = 1 Then
            textoResultado = $"<h3>Se encontró 1 resultado para: <strong>{palabra}</strong></h3>"


            ' Mostrar resultados con cards

        Else
            textoResultado = $"<h3>Se encontraron {cantidad} resultados para: <strong>{palabra}</strong></h3>"


        End If

        phSecciones.Controls.Add(New LiteralControl($"<div style='text-align:center'>{textoResultado}</div>"))
        ' Mostrar resultados con cards
        MostrarResultadosBusquedaConManuales(dtUnidades)



    End Sub


    Private Sub MostrarResultadosBusquedaConManuales(dt As DataTable)
        ' Usar StringBuilder para generar el HTML
        Dim html As New StringBuilder()

        ' Variable para verificar si la categoría ya fue agregada
        Dim categoriaActual As String = ""

        ' Iterar sobre las filas de la DataTable para generar los cards
        For Each filaUnidad As DataRow In dt.Rows
            Dim idUnidad As Integer = Convert.ToInt32(filaUnidad("id"))
            Dim nombreUnidad As String = filaUnidad("nombre_unidad").ToString()
            Dim slogan As String = filaUnidad("slogan").ToString()
            Dim urlImagen As String = filaUnidad("url").ToString()
            Dim nombreCategoria As String = filaUnidad("nombre_categoria").ToString()

            ' Solo crear una nueva sección si cambiamos de categoría
            If categoriaActual <> nombreCategoria Then
                ' Si ya existe una sección abierta, cerrarla
                If categoriaActual <> "" Then
                    html.Append("</div></div></div></div>") ' Cerrar la categoría anterior
                    html.Append("<div class='separator-line-red'></div>")
                End If

                ' Abrir una nueva sección para la nueva categoría
                categoriaActual = nombreCategoria
                html.AppendFormat("
            <div class='section' id='categoria-{0}'>
                <div class='container'>
                    <div class='row'>
                        <div class='col-md-12'>
                            <div class='section-title'>
                                <h3 class='title'>{1}</h3>
                            </div>
                        </div>
                    </div>
                    <div class='row'>
            ", filaUnidad("id_categoria").ToString(), nombreCategoria)
            End If

            ' Generar los cards de las unidades
            html.AppendFormat("
            <div class='col-md-4'>
                <div class='card-custom'>
                    <img src='{0}' alt='{1}'>
                    <div class='card-body-custom'>
                        <h5>{1}</h5>
                        <p>{2}</p>
                    </div>
                    <div class='card-manuales'>
        ", urlImagen, nombreUnidad, slogan)

            ' Obtener los manuales asociados a la unidad
            Dim queryManuales As String = "
        SELECT m.url, tm.tipo_manual 
        FROM manuales m
        INNER JOIN tipo_manual tm ON m.fk_id_tipo_manual = tm.id
        WHERE m.estatus = 0 AND m.fk_id_unidad = @idUnidad
        "

            ' Crear un DataTable para almacenar los manuales de la unidad
            Dim dtManuales As New DataTable()

            Using con As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(queryManuales, con)
                    cmd.Parameters.AddWithValue("@idUnidad", idUnidad)

                    Try
                        con.Open()
                        dtManuales.Load(cmd.ExecuteReader())
                    Catch ex As Exception
                        Response.Write("<script>alert('Error al cargar los manuales: " & ex.Message.Replace("'", "") & "');</script>")
                        Exit Sub
                    End Try
                End Using
            End Using

            ' Mostrar los manuales en el card
            For Each filaManual As DataRow In dtManuales.Rows
                Dim urlManual As String = filaManual("url").ToString()
                Dim tipoManual As String = filaManual("tipo_manual").ToString()
                html.AppendFormat("<a href='{0}' target='_blank'>{1}</a><br>", urlManual, tipoManual)
            Next

            ' Cerrar el card
            html.Append("</div></div></div>")

        Next

        ' Cerrar la última fila y sección
        If categoriaActual <> "" Then
            html.Append("</div></div></div></div>")
        End If

        ' Actualizar el contenedor con los resultados de búsqueda

        phSecciones.Controls.Add(New LiteralControl(html.ToString()))

    End Sub

End Class
