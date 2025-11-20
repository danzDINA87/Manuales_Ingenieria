Public Class Access

    Public Function LoadSideMenu() As String

        Dim menu As String = $"
            <!-- DASHBOARD -->
            <li class='nav-item'>
                <a href='dashboard.aspx' class='nav-link'>
                    <i class='nav-icon fas fa-home'></i>
                    <p>Dashboard</p>
                </a>
            </li>

            <!-- UNIDADES -->
            <li class='nav-item'>
                <a href='units.aspx' class='nav-link'>
                    <i class='nav-icon fas fa-truck'></i>
                    <p>Unidades</p>
                </a>
            </li>

            <!-- MANUALES -->
            <li class='nav-item'>
                <a href='manuales.aspx' class='nav-link'>
                    <i class='nav-icon fas fa-book-open'></i>
                    <p>Manuales</p>
                </a>
            </li>

            <!-- TIPOS DE MANUAL -->
            <li class='nav-item'>
                <a href='tipo_manual.aspx' class='nav-link'>
                    <i class='nav-icon fas fa-book'></i>
                    <p>Tipos de Manual</p>
                </a>
            </li>

            <!-- CATEGORIAS -->
            <li class='nav-item'>
                <a href='categoria.aspx' class='nav-link'>
                    <i class='nav-icon fas fa-list-alt'></i>
                    <p>Categorías</p>
                </a>
            </li>
        "

        Return menu

    End Function

End Class

