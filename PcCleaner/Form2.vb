Imports System.IO
Imports System.Media
Imports System.Threading.Tasks

Public Class Form2
    Private fadeIn As Boolean = True
    Private waitTime As Integer = 0
    Private preloadDone As Boolean = False

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 🎵 Jouer la musique de démarrage
        Try
            Dim player As New SoundPlayer(My.Resources.Ring10)
            player.Play()
        Catch ex As Exception
            ' Ignore toute erreur audio
        End Try

        ' === Paramètres visuels du splash ===
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.Lime
        Me.TransparencyKey = Color.Lime
        Me.TopMost = True
        Me.Opacity = 0

        ' === Timer d'animation ===
        Timer1.Interval = 50
        Timer1.Start()

        ' === Label Bienvenue ===
        lblWelcome.Font = New Font(lblWelcome.Font.FontFamily, 48, FontStyle.Bold)
        lblWelcome.Left = (Me.ClientSize.Width - lblWelcome.Width) \ 2
        lblWelcome.Top = (Me.ClientSize.Height - lblWelcome.Height) \ 2

        ' === Label Utilisateur ===
        lblUser.Text = Environment.UserName
        lblUser.Font = New Font(lblUser.Font.FontFamily, 20, FontStyle.Bold)
        lblUser.ForeColor = Color.Blue
        lblUser.AutoSize = True
        lblUser.Left = (Me.ClientSize.Width - lblUser.Width) \ 2
        lblUser.Top = lblWelcome.Bottom + 10
    End Sub

    Private Async Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If fadeIn Then
            ' === Effet de fondu d’entrée ===
            Me.Opacity += 0.05
            If Me.Opacity >= 1 Then
                Me.Opacity = 1
                fadeIn = False

                ' === Charger Form1 en arrière-plan ===
                Await Task.Run(Sub()
                                   Try
                                       Dim preloadForm As New Form1()
                                       preloadForm.Invoke(Sub() preloadForm.Hide())
                                       ' Attendre que Form1 soit complètement initialisée
                                       Do Until Form1.IsReady
                                           Threading.Thread.Sleep(100)
                                       Loop
                                       preloadDone = True
                                   Catch ex As Exception
                                       preloadDone = True
                                   End Try
                               End Sub)
            End If

        Else
            ' === Pause avant fermeture du splash ===
            waitTime += Timer1.Interval
            If waitTime >= 2000 And preloadDone Then
                Me.Opacity -= 0.05
                If Me.Opacity <= 0 Then
                    Timer1.Stop()

                    ' === Ouvre Form1 ===
                    Dim mainForm As New Form1()
                    AddHandler mainForm.FormClosed, Sub() Application.Exit()
                    mainForm.Show()
                    Me.Hide()
                End If
            End If
        End If
    End Sub
End Class
