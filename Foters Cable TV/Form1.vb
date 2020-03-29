Imports System.IO
Public Class Form1
    Dim file As IO.StreamReader
    Dim filepath As String = Application.StartupPath & "\Playlists\"
    Dim imagepath As String = Application.StartupPath & "\Images\"
    Dim filename As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
    End Sub
    Private Sub getchannels()
        Try
            filename = filepath + "names_foters_playlist"
            If System.IO.File.Exists(filename) = True Then
                System.IO.File.Delete(filename)
            End If
            My.Computer.Network.DownloadFile("https://pastebin.com/raw/rcu2vCcJ", filename)

            filename = filepath + "pictures_foters_playlist"
            If System.IO.File.Exists(filename) = True Then
                System.IO.File.Delete(filename)
            End If
            My.Computer.Network.DownloadFile("https://pastebin.com/raw/XM5eBECE", filename)

            lblError.Hide()
            btnRefresh.Hide()

            lstviewChannels.Items.Clear()
            file = New IO.StreamReader(Application.StartupPath & "\Playlists\names_foters_playlist")
            While file.Peek() > -1
                lstbxChannels.Items.Add(file.ReadLine)
            End While


            file = New IO.StreamReader(Application.StartupPath & "\Playlists\pictures_foters_playlist")
            While file.Peek() > -1
                lstbxPictures.Items.Add(file.ReadLine)
            End While

            file.Close()
            file.Dispose()

            getpictures()

        Catch ex As Exception
            If ex.ToString.Contains("pastebin.com") Then
                lstviewChannels.Hide()
                btnRefresh.Show()
                lblError.Show()
                lblError.Text = "Uh..Oh, looks like you are not connected to the internet.  Connect to a network and try again."
            ElseIf ex.ToString.Contains("Unable to connect to the remote server") Then
                lstviewChannels.Hide()
                btnRefresh.Show()
                lblError.Show()
                lblError.Text = "Uh..Oh, The server is currently down.  Try again later."
            ElseIf ex.ToString.Contains("The operation has timed out") Then
                lstviewChannels.Hide()
                btnRefresh.Show()
                lblError.Show()
                lblError.Text = "Uh..Oh, looks like your internet connection has timed out. Check back again by connecting to another network."
                'ElseIf ex.ToString.Contains("SelectedIndex") Then
                'getpictures()
            Else
                MsgBox(ex.ToString)
            End If
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        lblError.Text = "Loading..."
        getchannels()
    End Sub

    Private Sub getpictures()
        Dim count As Integer
        lstbxPictures.SelectedIndex = 0
        lstbxChannels.SelectedIndex = 0
        For count = 1 To lstbxChannels.Items.Count
            lstbxPictures.SelectedIndex = count - 1
            lstbxChannels.SelectedIndex = count - 1
            If lstbxPictures.SelectedItem.ToString.Contains(".png") Then
                filename = imagepath + lstbxChannels.SelectedItem.ToString + ".png"
                If System.IO.File.Exists(filename) = True Then
                    System.IO.File.Delete(filename)
                End If
            ElseIf lstbxPictures.SelectedItem.ToString.Contains(".jpg") Then
                filename = imagepath + lstbxChannels.SelectedItem.ToString + ".jpg"
                If System.IO.File.Exists(filename) = True Then
                    System.IO.File.Delete(filename)
                End If
            End If

            My.Computer.Network.DownloadFile(lstbxPictures.SelectedItem, filename)
        Next
        loadpictures()
    End Sub
    Private Sub loadpictures()
        ImageList1.Images.Clear()
        For Each path As String In Directory.GetFiles(Application.StartupPath & "\Images\")
            ImageList1.Images.Add(Image.FromFile(path))
        Next
        loadchannels()
    End Sub
    Private Sub loadchannels()
        Dim count = 0
        lstviewChannels.Items.Clear()
        file = New IO.StreamReader(Application.StartupPath & "\Playlists\names_foters_playlist")
        While file.Peek() > -1
            lstviewChannels.Items.Add(file.ReadLine, count)
            count += 1
        End While
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        getchannels()
        Timer1.Enabled = False
    End Sub
End Class