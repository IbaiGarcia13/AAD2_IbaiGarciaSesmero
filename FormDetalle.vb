Imports System.Net

Public Class FormDetalle
    Private pelicula As Pelicula

    Public Sub New(p As Pelicula)
        InitializeComponent()
        pelicula = p
    End Sub

    Private Sub FormDetalle_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitulo.Text = pelicula.Titulo
        lblAnio.Text = pelicula.Anio.ToString()
        lblDuracion.Text = pelicula.Duracion.ToString() & " min"
        lblPrecio.Text = pelicula.Precio.ToString("F2") & " €"
        lblSinopsis.Text = pelicula.Sinopsis
        lblSala.Text = pelicula.Sala

        CargarImagenDesdeURL(PictureBox1, pelicula.UrlImagen)
    End Sub

    Private Sub btnVender_Click(sender As Object, e As EventArgs) Handles btnVender.Click
        Dim f As New FormVenta(pelicula)
        f.ShowDialog()
        Me.Close()
    End Sub

    Private Sub CargarImagenDesdeURL(pic As PictureBox, url As String)
        Try
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)"
            request.Method = "GET"

            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using stream = response.GetResponseStream()
                    pic.Image = Image.FromStream(stream)
                End Using
            End Using
        Catch ex As Exception
            pic.Image = Nothing
        End Try
    End Sub

    Private Sub lblDuracion_Click(sender As Object, e As EventArgs) Handles lblDuracion.Click

    End Sub

    Private Sub lblSinopsis_Click(sender As Object, e As EventArgs) Handles lblSinopsis.Click

    End Sub

    Private Sub lblSala_Click(sender As Object, e As EventArgs) Handles lblSala.Click

    End Sub

    Private Sub lblAnio_Click(sender As Object, e As EventArgs) Handles lblAnio.Click

    End Sub

    Private Sub lblTAnio_Click(sender As Object, e As EventArgs) Handles lblTAnio.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblTPrecio.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles lblTSinopsis.Click

    End Sub
End Class
