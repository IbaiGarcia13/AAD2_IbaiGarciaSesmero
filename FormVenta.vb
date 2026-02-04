Imports System.IO
Imports System.Data.SqlClient

Public Class FormVenta
    Private pelicula As Pelicula

    Public Sub New(p As Pelicula)
        InitializeComponent()
        pelicula = p
    End Sub

    Private Sub FormVenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim maxEntradas As Integer = Math.Min(10, pelicula.EntradasDisponibles)
        NumericUpDown1.Maximum = maxEntradas
        lblEntradasDisponibles.Text = $"Entradas disponibles: {pelicula.EntradasDisponibles}"
    End Sub

    Private Sub btnComprar_Click(sender As Object, e As EventArgs) Handles btnComprar.Click
        Dim cantidad As Integer = CInt(NumericUpDown1.Value)
        If cantidad <= 0 Then
            MessageBox.Show("Debes seleccionar al menos 1 entrada")
            Return
        End If

        If cantidad > 10 Then
            MessageBox.Show("No puedes comprar más de 10 entradas a la vez")
            Return
        End If

        Dim linea As String = $"{pelicula.Titulo};{cantidad}"
        File.AppendAllText("ventas.txt", linea & Environment.NewLine)

        Dim cmd As New SqlCommand("UPDATE PELICULA SET entradas_disponibles = entradas_disponibles - @cant WHERE id_pelicula = @id", Conexion.ObtenerConexion())
        cmd.Parameters.AddWithValue("@cant", cantidad)
        cmd.Parameters.AddWithValue("@id", pelicula.Id)
        Conexion.ObtenerConexion().Open()
        cmd.ExecuteNonQuery()
        Conexion.ObtenerConexion().Close()

        MessageBox.Show("Compra realizada con éxito!")
        Me.Close()
    End Sub

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged

    End Sub

    Private Sub lblEntradasDisponibles_Click(sender As Object, e As EventArgs) Handles lblEntradasDisponibles.Click

    End Sub
End Class
