Imports System.Data.SqlClient
Imports System.Configuration

Partial Class Index
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim correo As String = txtUsuario.Text.Trim()
        Dim contrasena As String = txtPassword.Text.Trim()

        ' Obtener la cadena de conexión del Web.config
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("sqlConnectioncustom").ConnectionString

        Using connection As New SqlConnection(connectionString)
            Dim query As String = "SELECT nombre, correo, administrador, estatus FROM usuarios WHERE correo = @correo AND contrasena = @contrasena"


            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@correo", correo)
                command.Parameters.AddWithValue("@contrasena", contrasena)

                Try
                    connection.Open()
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            Dim estatus As Integer = reader("estatus")
                            Dim administrador As Integer = reader("administrador")

                            If estatus = 1 Then
                                ' Guardamos si es administrador o no en sesión
                                Session("esAdmin") = (administrador = 1)

                                ' Guardamos también el nombre y correo del usuario logueado
                                Session("nombreUsuario") = reader("nombre").ToString()
                                Session("correoUsuario") = reader("correo").ToString()

                                ' Redirigimos al módulo principal
                                Response.Redirect("/admin/index.aspx")
                            Else
                                LimpiarCampos()

                            End If

                        Else
                            'litMensaje.Text = "<div class=""alert alert-danger mensaje-centro"" role=""alert"">Credenciales incorrectas</div>"


                            LimpiarCampos()

                        End If

                    End Using
                Catch ex As Exception
                    'litMensaje.Text = "<div class=""alert alert-danger"" role=""alert"">Error de conexión: " & ex.Message & "</div>"

                    LimpiarCampos() '
                End Try
            End Using
        End Using
    End Sub

    ' Método para limpiar los campos
    Private Sub LimpiarCampos()
        txtUsuario.Text = ""
        txtPassword.Text = ""
        txtUsuario.Focus()
    End Sub


End Class