Imports System.Data.SqlClient

Public Class Conexion
    Private Shared conexion As SqlConnection

    Public Shared Function ObtenerConexion() As SqlConnection
        If conexion Is Nothing Then
            conexion = New SqlConnection("Data Source=.;Initial Catalog=CINE;Integrated Security=True")
        End If
        Return conexion
    End Function
End Class
