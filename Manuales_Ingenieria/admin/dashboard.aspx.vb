Imports System.Data.SqlClient

Public Class dashboard
    Inherits System.Web.UI.Page
    Public CONTENIDO_TABLA_BUSQUEDA As String = ""


    Private connectionString As String = ConfigurationManager.ConnectionStrings("sqlConnectioncustom").ConnectionString
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarUnidades()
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

        '  Mostrar el nombre en el encabezado

        Dim ID As String = Request.QueryString("id")

        If Not IsPostBack Then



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
                        CONTENIDO_TABLA_BUSQUEDA &= "<tr ondblclick='window.open(""units.aspx?id=" & drv("id").ToString & """, ""_blank"");'>" &
                        "<td>" & drv("id").ToString & "</td>" &
                        "<td>" & drv("nombre_categoria").ToString & "</td>" &
                        "<td>" & drv("nombre_unidad").ToString & "</td>" &
                        "<td>" & drv("slogan").ToString & "</td>" &
                        "</tr>"
                    Next

                Catch ex As Exception
                    MostrarToastr("error", "Error al cargar Dashboard : " & ex.Message.Replace("'", ""))
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End Using
        End Using
    End Sub

    Private Sub MostrarToastr(tipo As String, mensaje As String)
        Dim script As String = $"setTimeout(function() {{ toastr.{tipo}('{mensaje.Replace("'", "\'")}'); }}, 100);"
        ScriptManager.RegisterStartupScript(Me.Page, Me.Page.GetType(), Guid.NewGuid().ToString(), script, True)
    End Sub

End Class