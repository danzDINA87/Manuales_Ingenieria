Public Class Access

    ' Función que devuelve "active" si la página actual coincide
    Public Function SetActive(pageName As String) As String
        Dim currentPage As String = HttpContext.Current.Request.Url.Segments.Last().ToLower()
        If currentPage = pageName.ToLower() Then
            Return "active"
        End If
        Return ""
    End Function


    Public Function LoadSideMenu() As String

        Dim menu As String = $"
            <!-- DASHBOARD -->
            <li class='nav-item'>
                <a href='dashboard.aspx' class='nav-link {SetActive("dashboard.aspx")}' >
                    <i class='nav-icon fas fa-home'></i>
                    <p>Dashboard</p>
                </a>
            </li>

            <!-- UNIDADES -->
            <li class='nav-item'>
                <a href='units.aspx' class='nav-link {SetActive("units.aspx")}'>
                    <i class='nav-icon fas fa-truck'></i>
                    <p>Unidades</p>
                </a>
            </li>

            <!-- MANUALES -->
            <li class='nav-item'>
                <a href='manuales.aspx' class='nav-link {SetActive("manuales.aspx")}'>
                    <i class='nav-icon fas fa-book-open'></i>
                    <p>Manuales</p>
                </a>
            </li>

            <!-- TIPOS DE MANUAL -->
            <li class='nav-item'>
                <a href='tipo_manual.aspx' class='nav-link {SetActive("tipo_manual.aspx")}'>
                    <i class='nav-icon fas fa-book'></i>
                    <p>Tipos de Manual</p>
                </a>
            </li>

            <!-- CATEGORIAS -->
            <li class='nav-item'>
                <a href='categoria.aspx' class='nav-link {SetActive("categoria.aspx")}'>
                    <i class='nav-icon fas fa-list-alt'></i>
                    <p>Categorías</p>
                </a>
            </li>
        "

        Return menu

    End Function

End Class
