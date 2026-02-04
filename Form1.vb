Imports System.Data.SqlClient
Imports System.Net

Public Class Form1
    Private peliculas As New List(Of Pelicula)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarPeliculas()
    End Sub

    Private Sub CargarPeliculas()
        peliculas.Clear()
        FlowLayoutPanel1.Controls.Clear()

        Dim cmd As New SqlCommand("SELECT * FROM PELICULA", Conexion.ObtenerConexion())
        Conexion.ObtenerConexion().Open()
        Dim reader As SqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            Dim p As New Pelicula With {
                .Id = reader("id_pelicula"),
                .Titulo = reader("titulo"),
                .Anio = reader("anio_estreno"),
                .Duracion = reader("duracion"),
                .Precio = reader("precio"),
                .Sinopsis = reader("sinopsis"),
                .UrlImagen = reader("url_imagen"),
                .EntradasDisponibles = reader("entradas_disponibles"),
                .Sala = reader("sala").ToString()
            }
            peliculas.Add(p)
            AgregarPeliculaAlFlow(p)
        End While

        reader.Close()
        Conexion.ObtenerConexion().Close()
    End Sub

    Private Sub AgregarPeliculaAlFlow(p As Pelicula)
        Dim panel As New Panel With {
            .Width = 150,
            .Height = 270,
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim pic As New PictureBox With {
            .Width = 140,
            .Height = 180,
            .SizeMode = PictureBoxSizeMode.StretchImage,
            .Cursor = Cursors.Hand
        }
        AddHandler pic.Click, Sub() AbrirDetalle(p)

        Dim lblTitulo As New Label With {
            .Text = p.Titulo,
            .Top = 185,
            .Width = 140,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        Dim lblSala As New Label With {
            .Text = p.Sala,
            .Top = 205,
            .Width = 140,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        panel.Controls.Add(pic)
        panel.Controls.Add(lblTitulo)
        panel.Controls.Add(lblSala)
        FlowLayoutPanel1.Controls.Add(panel)

        ' Cargar imagen desde URL con HttpWebRequest y User-Agent
        CargarImagenDesdeURL(pic, p.UrlImagen)
    End Sub

    Private Sub AbrirDetalle(p As Pelicula)
        Dim f As New FormDetalle(p)
        f.ShowDialog()
        CargarPeliculas()
    End Sub

    Private Sub btnCreditos_Click(sender As Object, e As EventArgs) Handles btnCreditos.Click
        Dim f As New FormCreditos()
        f.ShowDialog()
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
End Class
