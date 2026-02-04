Imports System.Net
Imports System.IO
Imports System.Web.Script.Serialization
Imports System.Diagnostics

Public Class FormCreditos
    Private Sub FormCreditos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim usuario As String = "IbaiGarcia13"
        Dim url As String = $"https://api.github.com/users/{usuario}"

        Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
        request.Method = "GET"
        request.UserAgent = "VBApp"

        Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
        Dim reader As New StreamReader(response.GetResponseStream())
        Dim json As String = reader.ReadToEnd()
        reader.Close()
        response.Close()

        Dim serializer As New JavaScriptSerializer()
        Dim data As Dictionary(Of String, Object) = serializer.Deserialize(Of Dictionary(Of String, Object))(json)

        lblNombre.Text = data("login").ToString()
        lblRepos.Text = data("public_repos").ToString()
        PictureBox1.ImageLocation = data("avatar_url").ToString()
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim usuario As String = "IbaiGarcia13"
        Process.Start(New ProcessStartInfo("cmd", $"/c start https://github.com/{usuario}") With {.CreateNoWindow = True})
    End Sub

    Private Sub btnVolver_Click(sender As Object, e As EventArgs) Handles btnVolver.Click
        Me.Close()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblTRepos.Click

    End Sub

    Private Sub lblRepos_Click(sender As Object, e As EventArgs) Handles lblRepos.Click

    End Sub
End Class
