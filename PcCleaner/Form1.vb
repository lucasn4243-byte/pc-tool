Imports System.Diagnostics.Eventing.Reader
Imports System.IO
Imports System.Management
Imports System.Net
Imports System.Net.Http
Imports System.Security.Cryptography
Imports System.Security.Policy
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.VisualBasic.Devices
Imports Microsoft.Win32
Imports Microsoft.Web.WebView2.WinForms
Imports Microsoft.Web.WebView2.Core
Imports Newtonsoft.Json
Imports System.Timers
Imports System.Security.Principal
Imports OpenHardwareMonitor.Hardware
Imports System.Windows.Forms
Imports WinTimer = System.Windows.Forms.Timer


Public Class Form1
    Public Shared IsReady As Boolean = False
    Private webViewAds As WebView2

    Private WithEvents AutoRefreshTemps As New System.Windows.Forms.Timer()

    ' Liste globale des CheckBox pour les clés USB (nom unique pour éviter ambiguïté)
    Private usbCheckBoxList As List(Of CheckBox)

    ' Surveillance des changements de volume (clé insérée / retirée)
    Private WithEvents usbWatcher As ManagementEventWatcher
    Private tabRestore As TabPage
    ' Variables globales
    Private totalSizeBytes As Long = 0
    Private Sub CenterLabel()
        lblTitle.Left = (Me.ClientSize.Width - lblTitle.Width) \ 2
        IsReady = True
    End Sub
    Public Class SoftwareItem
        Public Property Name As String
        Public Property CurrentVersion As String
        Public Property LatestVersion As String
        Public Property InstallerUrl As String
        Public Property Icon As Icon
    End Class
#Region "OpenHardwareMonitor pour Températures"
    Public Class HardwareMonitor
        Private ReadOnly computer As OpenHardwareMonitor.Hardware.Computer

        Public Sub New()
            computer = New OpenHardwareMonitor.Hardware.Computer() With {
            .CPUEnabled = True,
            .GPUEnabled = True,
            .MainboardEnabled = True
        }
            computer.Open()
        End Sub

        Public Async Function GetTemperaturesAsync() As Task(Of Dictionary(Of String, String))
            Return Await Task.Run(Function()
                                      Dim result As New Dictionary(Of String, String) From {
                                      {"CPU", "N/A"},
                                      {"GPU", "N/A"},
                                      {"Mainboard", "N/A"}
                                  }

                                      Try
                                          For Each hw In computer.Hardware
                                              hw.Update()
                                              Select Case hw.HardwareType
                                                  Case HardwareType.CPU
                                                      For Each s In hw.Sensors
                                                          If s.SensorType = SensorType.Temperature Then
                                                              result("CPU") = $"{s.Value:F1} °C"
                                                          End If
                                                      Next

                                                  Case HardwareType.GpuAti, HardwareType.GpuNvidia
                                                      For Each s In hw.Sensors
                                                          If s.SensorType = SensorType.Temperature Then
                                                              result("GPU") = $"{s.Value:F1} °C"
                                                          End If
                                                      Next

                                                  Case HardwareType.Mainboard
                                                      For Each subHw In hw.SubHardware
                                                          subHw.Update()
                                                          For Each s In subHw.Sensors
                                                              If s.SensorType = SensorType.Temperature Then
                                                                  result("Mainboard") = $"{s.Value:F1} °C"
                                                              End If
                                                          Next
                                                      Next
                                              End Select
                                          Next
                                      Catch
                                          ' On ignore silencieusement les erreurs
                                      End Try

                                      Return result
                                  End Function)
        End Function
    End Class
#End Region

#Region "Minimisation bulle"
    ' Quand on clique sur fermer la fenêtre principale

    Private allowClose As Boolean = False

    ' Double-clic sur l'icône pour réouvrir
    Private Sub NotifyIcon1_DoubleClick(sender As Object, e As EventArgs) Handles NotifyIcon1.DoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Normal
        NotifyIcon1.Visible = False
    End Sub

    ' Menu contextuel - Ouvrir
    Private Sub tsmiOpen_Click(sender As Object, e As EventArgs) Handles tsmiOpen.Click
        Me.Show()
        Me.WindowState = FormWindowState.Normal
        NotifyIcon1.Visible = False
    End Sub

    ' Menu contextuel - Quitter
    Private Sub tsmiExit_Click(sender As Object, e As EventArgs) Handles tsmiExit.Click
        allowClose = True   ' autorise la fermeture réelle
        NotifyIcon1.Visible = False
        Me.Close()          ' déclenche FormClosing mais ne sera pas annulé
    End Sub

    ' Optionnel : minimiser via bouton Réduire
    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If originalFormSize.Width = 0 OrElse originalFormSize.Height = 0 Then Exit Sub
        Dim xRatio As Double = Me.Width / originalFormSize.Width
        Dim yRatio As Double = Me.Height / originalFormSize.Height
        ResizeAllControls(Me, xRatio, yRatio)

        If Me.WindowState = FormWindowState.Minimized Then
            Me.Hide()
            NotifyIcon1.Visible = True
            NotifyIcon1.ShowBalloonTip(1000, "PC Tool", "PC Tool est maintenant minimisée.", ToolTipIcon.Info)
        End If

    End Sub
#End Region
    Private tabRepair As TabPage
    Dim mainPanel As Panel
    Private tabDevices As TabPage
#Region "Form1 Load"

    ' Variables globales pour le redimensionnement
    Private originalFormSize As Size
    Private controlInfo As New Dictionary(Of Control, Rectangle)

    ' ===========================
    ' FORM LOAD
    ' ===========================
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitHomeTab()
        CenterLabel()
        Try
            Await WebViewPub.EnsureCoreWebView2Async(Nothing)

            ' 🌐 Remplace cette URL par celle de ton GitHub Pages
            Dim pubUrl As String = "https://adspub.netlify.app/"

            WebViewPub.Source = New Uri(pubUrl)
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement de la page publicitaire : " & ex.Message,
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Initialisation des tabs
        InitMediaCreationTab()

        ' Dans Form1_Load, après InitMediaCreationTab()
        If tabMain.TabPages.Contains(tabMediaCreation) Then
            tabMain.TabPages.Remove(tabMediaCreation)
            If tabMain.TabPages.Count >= 6 Then
                tabMain.TabPages.Insert(3, tabMediaCreation)
            Else
                tabMain.TabPages.Add(tabMediaCreation)
            End If
        End If
        ' Maintenant que la tab existe, on peut lancer la détection USB
        DetectUSBDrives()
        StartUSBWatcher()

#Region "Test Periph"


        Dim tabDevices As New TabPage()
        tabDevices.Text = "Test périphériques"
        ' === Label Info ===
        Dim lblInfo As New Label() With {
        .Text = "Tester vos périphériques : SSD/HDD, carte graphique, batterie.",
        .Width = 400,
        .Height = 40,
        .Top = 10,
        .Left = (421 - 400) \ 2,
        .TextAlign = ContentAlignment.MiddleCenter,
        .ForeColor = Color.Blue
    }
        tabDevices.Controls.Add(lblInfo)

        ' === Bouton Test SSD/HDD ===
        Dim btnTestStorage As New Button() With {
        .Text = "💾 Tester SSD/HDD",
        .Width = 250,
        .Height = 35,
        .Top = lblInfo.Bottom + 10,
        .Left = (421 - 250) \ 2,
        .Name = "btnTestStorage"
    }
        AddHandler btnTestStorage.Click, AddressOf BtnTestStorage_Click
        tabDevices.Controls.Add(btnTestStorage)

        ' === Bouton Test Carte Graphique ===
        Dim btnTestGPU As New Button() With {
        .Text = "🎮 Tester Carte Graphique",
        .Width = 250,
        .Height = 35,
        .Top = btnTestStorage.Bottom + 10,
        .Left = (421 - 250) \ 2
    }
        AddHandler btnTestGPU.Click, AddressOf BtnTestGPU_Click
        tabDevices.Controls.Add(btnTestGPU)

        ' === Bouton Test Batterie ===
        Dim btnTestBattery As New Button() With {
        .Text = "🔋 Tester Batterie",
        .Width = 250,
        .Height = 35,
        .Top = btnTestGPU.Bottom + 10,
        .Left = (421 - 250) \ 2
    }
        AddHandler btnTestBattery.Click, AddressOf BtnTestBattery_Click
        tabDevices.Controls.Add(btnTestBattery)

        ' === ProgressBar ===
        Dim progress As New ProgressBar() With {
        .Name = "progressDevices",
        .Width = 350,
        .Height = 20,
        .Top = btnTestBattery.Bottom + 15,
        .Left = (421 - 350) \ 2,
        .Style = ProgressBarStyle.Blocks
    }
        tabDevices.Controls.Add(progress)

        ' === TextBox Log ===
        Dim txtLog As New TextBox() With {
        .Multiline = True,
        .ScrollBars = ScrollBars.Vertical,
        .Width = 400,
        .Height = 120,
        .Top = progress.Bottom + 10,
        .Left = 10,
        .ReadOnly = True,
        .ForeColor = Color.LightGreen,
        .Font = New Font("Consolas", 9),
        .Name = "txtDevicesLog"
    }
        tabDevices.Controls.Add(txtLog)
        tabMain.TabPages.Insert(4, tabDevices)
#End Region



        tabRestore = New TabPage("Restauration du système")
        tabMain.TabPages.Add(tabRestore)
        InitRestoreTab()
        ' Dans Form1_Load, après InitMediaCreationTab()
        If tabMain.TabPages.Contains(tabRestore) Then
            tabMain.TabPages.Remove(tabRestore)
            If tabMain.TabPages.Count >= 6 Then
                tabMain.TabPages.Insert(3, tabRestore)
            Else
                tabMain.TabPages.Add(tabRestore)
            End If
        End If
        InitTabTemperature()




        InitTabMain()
        InitTabBootOptions()
        InitTabRAM()
        originalFormSize = Me.Size
        SaveInitialControlInfo(Me)




        If tabRepair Is Nothing Then
            tabRepair = New TabPage("Réparer Windows")


            ' Ajouter la page en 5ème position
            If tabMain.TabPages.Count >= 4 Then
                tabMain.TabPages.Insert(4, tabRepair)
            Else
                tabMain.TabPages.Add(tabRepair)
            End If
        End If




        InitTabDestructeur()
        InitRepairTab()
        ' Charger les logiciels installés
        installedSoft = GetInstalledSoftware()

        ' Charger les dernières versions depuis le JSON GitHub
        latestSoft = Await LoadLatestSoftwareAsync("https://raw.githubusercontent.com/Loucas42/lucascleaner-updates/refs/heads/main/software_updates.json")


        ' Mettre à jour la liste visuelle
        UpdateSoftwareList()


        'FIN DU CODE LOAD FORM MISE A JOURS LOGICIEL




        InitAntivirusTab()
        NotifyIcon1.ContextMenuStrip = cmsTrayMenu

        lblSystemInfo.ForeColor = Color.Blue


        ' Empêche le redimensionnement

        Me.MaximizeBox = False
        Me.MinimizeBox = True

        ' Registre : désactive les boutons Nettoyer et Sauvegarder
        btnCleanRegistry.Enabled = False
        btnBackupRegistry.Enabled = False

        ' Affiche les infos système en bas
        lblSystemInfo.Text = GetSystemInfo()

        ' Désactive la désinstallation tant qu'aucune sélection
        btnUninstallProgram.Enabled = False
        If tabMain.TabPages.Contains(TabPage8) Then
            tabMain.TabPages.Remove(TabPage8)
            tabMain.TabPages.Add(TabPage8)
        End If
        InitPubNetlify()

    End Sub
#End Region



    Private Sub InitPubNetlify()
        Dim webPub As New WebBrowser() With {
        .Width = 728,
        .Height = 90,
        .Top = -200,
        .Left = -200,
        .Visible = False,
        .ScriptErrorsSuppressed = True
    }

        webPub.Navigate("https://pctoolproject.netlify.app")
        Me.Controls.Add(webPub)

        ' Rafraîchir toutes les 5 minutes

        AddHandler TimerADS.Tick, Sub(s, e) webPub.Refresh()
        TimerADS.Start()
    End Sub
#Region "Redimension auto"
    ' Sauvegarde la position et la taille initiale de tous les contrôles (récursif)
    Private Sub SaveInitialControlInfo(parent As Control)
        For Each ctrl As Control In parent.Controls
            controlInfo(ctrl) = New Rectangle(ctrl.Left, ctrl.Top, ctrl.Width, ctrl.Height)
            If ctrl.HasChildren Then
                SaveInitialControlInfo(ctrl)
            End If
        Next
    End Sub



    ' Applique le redimensionnement proportionnel à chaque contrôle
    Private Sub ResizeAllControls(parent As Control, xRatio As Double, yRatio As Double)
        For Each ctrl As Control In parent.Controls
            If controlInfo.ContainsKey(ctrl) Then
                Dim rect As Rectangle = controlInfo(ctrl)
                ctrl.Left = CInt(rect.Left * xRatio)
                ctrl.Top = CInt(rect.Top * yRatio)
                ctrl.Width = CInt(rect.Width * xRatio)
                ctrl.Height = CInt(rect.Height * yRatio)
            End If
            If ctrl.HasChildren Then
                ResizeAllControls(ctrl, xRatio, yRatio)
            End If
        Next
    End Sub
#End Region


    ' ===========================
    ' ONGLET NETTOYAGE FICHIERS
    ' ===========================
#Region "Nettoyage Fichiers"

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        txtLog.Clear()
        progressClean.Value = 0
        totalSizeBytes = 0

        Dim totalTasks As Integer = 0
        If chkTemp.Checked Then totalTasks += 1
        If chkRecycle.Checked Then totalTasks += 1
        If chkCache.Checked Then totalTasks += 1

        If totalTasks = 0 Then
            MessageBox.Show("Veuillez sélectionner au moins une option.", "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLog.Text = "----------------------------------------------------      En attente      -------------------------------------------------"
            Exit Sub
        End If

        Dim currentTask As Integer = 0

        If chkTemp.Checked Then
            AnalyzeTemp()
            currentTask += 1
            progressClean.Value = CInt((currentTask / totalTasks) * 100)
        End If

        If chkRecycle.Checked Then
            AnalyzeRecycleBin()
            currentTask += 1
            progressClean.Value = CInt((currentTask / totalTasks) * 100)
        End If

        If chkCache.Checked Then
            AnalyzeBrowserCache()
            currentTask += 1
            progressClean.Value = CInt((currentTask / totalTasks) * 100)
        End If

        progressClean.Value = 100
        Dim sizeText As String = FormatSize(totalSizeBytes)
        txtLog.AppendText(Environment.NewLine & "💾 Taille totale estimée à nettoyer : " & sizeText & Environment.NewLine)

        MessageBox.Show("Analyse terminée !" & vbCrLf & "Espace potentiellement libérable : " & sizeText,
                        "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnClean_Click(sender As Object, e As EventArgs) Handles btnClean.Click
        txtLog.Clear()
        progressClean.Value = 0

        Dim totalTasks As Integer = 0
        If chkTemp.Checked Then totalTasks += 1
        If chkRecycle.Checked Then totalTasks += 1
        If chkCache.Checked Then totalTasks += 1

        If totalTasks = 0 Then
            MessageBox.Show("Veuillez sélectionner au moins une option.", "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim currentTask As Integer = 0

        If chkTemp.Checked Then
            CleanTemp()
            currentTask += 1
            progressClean.Value = CInt((currentTask / totalTasks) * 100)
        End If

        If chkRecycle.Checked Then
            CleanRecycleBin()
            currentTask += 1
            progressClean.Value = CInt((currentTask / totalTasks) * 100)
        End If

        If chkCache.Checked Then
            CleanBrowserCache()
            currentTask += 1
            progressClean.Value = CInt((currentTask / totalTasks) * 100)
        End If

        progressClean.Value = 100
        txtLog.ForeColor = Color.Green
        MessageBox.Show("Nettoyage terminé !", "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Information)


    End Sub

    ' Méthodes Nettoyage
    Private Sub CleanTemp()
        Dim tempPath As String = Path.GetTempPath()
        For Each f As String In Directory.GetFiles(tempPath)
            Try : File.Delete(f) : Catch : End Try
        Next
        For Each d As String In Directory.GetDirectories(tempPath)
            Try : Directory.Delete(d, True) : Catch : End Try
        Next
        txtLog.AppendText("✔ Fichiers temporaires supprimés." & Environment.NewLine)
    End Sub

    Private Sub CleanRecycleBin()
        Shell("cmd /c echo Y|PowerShell.exe Clear-RecycleBin -Force", AppWinStyle.Hide)
        txtLog.AppendText("✔ Corbeille vidée." & Environment.NewLine)
    End Sub

    Private Sub CleanBrowserCache()
        Dim chromeCache As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                                 "Google\Chrome\User Data\Default\Cache")
        If Directory.Exists(chromeCache) Then
            Try
                Directory.Delete(chromeCache, True)
                txtLog.AppendText("✔ Cache Chrome supprimé." & Environment.NewLine)
            Catch ex As Exception
                txtLog.AppendText("⚠ Erreur : " & ex.Message & Environment.NewLine)
            End Try
        End If
    End Sub

    ' Méthodes Analyse
    Private Sub AnalyzeTemp()
        Dim tempPath As String = Path.GetTempPath()
        For Each f As String In Directory.GetFiles(tempPath)
            Try
                Dim info As New FileInfo(f)
                totalSizeBytes += info.Length
            Catch : End Try
        Next
    End Sub

    Private Sub AnalyzeRecycleBin()
        txtLog.AppendText("ℹ Impossible de calculer la taille de la corbeille via .NET" & Environment.NewLine)
    End Sub

    Private Sub AnalyzeBrowserCache()
        Dim chromeCache As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                                 "Google\Chrome\User Data\Default\Cache")
        If Directory.Exists(chromeCache) Then
            For Each f As String In Directory.GetFiles(chromeCache, "*.*", SearchOption.AllDirectories)
                Try
                    totalSizeBytes += (New FileInfo(f)).Length
                Catch : End Try
            Next
        End If
    End Sub

    Private Function FormatSize(bytes As Long) As String
        If bytes < 1024 Then Return bytes & " o"
        If bytes < 1048576 Then Return (bytes / 1024).ToString("0.00") & " Ko"
        If bytes < 1073741824 Then Return (bytes / 1048576).ToString("0.00") & " Mo"
        Return (bytes / 1073741824).ToString("0.00") & " Go"
    End Function

#End Region

    ' ===========================
    ' ONGLET REGISTRE
    ' ===========================
#Region "Nettoyage Registre"

    Private Sub btnAnalyzeRegistry_Click(sender As Object, e As EventArgs) Handles btnAnalyzeRegistry.Click
        lstRegistry.Items.Clear()
        progressRegistry.Value = 0
        lblRegInfo.Text = "Analyse en cours..."

        Dim count As Integer = 0
        Dim runKey As String = "Software\Microsoft\Windows\CurrentVersion\Run"

        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(runKey, False)
                If key IsNot Nothing Then
                    For Each valueName In key.GetValueNames()
                        Dim valueData As String = key.GetValue(valueName).ToString()
                        If Not File.Exists(valueData) Then
                            lstRegistry.Items.Add("Entrée invalide : " & valueName & " → " & valueData)
                            count += 1
                        End If
                    Next
                End If
            End Using
        Catch ex As Exception
            lstRegistry.Items.Add("⚠ Erreur : " & ex.Message)
        End Try

        lblRegInfo.Text = "Analyse terminée. " & count & " entrées invalides trouvées."
        progressRegistry.Value = 100

        btnCleanRegistry.Enabled = True
        btnBackupRegistry.Enabled = True
    End Sub

    Private Sub btnCleanRegistry_Click(sender As Object, e As EventArgs) Handles btnCleanRegistry.Click
        Dim runKey As String = "Software\Microsoft\Windows\CurrentVersion\Run"
        Dim deletedCount As Integer = 0

        Try
            Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(runKey, True)
                If key IsNot Nothing Then
                    For Each valueName In key.GetValueNames()
                        Dim valueData As String = key.GetValue(valueName).ToString()
                        If Not File.Exists(valueData) Then
                            key.DeleteValue(valueName)
                            deletedCount += 1
                        End If
                    Next
                End If
            End Using

            MessageBox.Show("✔ Nettoyage du registre terminé !" & vbCrLf & deletedCount & " entrées supprimées.",
                            "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Information)

            lstRegistry.Items.Clear()
            lblRegInfo.Text = "Registre nettoyé."
            btnCleanRegistry.Enabled = False
            btnBackupRegistry.Enabled = False

        Catch ex As Exception
            MessageBox.Show("⚠ Erreur : " & ex.Message, "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBackupRegistry_Click(sender As Object, e As EventArgs) Handles btnBackupRegistry.Click
        Try
            Dim saveDlg As New SaveFileDialog()
            saveDlg.Filter = "Fichier registre (*.reg)|*.reg"
            saveDlg.Title = "Sauvegarder le registre"
            saveDlg.FileName = "LucasCleaner_RegBackup.reg"

            If saveDlg.ShowDialog() = DialogResult.OK Then
                Dim backupPath As String = saveDlg.FileName
                Process.Start("regedit.exe", "/e """ & backupPath & """ HKCU\Software\Microsoft\Windows\CurrentVersion\Run")
                MessageBox.Show("Sauvegarde créée : " & backupPath, "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Sauvegarde annulée.", "PC Tool", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("⚠ Erreur lors de la sauvegarde : " & ex.Message)
        End Try
    End Sub

#End Region

    ' ===========================
    ' ONGLET DESINSTALLEUR
    ' ===========================
#Region "Désinstalleur complet avec recherche"

    ' Liste en mémoire de tous les programmes installés
    Private allPrograms As New List(Of ListViewItem)

    ' Charger tous les programmes installés en mémoire
    Private Sub LoadInstalledPrograms()
        allPrograms.Clear()
        lvPrograms.BeginUpdate()
        lvPrograms.Items.Clear()
        imgPrograms.Images.Clear()
        lvPrograms.LargeImageList = imgPrograms

        Dim keys As String() = {
        "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
        "SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
    }
        Dim hives As RegistryKey() = {Registry.CurrentUser, Registry.LocalMachine}

        For Each hive In hives
            For Each keyPath In keys
                Try
                    Using key As RegistryKey = hive.OpenSubKey(keyPath)
                        If key IsNot Nothing Then
                            For Each subKeyName As String In key.GetSubKeyNames()
                                Try
                                    Using subKey As RegistryKey = key.OpenSubKey(subKeyName)
                                        If subKey IsNot Nothing Then
                                            Dim displayName As String = TryCast(subKey.GetValue("DisplayName"), String)
                                            If String.IsNullOrEmpty(displayName) Then Continue For

                                            Dim displayVersion As String = TryCast(subKey.GetValue("DisplayVersion"), String)
                                            If displayVersion Is Nothing Then displayVersion = ""

                                            Dim publisher As String = TryCast(subKey.GetValue("Publisher"), String)
                                            If publisher Is Nothing Then publisher = ""

                                            Dim uninstallString As String = TryCast(subKey.GetValue("UninstallString"), String)
                                            If uninstallString Is Nothing Then uninstallString = ""

                                            Dim item As New ListViewItem(displayName)
                                            item.SubItems.Add(displayVersion)
                                            item.SubItems.Add(publisher)
                                            item.SubItems.Add(uninstallString)
                                            item.Tag = uninstallString

                                            ' Icône du programme
                                            Try
                                                If uninstallString <> "" Then
                                                    Dim exePath As String = uninstallString.Split(" "c)(0).Replace("""", "")
                                                    If File.Exists(exePath) Then
                                                        Dim icon As Icon = Icon.ExtractAssociatedIcon(exePath)
                                                        If Not imgPrograms.Images.ContainsKey(displayName) Then
                                                            imgPrograms.Images.Add(displayName, icon)
                                                        End If
                                                        item.ImageKey = displayName
                                                    End If
                                                End If
                                            Catch
                                                ' Ignore si pas d'icône
                                            End Try

                                            allPrograms.Add(item)
                                        End If
                                    End Using
                                Catch
                                    ' Ignore erreurs sous-clé
                                End Try
                            Next
                        End If
                    End Using
                Catch
                    ' Ignore erreurs clé
                End Try
            Next
        Next

        ' Afficher tous les programmes au départ
        lvPrograms.Items.AddRange(allPrograms.ToArray())
        lvPrograms.EndUpdate()
    End Sub

    ' Rafraîchir via bouton
    Private Sub btnRefreshPrograms_Click(sender As Object, e As EventArgs) Handles btnRefreshPrograms.Click
        LoadInstalledPrograms()
    End Sub

    ' Fonction pour désinstaller le programme sélectionné
    Private Sub UninstallSelectedProgram()
        If lvPrograms.SelectedItems.Count = 0 Then Exit Sub
        Dim item As ListViewItem = lvPrograms.SelectedItems(0)
        Dim uninstallCmd As String = TryCast(item.Tag, String)
        If uninstallCmd Is Nothing Then uninstallCmd = ""

        If uninstallCmd <> "" Then
            Try
                Process.Start("cmd", "/c " & uninstallCmd)
            Catch ex As Exception
                MessageBox.Show("Impossible de lancer la désinstallation : " & ex.Message)
            End Try
        End If
    End Sub

    ' Bouton Désinstaller
    Private Sub btnUninstallProgram_Click(sender As Object, e As EventArgs) Handles btnUninstallProgram.Click
        UninstallSelectedProgram()
    End Sub

    ' Double-clic sur ListView pour désinstaller
    Private Sub lvPrograms_DoubleClick(sender As Object, e As EventArgs) Handles lvPrograms.DoubleClick
        UninstallSelectedProgram()
    End Sub

    ' Activer/Désactiver le bouton Désinstaller selon la sélection
    Private Sub lvPrograms_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvPrograms.SelectedIndexChanged
        btnUninstallProgram.Enabled = (lvPrograms.SelectedItems.Count > 0)
    End Sub


    ' Recherche dynamique dans la ListView
    Private Sub txtSearchPrograms_TextChanged(sender As Object, e As EventArgs) Handles txtSearchPrograms.TextChanged
        Dim searchText As String = txtSearchPrograms.Text.ToLower()
        lvPrograms.BeginUpdate()
        lvPrograms.Items.Clear()

        For Each item As ListViewItem In allPrograms
            If item.Text.ToLower().Contains(searchText) Then
                lvPrograms.Items.Add(item)
            End If
        Next

        lvPrograms.EndUpdate()
    End Sub

#End Region



#Region "InfoSystem"

    ' ===========================
    ' INFOS SYSTEME
    ' ===========================


    Private Function GetSystemInfo() As String
        Dim osInfo As String = ""
        Dim processor As String = ""
        Dim ram As String = ""
        Dim gpu As String = ""

        ' Windows
        Try
            Dim os = Environment.OSVersion
            Dim osName As String = "Windows"
            If os.Version.Major = 10 Then osName = "Windows 10"
            If os.Version.Major = 11 Then osName = "Windows 11"
            Dim arch As String = If(Environment.Is64BitOperatingSystem, "64 bit", "32 bit")
            osInfo = osName & " " & arch
        Catch : osInfo = "Windows (inconnu)" : End Try

        ' CPU
        Try
            Dim searcher As New ManagementObjectSearcher("select Name from Win32_Processor")
            For Each obj As ManagementObject In searcher.Get()
                processor = obj("Name").ToString()
                Exit For
            Next
        Catch : processor = "CPU inconnu" : End Try

        ' RAM
        Try
            Dim c As New ComputerInfo()
            ram = Math.Round(c.TotalPhysicalMemory / 1024 / 1024 / 1024, 2) & " Go"
        Catch : ram = "RAM inconnue" : End Try

        ' GPU
        Try
            Dim searcher As New ManagementObjectSearcher("select Name from Win32_VideoController")
            For Each obj As ManagementObject In searcher.Get()
                gpu = obj("Name").ToString()
                Exit For
            Next
        Catch : gpu = "GPU inconnu" : End Try

        Return $"OS: {osInfo} | CPU: {processor} | RAM: {ram} | GPU: {gpu}"
    End Function
#End Region
#Region "Démarrage"

    ' Charger tous les programmes du démarrage
    Private Sub LoadStartupPrograms()
        lvStartup.BeginUpdate()
        lvStartup.Items.Clear()
        imgListStartup.Images.Clear()
        lvStartup.LargeImageList = imgListStartup

        Dim keys As String() = {
            "SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
            "SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce"
        }

        Dim hives As RegistryKey() = {Registry.CurrentUser, Registry.LocalMachine}

        For Each hive In hives
            For Each keyPath In keys
                Try
                    Using key As RegistryKey = hive.OpenSubKey(keyPath, True)
                        If key IsNot Nothing Then
                            For Each valueName As String In key.GetValueNames()
                                Dim valueData As String = key.GetValue(valueName).ToString()
                                Dim exePath As String = valueData.Split(" "c)(0).Replace("""", "")
                                Dim enabled As String = If(File.Exists(exePath), "Oui", "Non")

                                Dim item As New ListViewItem(valueName)
                                item.SubItems.Add(exePath)
                                item.SubItems.Add(enabled)

                                ' Stocke Hive, chemin de la clé, nom de la valeur, valeur complète
                                item.Tag = New Tuple(Of RegistryKey, String, String, String)(hive, keyPath, valueName, valueData)

                                ' Récupération icône
                                Try
                                    If File.Exists(exePath) Then
                                        Dim icon As Icon = Icon.ExtractAssociatedIcon(exePath)
                                        imgListStartup.Images.Add(valueName, icon)
                                        item.ImageIndex = imgListStartup.Images.IndexOfKey(valueName)
                                    End If
                                Catch : End Try

                                lvStartup.Items.Add(item)
                            Next
                        End If
                    End Using
                Catch : End Try
            Next
        Next

        lvStartup.EndUpdate()
    End Sub

    ' Rafraîchir la liste via bouton
    Private Sub btnRefreshStartup_Click(sender As Object, e As EventArgs) Handles btnRefreshStartup.Click
        LoadStartupPrograms()
    End Sub

    ' Activer le programme sélectionné
    Private Sub btnEnable_Click(sender As Object, e As EventArgs) Handles btnEnable.Click
        If lvStartup.SelectedItems.Count = 0 Then Exit Sub
        Dim item As ListViewItem = lvStartup.SelectedItems(0)
        Dim tag = CType(item.Tag, Tuple(Of RegistryKey, String, String, String))
        Dim hive As RegistryKey = tag.Item1
        Dim keyPath As String = tag.Item2
        Dim valueName As String = tag.Item3
        Dim valueData As String = tag.Item4

        Try
            Using key As RegistryKey = hive.OpenSubKey(keyPath, True)
                key.SetValue(valueName, valueData)
            End Using
            item.SubItems(2).Text = "Oui"
            UpdateButtons()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' Désactiver le programme sélectionné
    Private Sub btnDisable_Click(sender As Object, e As EventArgs) Handles btnDisable.Click
        If lvStartup.SelectedItems.Count = 0 Then Exit Sub
        Dim item As ListViewItem = lvStartup.SelectedItems(0)
        Dim tag = CType(item.Tag, Tuple(Of RegistryKey, String, String, String))
        Dim hive As RegistryKey = tag.Item1
        Dim keyPath As String = tag.Item2
        Dim valueName As String = tag.Item3

        Try
            Using key As RegistryKey = hive.OpenSubKey(keyPath, True)
                key.DeleteValue(valueName)
            End Using
            item.SubItems(2).Text = "Non"
            UpdateButtons()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' Effacer complètement le programme sélectionné
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If lvStartup.SelectedItems.Count = 0 Then Exit Sub
        Dim item As ListViewItem = lvStartup.SelectedItems(0)
        Dim tag = CType(item.Tag, Tuple(Of RegistryKey, String, String, String))
        Dim hive As RegistryKey = tag.Item1
        Dim keyPath As String = tag.Item2
        Dim valueName As String = tag.Item3

        If MessageBox.Show("Voulez-vous vraiment supprimer ce programme du démarrage ?", "PC Tool",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Using key As RegistryKey = hive.OpenSubKey(keyPath, True)
                    key.DeleteValue(valueName)
                End Using
                lvStartup.Items.Remove(item)
                UpdateButtons()
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try
        End If
    End Sub

    ' Met à jour l'état des boutons selon la sélection
    Private Sub lvStartup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvStartup.SelectedIndexChanged
        UpdateButtons()
    End Sub

    Private Sub UpdateButtons()
        If lvStartup.SelectedItems.Count = 0 Then
            btnEnable.Enabled = False
            btnDisable.Enabled = False
            btnDelete.Enabled = False
        Else
            Dim item As ListViewItem = lvStartup.SelectedItems(0)
            btnEnable.Enabled = (item.SubItems(2).Text = "Non")
            btnDisable.Enabled = (item.SubItems(2).Text = "Oui")
            btnDelete.Enabled = True
        End If
    End Sub

    ' Double-clic pour activer/désactiver
    Private Sub lvStartup_DoubleClick(sender As Object, e As EventArgs) Handles lvStartup.DoubleClick
        If lvStartup.SelectedItems.Count = 0 Then Exit Sub
        Dim item As ListViewItem = lvStartup.SelectedItems(0)
        If item.SubItems(2).Text = "Oui" Then
            btnDisable.PerformClick()
        Else
            btnEnable.PerformClick()
        End If
    End Sub
#End Region

#Region "TabMain"
    ' Rafraîchissement automatique à l'ouverture de l'onglet
    Private Sub tabMain_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabMain.SelectedIndexChanged
        If tabMain.SelectedTab.Text = "Démarrage Windows" Then
            LoadStartupPrograms()
        End If
        If tabMain.SelectedTab.Text = "Effaceur de disque" Then
            LoadEraseDrives()
            pbEraseProgress.Value = 0
        End If


        If tabMain.SelectedTab.Text = "Désinstalleur de programme" Then
            LoadInstalledPrograms()
        End If
        If tabMain.SelectedTab.Text = "Analyse de disque" Then
            LoadAvailableDisks()
            pbDiskProgress.Value = 0
        End If

    End Sub
#End Region
#Region "Analyse Disque Dur avec Annulation"

    ' Process en cours
    Private currentProcess As Process = Nothing
    Private isScanCancelled As Boolean = False

    Private Sub LoadAvailableDisks()
        clbDisks.Items.Clear()
        For Each drive As DriveInfo In DriveInfo.GetDrives()
            ' Inclure disques fixes et amovibles (USB)
            If drive.DriveType = DriveType.Fixed Or drive.DriveType = DriveType.Removable Then
                clbDisks.Items.Add(drive.Name & " (" & drive.VolumeLabel & ")", False)
            End If
        Next
    End Sub

    Private Async Sub btnScanDisks_Click(sender As Object, e As EventArgs) Handles btnScanDisks.Click
        txtDiskOutput.Clear()
        pbDiskProgress.Value = 0
        isScanCancelled = False

        ' Vérifications
        If clbDisks.CheckedItems.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins un disque à analyser.", "Analyse Disque", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDiskOutput.Text = "-------------------------------------------------      En attente      ----------------------------------------------"
            Exit Sub
        End If
        If Not (rbScanOnly.Checked Or rbRepair.Checked Or rbRepairAndRecover.Checked) Then
            MessageBox.Show("Veuillez sélectionner une option d'analyse avant de démarrer.", "Analyse Disque", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDiskOutput.Text = "-------------------------------------------------      En attente      ----------------------------------------------"
            Exit Sub
        End If

        ' Déterminer l'option
        Dim chkdskOption As String = ""
        If rbRepair.Checked Then
            chkdskOption = "/f"
        ElseIf rbRepairAndRecover.Checked Then
            chkdskOption = "/r"
        End If

        ' Initialiser ProgressBar
        pbDiskProgress.Minimum = 0
        pbDiskProgress.Maximum = clbDisks.CheckedItems.Count
        pbDiskProgress.Value = 0

        ' Boucle sur les disques sélectionnés
        For Each item In clbDisks.CheckedItems
            If isScanCancelled Then
                txtDiskOutput.AppendText("Analyse annulée par l'utilisateur." & Environment.NewLine)
                Exit For
            End If

            Dim driveLetter As String = item.ToString().Split(" "c)(0).TrimEnd("\"c)
            txtDiskOutput.AppendText("Analyse du disque " & driveLetter & "..." & Environment.NewLine)

            Try
                Dim psi As New ProcessStartInfo()
                psi.FileName = "cmd.exe"
                psi.Arguments = "/c chkdsk " & driveLetter & " " & chkdskOption
                psi.RedirectStandardOutput = True
                psi.UseShellExecute = False
                psi.CreateNoWindow = True

                currentProcess = Process.Start(psi)

                ' Lire la sortie ligne par ligne
                While Not currentProcess.StandardOutput.EndOfStream
                    If isScanCancelled Then
                        Try
                            currentProcess.Kill()
                        Catch
                        End Try
                        txtDiskOutput.AppendText("Analyse annulée." & Environment.NewLine)
                        Exit For
                    End If

                    Dim line As String = Await currentProcess.StandardOutput.ReadLineAsync()
                    txtDiskOutput.AppendText(line & Environment.NewLine)
                    txtDiskOutput.SelectionStart = txtDiskOutput.Text.Length
                    txtDiskOutput.ScrollToCaret()
                    Application.DoEvents()
                End While

                If Not isScanCancelled Then
                    currentProcess.WaitForExit()
                    txtDiskOutput.AppendText("Analyse terminée pour " & driveLetter & Environment.NewLine & Environment.NewLine)
                End If

            Catch ex As Exception
                txtDiskOutput.AppendText("Erreur lors de l'analyse de " & driveLetter & ": " & ex.Message & Environment.NewLine)
            End Try

            pbDiskProgress.Value += 1
        Next

        currentProcess = Nothing
    End Sub

    ' Bouton Annuler
    Private Sub btnCancelScan_Click(sender As Object, e As EventArgs) Handles btnCancelScan.Click
        isScanCancelled = True
        If currentProcess IsNot Nothing AndAlso Not currentProcess.HasExited Then
            Try
                currentProcess.Kill()
            Catch
            End Try
        End If
    End Sub

#End Region

#Region "Effaceur de Disque avec ComboBox"

    Private eraseProcess As Process = Nothing
    Private isEraseCancelled As Boolean = False

    ' Charger les disques disponibles et options ComboBox
    Private Sub LoadEraseDrives()
        clbEraseDrives.Items.Clear()
        For Each drive As DriveInfo In DriveInfo.GetDrives()
            ' Inclure disques fixes et amovibles
            If drive.DriveType = DriveType.Fixed Or drive.DriveType = DriveType.Removable Then
                clbEraseDrives.Items.Add(drive.Name & " (" & drive.VolumeLabel & ")", False)
            End If
        Next

        ' Options d'effacement
        cbEraseType.Items.Clear()
        cbEraseType.Items.Add("Espace libre seulement")
        cbEraseType.Items.Add("Tout le lecteur")
        cbEraseType.DropDownStyle = ComboBoxStyle.DropDownList ' Lecture seule
        cbEraseType.SelectedIndex = 0

        ' Options de sécurité
        cbSecurityLevel.Items.Clear()
        cbSecurityLevel.Items.Add("Simple (1 passage)")
        cbSecurityLevel.Items.Add("Avancé (3 passages)")
        cbSecurityLevel.Items.Add("Complexe (7 passages)")
        cbSecurityLevel.Items.Add("Très complexe (35 passages)")
        cbSecurityLevel.DropDownStyle = ComboBoxStyle.DropDownList ' Lecture seule
        cbSecurityLevel.SelectedIndex = 0
    End Sub

    ' Démarrer l'effacement
    Private Async Sub btnStartErase_Click(sender As Object, e As EventArgs) Handles btnStartErase.Click
        txtEraseOutput.Clear()
        pbEraseProgress.Value = 0
        isEraseCancelled = False

        ' Vérifications
        If clbEraseDrives.CheckedItems.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins un disque.", "Effaceur de disque", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEraseOutput.Text = "-------------------------------------------------      En attente      ----------------------------------------------"
            Exit Sub
        End If

        If cbEraseType.SelectedIndex = -1 Then
            MessageBox.Show("Sélectionnez le type d'effacement.", "Effaceur de disque", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEraseOutput.Text = "-------------------------------------------------      En attente      ----------------------------------------------"
            Exit Sub
        End If

        If cbSecurityLevel.SelectedIndex = -1 Then
            MessageBox.Show("Sélectionnez le niveau de sécurité.", "Effaceur de disque", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Nombre de passages
        Dim passes As Integer = 1
        Select Case cbSecurityLevel.SelectedItem.ToString()
            Case "Simple (1 passage)" : passes = 1
            Case "Avancé (3 passages)" : passes = 3
            Case "Complexe (7 passages)" : passes = 7
            Case "Très complexe (35 passages)" : passes = 35
        End Select

        ' Initialiser ProgressBar
        pbEraseProgress.Minimum = 0
        pbEraseProgress.Maximum = clbEraseDrives.CheckedItems.Count
        pbEraseProgress.Value = 0

        ' Boucle sur les disques sélectionnés
        For Each item In clbEraseDrives.CheckedItems
            If isEraseCancelled Then
                txtEraseOutput.AppendText("Effacement annulé par l'utilisateur." & Environment.NewLine)
                Exit For
            End If

            Dim driveLetter As String = item.ToString().Split(" "c)(0).TrimEnd("\"c)
            txtEraseOutput.AppendText("Effacement du disque " & driveLetter & "..." & Environment.NewLine)

            Try
                If cbEraseType.SelectedItem.ToString() = "Espace libre seulement" Then
                    ' Effacer seulement l'espace libre
                    For i As Integer = 1 To passes
                        txtEraseOutput.AppendText("Passage " & i & " sur " & passes & " pour " & driveLetter & Environment.NewLine)
                        Dim psi As New ProcessStartInfo()
                        psi.FileName = "cmd.exe"
                        psi.Arguments = "/c cipher /w:" & driveLetter
                        psi.RedirectStandardOutput = True
                        psi.UseShellExecute = False
                        psi.CreateNoWindow = True

                        eraseProcess = Process.Start(psi)
                        While Not eraseProcess.StandardOutput.EndOfStream
                            Dim line As String = Await eraseProcess.StandardOutput.ReadLineAsync()
                            txtEraseOutput.AppendText(line & Environment.NewLine)
                            txtEraseOutput.SelectionStart = txtEraseOutput.Text.Length
                            txtEraseOutput.ScrollToCaret()
                            Application.DoEvents()
                            If isEraseCancelled Then
                                eraseProcess.Kill()
                                txtEraseOutput.AppendText("Effacement annulé." & Environment.NewLine)
                                Exit For
                            End If
                        End While
                        eraseProcess.WaitForExit()
                    Next
                Else
                    ' Effacement complet du disque

                    Dim result As DialogResult
                    result = MessageBox.Show("Attention : toutes les données du disque " & driveLetter & " seront effacées !" & vbCrLf & "Voulez-vous continuer ?",
                                             "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                    If result = DialogResult.Yes Then
                        ' Lancer l'effacement complet du disque
                        txtEraseOutput.AppendText("Effacement du disque " & driveLetter & "..." & Environment.NewLine)
                        ' ... ton code d'effacement ...
                    Else
                        txtEraseOutput.AppendText("Effacement annulé par l'utilisateur pour le disque " & driveLetter & "." & Environment.NewLine)
                        Exit Sub ' Sortir ou passer au disque suivant

                        txtEraseOutput.AppendText("Suppression totale du disque (toutes les données seront effacées)!" & Environment.NewLine)
                    End If


                    Dim psi As New ProcessStartInfo()
                    psi.FileName = "cmd.exe"
                    psi.Arguments = "/c format " & driveLetter & " /FS:NTFS /Q /Y"
                    psi.RedirectStandardOutput = True
                    psi.UseShellExecute = False
                    psi.CreateNoWindow = True

                    eraseProcess = Process.Start(psi)
                    While Not eraseProcess.StandardOutput.EndOfStream
                        Dim line As String = Await eraseProcess.StandardOutput.ReadLineAsync()
                        txtEraseOutput.AppendText(line & Environment.NewLine)
                        txtEraseOutput.SelectionStart = txtEraseOutput.Text.Length
                        txtEraseOutput.ScrollToCaret()
                        Application.DoEvents()
                        If isEraseCancelled Then
                            eraseProcess.Kill()
                            txtEraseOutput.AppendText("Effacement annulé." & Environment.NewLine)
                            Exit For
                        End If
                    End While
                    eraseProcess.WaitForExit()
                End If

            Catch ex As Exception
                txtEraseOutput.AppendText("Erreur lors de l'effacement de " & driveLetter & ": " & ex.Message & Environment.NewLine)
            End Try

            pbEraseProgress.Value += 1
        Next

        eraseProcess = Nothing
    End Sub

    ' Annuler effacement
    Private Sub btnCancelErase_Click(sender As Object, e As EventArgs) Handles btnCancelErase.Click
        isEraseCancelled = True
        If eraseProcess IsNot Nothing AndAlso Not eraseProcess.HasExited Then
            Try
                eraseProcess.Kill()
            Catch
            End Try
        End If
    End Sub


#End Region
#Region "Antivirus / Spyware Scanner"

    ' Variables partagées
    Private cts As CancellationTokenSource = Nothing
    Private httpClient As HttpClient = Nothing
    Private scanLock As New Object()

    'Dossier de quarantaine dans %AppData%\Roaming\LucasCleaner_Quarantine
    Private quarantineFolder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pc Tool_Quarantine")

    ' Extensions à scanner
    Private ReadOnly scanExtensions As String() = {".exe", ".dll", ".scr", ".js", ".vbs", ".bat", ".ps1", ".msi", ".lnk"}

    ' Initialisation (appelle dans Form1_Load si nécessaire)
    Private Sub InitAntivirusTab()
        ' Configure HttpClient
        httpClient = New HttpClient()
        ' Crée dossier quarantaine si absent
        If Not Directory.Exists(quarantineFolder) Then
            Try
                Directory.CreateDirectory(quarantineFolder)
            Catch ex As Exception
                Log("Impossible de créer le dossier de quarantaine : " & ex.Message)
            End Try
        End If

        ' Configure ListView si besoin (si pas fait dans designer)
        If lvScanResults.Columns.Count = 0 Then
            lvScanResults.View = View.Details
            lvScanResults.FullRowSelect = True
            lvScanResults.Columns.Add("Fichier", 420)
            lvScanResults.Columns.Add("SHA256", 220)
            lvScanResults.Columns.Add("Local", 100)
            lvScanResults.Columns.Add("VirusTotal", 120)
            lvScanResults.Columns.Add("Action", 100)
        End If

        btnScanCancel.Enabled = False
        btnQuarantineSelected.Enabled = False
        btnDeleteSelected.Enabled = False
    End Sub

    ' Logger simple vers RichTextBox (thread-safe)
    Private Sub Log(message As String)
        If rtbScanLog.InvokeRequired Then
            rtbScanLog.Invoke(Sub() Log(message))
            Return
        End If
        Dim ts = DateTime.Now.ToString("HH:mm:ss")
        rtbScanLog.AppendText("[" & ts & "] " & message & Environment.NewLine)
        rtbScanLog.ScrollToCaret()
    End Sub

    ' Calcule SHA256 d'un fichier (blocking mais efficace). Peut être appelé en Task.Run.
    Private Function ComputeSHA256(filePath As String) As String
        Try
            Using sha As SHA256 = SHA256.Create()
                Using fs As FileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Dim hashBytes = sha.ComputeHash(fs)
                    Return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant()
                End Using
            End Using
        Catch ex As Exception
            Return String.Empty
        End Try
    End Function

    ' Lance clamscan si présent, retourne la sortie (async)
    Private Async Function RunClamscanAsync(path As String) As Task(Of String)
        Try
            ' Essaye d'appeler "clamscan" (assure-toi que clamscan est dans PATH ou modifie le chemin)
            Dim psi As New ProcessStartInfo()
            psi.FileName = "clamscan"
            psi.Arguments = $"-r --no-summary ""{path}"""
            psi.RedirectStandardOutput = True
            psi.UseShellExecute = False
            psi.CreateNoWindow = True

            Using proc As Process = Process.Start(psi)
                Dim out As String = Await proc.StandardOutput.ReadToEndAsync()
                proc.WaitForExit()
                Return out
            End Using
        Catch ex As Exception
            Return "ClamAV non disponible ou erreur : " & ex.Message
        End Try
    End Function

    ' Query VirusTotal v3 (si apiKey fournie). Retourne string brut JSON ou message d'erreur.
    Private Async Function QueryVirusTotalAsync(apiKey As String, sha256 As String) As Task(Of String)
        If httpClient Is Nothing Then httpClient = New HttpClient()

        If String.IsNullOrWhiteSpace(apiKey) Then
            Return "NoAPIKey"
        End If

        Try
            Dim url = $"https://www.virustotal.com/api/v3/files/{sha256}"
            Using req As New HttpRequestMessage(HttpMethod.Get, url)
                req.Headers.Add("x-apikey", apiKey)
                Using resp = Await httpClient.SendAsync(req)
                    Dim txt = Await resp.Content.ReadAsStringAsync()
                    If resp.IsSuccessStatusCode Then
                        Return txt
                    Else
                        Return $"VT Error {resp.StatusCode}"
                    End If
                End Using
            End Using
        Catch ex As Exception
            Return "VT Exception: " & ex.Message
        End Try
    End Function

    ' Met en quarantaine (déplace le fichier dans le dossier quarantine). Retourne True si ok.
    Private Function QuarantineFile(src As String) As Boolean
        Try
            If Not File.Exists(src) Then Return False
            If Not Directory.Exists(quarantineFolder) Then Directory.CreateDirectory(quarantineFolder)
            Dim destName = Path.GetFileName(src) & "_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim dest = Path.Combine(quarantineFolder, destName)
            File.Move(src, dest)
            Log($"Fichier mis en quarantaine : {src} -> {dest}")
            Return True
        Catch ex As Exception
            Log("Erreur quarantaine : " & ex.Message)
            Return False
        End Try
    End Function


    ' Supprime un fichier (après confirmation). Retourne True si supprimé.
    Private Function DeleteFileConfirmed(src As String) As Boolean
        Try
            If Not File.Exists(src) Then Return False
            If MessageBox.Show("Voulez-vous vraiment supprimer ce fichier ?" & vbCrLf & src, "Confirmer suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return False
            End If
            File.Delete(src)
            Log("Fichier supprimé : " & src)
            Return True
        Catch ex As Exception
            Log("Erreur suppression : " & ex.Message)
            Return False
        End Try
    End Function

    ' Remplit lvScanResults de manière thread-safe
    Private Sub AddOrUpdateResult(filePath As String, sha As String, localVerdict As String, vtInfo As String, suggestedAction As String)
        If lvScanResults.InvokeRequired Then
            lvScanResults.Invoke(Sub() AddOrUpdateResult(filePath, sha, localVerdict, vtInfo, suggestedAction))
            Return
        End If

        Dim item As ListViewItem = Nothing
        For Each it As ListViewItem In lvScanResults.Items
            If String.Equals(it.SubItems(0).Text, filePath, StringComparison.OrdinalIgnoreCase) Then
                item = it
                Exit For
            End If
        Next

        If item Is Nothing Then
            item = New ListViewItem(filePath)
            item.SubItems.Add(sha)
            item.SubItems.Add(localVerdict)
            item.SubItems.Add(vtInfo)
            item.SubItems.Add(suggestedAction)
            lvScanResults.Items.Add(item)
        Else
            item.SubItems(1).Text = sha
            item.SubItems(2).Text = localVerdict
            item.SubItems(3).Text = vtInfo
            item.SubItems(4).Text = suggestedAction
        End If
    End Sub

    ' Récupère la liste de cibles depuis clbScanTargets
    Private Function GetScanTargets() As List(Of String)
        Dim list As New List(Of String)
        For i As Integer = 0 To clbScanTargets.Items.Count - 1
            If clbScanTargets.GetItemChecked(i) Then
                list.Add(clbScanTargets.Items(i).ToString())
            End If
        Next
        Return list
    End Function

    ' Lancer le scan : orchestrateur principal
    Private Async Function StartScanAsync() As Task
        SyncLock scanLock
            If cts IsNot Nothing Then
                Log("Scan déjà en cours.")
                Return
            End If
            cts = New CancellationTokenSource()
        End SyncLock

        Dim token = cts.Token
        btnScanStart.Enabled = False
        btnScanCancel.Enabled = True
        btnAddFolder.Enabled = False
        btnRemoveFolder.Enabled = False
        btnQuarantineSelected.Enabled = False
        btnDeleteSelected.Enabled = False

        lvScanResults.Items.Clear()
        rtbScanLog.Clear()

        Dim targets = GetScanTargets()
        If targets.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins un dossier / lecteur à analyser.", "Scanner", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            btnScanStart.Enabled = True
            btnScanCancel.Enabled = False
            btnAddFolder.Enabled = True
            btnRemoveFolder.Enabled = True
            cts = Nothing
            Return
        End If

        pbScan.Minimum = 0
        pbScan.Maximum = targets.Count
        pbScan.Value = 0

        Dim vtApiKey = txtVirusTotalApiKey.Text.Trim()

        ' Pour chaque target, on va scanner fichiers candidats (extensions) en parcourant récursivement
        For Each target In targets
            If token.IsCancellationRequested Then Exit For
            Try
                Log("Scan du chemin : " & target)
                ' Si ClamAV installé, on peut lancer clamscan sur le dossier (optionnel + plus rapide pour signature)
                Dim clamscanOut = Await RunClamscanAsync(target)
                If Not String.IsNullOrWhiteSpace(clamscanOut) AndAlso Not clamscanOut.StartsWith("ClamAV non disponible") Then
                    ' Parser les lignes contenant "FOUND" ou "INFECTED"
                    If clamscanOut.IndexOf("FOUND", StringComparison.OrdinalIgnoreCase) >= 0 OrElse clamscanOut.IndexOf("INFECTED", StringComparison.OrdinalIgnoreCase) >= 0 Then
                        Log("ClamAV output (partiel) : " & clamscanOut.Split({vbCrLf}, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault())
                    End If
                End If

                ' Parcours fichiers
                Dim filesToScan As New List(Of String)
                For Each ext In scanExtensions
                    filesToScan.AddRange(GetFilesSafe(target, "*" & ext))
                Next

                Dim totalFiles = filesToScan.Count
                Dim processed = 0
                For Each f In filesToScan
                    If token.IsCancellationRequested Then Exit For
                    processed += 1
                    Dim progressPerc = CInt((processed / Math.Max(1, totalFiles)) * 100)
                    ' Update log + progress (file-level)
                    Log($"Analyse fichier ({processed}/{totalFiles}): {f}")
                    ' Compute SHA (non bloquant pour UI)
                    Dim sha = Await Task.Run(Function() ComputeSHA256(f))
                    Dim localVerdict = "Unknown"
                    Dim vtInfo = "N/A"

                    ' Option : lancer clamscan sur le fichier (plus précis) - on peut lancer clamscan -scan-file
                    Try
                        Dim clamscanFileOut = Await RunClamscanAsync(f)
                        If Not String.IsNullOrWhiteSpace(clamscanFileOut) AndAlso (clamscanFileOut.IndexOf("INFECTED", StringComparison.OrdinalIgnoreCase) >= 0 OrElse clamscanFileOut.IndexOf("FOUND", StringComparison.OrdinalIgnoreCase) >= 0) Then
                            localVerdict = "ClamAV: Threat"
                            Log("ClamAV a détecté une menace sur : " & f)
                        ElseIf clamscanFileOut.StartsWith("ClamAV non disponible") Then
                            ' ignore
                        Else
                            ' could be clean
                        End If
                    Catch ex As Exception
                        ' ignore clamscan errors per file
                    End Try

                    ' Si SHA calculé, interroger VirusTotal si clé fournie
                    If Not String.IsNullOrWhiteSpace(sha) AndAlso Not String.IsNullOrWhiteSpace(vtApiKey) Then
                        Dim vtRes = Await QueryVirusTotalAsync(vtApiKey, sha)
                        vtInfo = If(String.IsNullOrWhiteSpace(vtRes), "VT:NoResult", vtRes)
                        If vtRes.IndexOf("malicious", StringComparison.OrdinalIgnoreCase) >= 0 Then
                            localVerdict = If(localVerdict = "Unknown", "VT:Malicious", localVerdict & ";VT:Malicious")
                            Log("VirusTotal signale une détection possible pour " & f)
                        End If

                    End If

                    ' S'il n'y a pas de détection, put "Clean" for readability
                    If localVerdict = "Unknown" Then localVerdict = "Clean"

                    ' Proposed action: quarantine if threat detected else None
                    Dim actionSuggested = If(localVerdict.IndexOf("Threat", StringComparison.OrdinalIgnoreCase) >= 0 OrElse localVerdict.IndexOf("Malicious", StringComparison.OrdinalIgnoreCase) >= 0, "Quarantine", "None")

                    ' Ajouter/update résultat UI
                    AddOrUpdateResult(f, sha, localVerdict, If(vtInfo.Length > 100, vtInfo.Substring(0, 100) & "...", vtInfo), actionSuggested)

                    ' Small delay to keep UI responsive
                    Await Task.Delay(10, token)
                Next

            Catch ex As OperationCanceledException
                Log("Scan annulé.")
                Exit For
            Catch ex As Exception
                Log("Erreur pendant le scan du target " & target & " : " & ex.Message)
            End Try

            ' update overall progress (per target)
            pbScan.Value = Math.Min(pbScan.Maximum, pbScan.Value + 1)
        Next

        Log("Scan terminé.")
        btnScanStart.Enabled = True
        btnScanCancel.Enabled = False
        btnAddFolder.Enabled = True
        btnRemoveFolder.Enabled = True
        btnQuarantineSelected.Enabled = True
        btnDeleteSelected.Enabled = True

        SyncLock scanLock
            cts = Nothing
        End SyncLock
    End Function

    ' Bouton Démarrer
    Private Async Sub btnScanStart_Click(sender As Object, e As EventArgs) Handles btnScanStart.Click
        Await StartScanAsync()
    End Sub

    ' Bouton Annuler
    Private Sub btnScanCancel_Click(sender As Object, e As EventArgs) Handles btnScanCancel.Click
        If cts IsNot Nothing Then
            cts.Cancel()
            Log("Annulation demandée...")
        End If
    End Sub

    ' Ajouter dossier cible à la liste
    Private Sub btnAddFolder_Click(sender As Object, e As EventArgs) Handles btnAddFolder.Click
        Using fbd As New FolderBrowserDialog()
            If fbd.ShowDialog() = DialogResult.OK Then
                Dim path = fbd.SelectedPath
                If Not clbScanTargets.Items.Contains(path) Then
                    clbScanTargets.Items.Add(path, True)
                End If
            End If
        End Using
    End Sub

    ' Supprimer dossier cible sélectionné
    Private Sub btnRemoveFolder_Click(sender As Object, e As EventArgs) Handles btnRemoveFolder.Click
        For i As Integer = clbScanTargets.Items.Count - 1 To 0 Step -1
            If clbScanTargets.GetItemChecked(i) = False Then Continue For
            clbScanTargets.Items.RemoveAt(i)
        Next
    End Sub

    ' Mettre en quarantaine la sélection dans ListView
    Private Sub btnQuarantineSelected_Click(sender As Object, e As EventArgs) Handles btnQuarantineSelected.Click
        If lvScanResults.SelectedItems.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins un résultat à mettre en quarantaine.", "Quarantaine", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        For Each it As ListViewItem In lvScanResults.SelectedItems
            Dim filePath = it.SubItems(0).Text
            If QuarantineFile(filePath) Then
                it.SubItems(4).Text = "Quarantined"
            Else
                MessageBox.Show("Impossible de mettre en quarantaine : " & filePath, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Next
    End Sub

    ' Supprimer fichiers sélectionnés
    Private Sub btnDeleteSelected_Click(sender As Object, e As EventArgs) Handles btnDeleteSelected.Click
        If lvScanResults.SelectedItems.Count = 0 Then
            MessageBox.Show("Sélectionnez au moins un résultat à supprimer.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        For Each it As ListViewItem In lvScanResults.SelectedItems
            Dim filePath = it.SubItems(0).Text
            If DeleteFileConfirmed(filePath) Then
                it.Remove()
            End If
        Next
    End Sub

    ' Quand sélection change dans lvScanResults -> activer boutons
    Private Sub lvScanResults_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvScanResults.SelectedIndexChanged
        btnQuarantineSelected.Enabled = (lvScanResults.SelectedItems.Count > 0)
        btnDeleteSelected.Enabled = (lvScanResults.SelectedItems.Count > 0)
    End Sub

#End Region

#Region "Restauration du système"

    Private Sub InitRestoreTab()
        tabRestore.Controls.Clear()

        ' === Label titre ===
        Dim lblTitle As New Label()
        lblTitle.Text = "Points de restauration système"
        lblTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Width = 400
        lblTitle.Top = 10
        lblTitle.Left = (tabRestore.Width - lblTitle.Width) \ 2
        tabRestore.Controls.Add(lblTitle)

        ' === Liste des points ===
        Dim lbRestorePoints As New ListBox()
        lbRestorePoints.Name = "lbRestorePoints"
        lbRestorePoints.Width = 400
        lbRestorePoints.Height = 120
        lbRestorePoints.Left = (tabRestore.Width - lbRestorePoints.Width) \ 2
        lbRestorePoints.Top = lblTitle.Bottom + 10
        tabRestore.Controls.Add(lbRestorePoints)

        ' === Bouton Créer un point ===
        Dim btnCreate As New Button()
        btnCreate.Text = "🪛 Créer un point de restauration"
        btnCreate.Width = 250
        btnCreate.Height = 35
        btnCreate.Left = (tabRestore.Width - btnCreate.Width) \ 2
        btnCreate.Top = lbRestorePoints.Bottom + 10
        AddHandler btnCreate.Click, AddressOf BtnCreateRestore_Click
        tabRestore.Controls.Add(btnCreate)

        ' === Bouton Restaurer ===
        Dim btnRestore As New Button()
        btnRestore.Text = "🩺 Restaurer le système"
        btnRestore.Width = 250
        btnRestore.Height = 35
        btnRestore.Left = (tabRestore.Width - btnRestore.Width) \ 2
        btnRestore.Top = btnCreate.Bottom + 10
        AddHandler btnRestore.Click, AddressOf btnRestore_Click
        tabRestore.Controls.Add(btnRestore)

        ' === Zone de log ===
        Dim rtbLog As New RichTextBox()
        rtbLog.Name = "rtbRestoreLog"
        rtbLog.Width = 400
        rtbLog.Height = 75
        rtbLog.Left = (tabRestore.Width - rtbLog.Width) \ 2
        rtbLog.Top = btnRestore.Bottom + 10
        rtbLog.ReadOnly = True
        rtbLog.ForeColor = Color.Black
        rtbLog.Font = New Font("Consolas", 9)
        tabRestore.Controls.Add(rtbLog)

        ' Charger les points existants
        LoadRestorePoints(lbRestorePoints, rtbLog)
    End Sub

    Private Async Sub BtnCreateRestore_Click(sender As Object, e As EventArgs)
        ' Récupère les contrôles du bon onglet
        Dim tab As TabPage = CType(CType(sender, Button).Parent, TabPage)
        Dim rtbRestoreLog = CType(tab.Controls("rtbRestoreLog"), RichTextBox)
        Dim lbRestorePoints = CType(tab.Controls("lbRestorePoints"), ListBox)

        ' Vérification que les contrôles existent
        If rtbRestoreLog Is Nothing Then
            MessageBox.Show("Erreur : contrôle RichTextBox non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        rtbRestoreLog.Clear()
        rtbRestoreLog.AppendText("🕐 Vérification des conditions..." & Environment.NewLine)

        ' Vérifier droits administrateur
        If Not IsAdministrator() Then
            rtbRestoreLog.AppendText("❌ Droits administrateur requis." & Environment.NewLine)
            MessageBox.Show("Relancez l'application en mode administrateur.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        rtbRestoreLog.AppendText("✅ Droits administrateur vérifiés." & Environment.NewLine)

        ' Désactiver la restriction de fréquence des points de restauration
        Try
            rtbRestoreLog.AppendText("🔧 Modification de la fréquence des points..." & Environment.NewLine)
            ModifyRestorePointFrequency(rtbRestoreLog)
            rtbRestoreLog.AppendText("✅ Fréquence modifiée." & Environment.NewLine)
        Catch ex As Exception
            rtbRestoreLog.AppendText($"⚠️ Impossible de modifier la fréquence : {ex.Message}" & Environment.NewLine)
        End Try

        ' Vérifier et démarrer le service VSS
        Try
            Dim vss As New ServiceProcess.ServiceController("VSS")
            If vss.Status <> ServiceProcess.ServiceControllerStatus.Running Then
                rtbRestoreLog.AppendText("⚙️ Démarrage du service VSS..." & Environment.NewLine)
                vss.Start()
                vss.WaitForStatus(ServiceProcess.ServiceControllerStatus.Running, TimeSpan.FromSeconds(10))
                rtbRestoreLog.AppendText("✅ Service VSS démarré." & Environment.NewLine)
            Else
                rtbRestoreLog.AppendText("✅ Service VSS déjà actif." & Environment.NewLine)
            End If
        Catch ex As Exception
            rtbRestoreLog.AppendText("⚠️ Impossible de démarrer le service VSS : " & ex.Message & Environment.NewLine)
        End Try

        ' Création du point de restauration
        Try
            rtbRestoreLog.AppendText("🚀 Création du point de restauration..." & Environment.NewLine)

            Dim result As String = ""

            Await Task.Run(Sub()
                               Try
                                   ' Utiliser PowerShell pour créer le point (plus fiable)
                                   Dim psi As New ProcessStartInfo("powershell.exe") With {
                                       .Arguments = "-NoProfile -Command ""Checkpoint-Computer -Description 'Point de restauration PC Tool' -RestorePointType MODIFY_SETTINGS""",
                                       .UseShellExecute = False,
                                       .RedirectStandardOutput = True,
                                       .RedirectStandardError = True,
                                       .CreateNoWindow = True
                                   }

                                   Dim process As Process = Process.Start(psi)
                                   Dim output = process.StandardOutput.ReadToEnd()
                                   Dim errors = process.StandardError.ReadToEnd()
                                   process.WaitForExit()

                                   result = If(String.IsNullOrEmpty(errors), output, errors)
                                   process.Dispose()

                               Catch ex As Exception
                                   result = $"Erreur PowerShell: {ex.Message}"
                               End Try
                           End Sub)

            rtbRestoreLog.AppendText($"Résultat: {result}" & Environment.NewLine)

            rtbRestoreLog.AppendText("⌛ Attente de la fin de création..." & Environment.NewLine)
            Await Task.Delay(5000)

            rtbRestoreLog.AppendText("✅ Opération terminée !" & Environment.NewLine)
            MessageBox.Show("✅ Point de restauration créé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Recharge la liste (avec attentes supplémentaires pour WMI)
            rtbRestoreLog.AppendText("⏳ Attente de la synchronisation du système..." & Environment.NewLine)
            Await Task.Delay(3000)
            Await LoadRestorePoints(lbRestorePoints, rtbRestoreLog)
            Await Task.Delay(1000)

        Catch ex As Exception
            rtbRestoreLog.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine)
            MessageBox.Show("Erreur lors de la création du point : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function IsAdministrator() As Boolean
        Dim identity = WindowsIdentity.GetCurrent()
        Dim principal = New WindowsPrincipal(identity)
        Return principal.IsInRole(WindowsBuiltInRole.Administrator)
    End Function

    Private Sub ModifyRestorePointFrequency(rtb As RichTextBox)
        Try
            ' Modifier le Registre pour permettre la création fréquente de points
            Dim psi As New ProcessStartInfo("powershell.exe") With {
                .Arguments = "-NoProfile -Command ""reg add 'HKLM\Software\Microsoft\Windows NT\CurrentVersion\SystemRestore' /v SystemRestorePointCreationFrequency /t REG_DWORD /d 0 /f""",
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True
            }

            Dim process As Process = Process.Start(psi)
            process.WaitForExit()
            process.Dispose()

        Catch ex As Exception
            rtb.AppendText($"⚠️ Erreur lors de la modification du Registre : {ex.Message}" & Environment.NewLine)
        End Try
    End Sub

    Private Function GetFilesSafe(path As String, Optional pattern As String = "*.*") As List(Of String)
        Dim files As New List(Of String)
        Try
            files.AddRange(Directory.GetFiles(path, pattern))
        Catch ex As Exception
            Log("⚠ Impossible d'accéder au dossier : " & path)
        End Try

        Try
            For Each subDir In Directory.GetDirectories(path)
                files.AddRange(GetFilesSafe(subDir, pattern))
            Next
        Catch ex As Exception
            Log("⚠ Impossible d'accéder aux sous-dossiers de : " & path)
        End Try

        Return files
    End Function

    Private Async Function LoadRestorePoints(lb As ListBox, rtb As RichTextBox) As Task
        If lb Is Nothing OrElse rtb Is Nothing Then Return

        Try
            lb.Items.Clear()
            rtb.AppendText("📂 Chargement des points de restauration..." & Environment.NewLine)

            ' Attendre un peu pour que WMI se mette à jour
            Await Task.Delay(2000)

            ' Créer une nouvelle connexion WMI à chaque fois
            Dim scope As New ManagementScope("\\.\root\default")
            scope.Connect()

            ' Utiliser une requête WQL simple mais efficace
            Dim query As New SelectQuery("SystemRestore")
            Dim searcher As New ManagementObjectSearcher(scope, query)
            Dim results = searcher.Get()

            rtb.AppendText($"🔍 Nombre de point de restauration trouvés : {results.Count}" & Environment.NewLine)

            If results.Count = 0 Then
                rtb.AppendText("⚠️ Aucun point de restauration trouvé." & Environment.NewLine)
                Return
            End If

            Dim count As Integer = 0
            For Each mo As ManagementObject In results
                Try
                    Dim desc = mo("Description").ToString()
                    Dim dateCreated = ManagementDateTimeConverter.ToDateTime(mo("CreationTime").ToString())
                    Dim item As String = $"{desc} ({dateCreated:dd/MM/yyyy HH:mm:ss})"
                    lb.Items.Add(item)
                    count += 1
                Catch ex As Exception
                    ' Ignorer les erreurs silencieusement
                End Try
            Next
            lb.Refresh()

        Catch ex As Exception
            rtb.AppendText($"❌ Erreur lors du chargement des points : {ex.Message}" & Environment.NewLine)
        End Try
    End Function

    Private Sub LogRestore(rtb As RichTextBox, msg As String)
        If rtb Is Nothing Then Return
        rtb.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{vbCrLf}")
        rtb.ScrollToCaret()
    End Sub

    Private Sub btnRestore_Click(sender As Object, e As EventArgs)
        Dim tab As TabPage = CType(CType(sender, Button).Parent, TabPage)
        Dim lbRestorePoints = CType(tab.Controls("lbRestorePoints"), ListBox)
        Dim rtbRestoreLog = CType(tab.Controls("rtbRestoreLog"), RichTextBox)

        If lbRestorePoints.SelectedIndex = -1 Then
            MessageBox.Show("Sélectionnez un point de restauration.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm = MessageBox.Show("Vous êtes sûr de vouloir restaurer le système ? Cela redémarrera l'ordinateur.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirm = DialogResult.Yes Then
            Try
                Dim psi As New ProcessStartInfo("rstrui.exe") With {
                    .UseShellExecute = True,
                    .Verb = "runas"
                }
                Process.Start(psi)
            Catch ex As Exception
                LogRestore(rtbRestoreLog, "Erreur : " & ex.Message)
            End Try
        End If
    End Sub

#End Region



#Region "Mise a jours auto"
    Public Class SoftwareInfo
        Public Property Name As String
        Public Property Version As String
        Public Property InstallerUrl As String
    End Class

    Private installedSoft As List(Of SoftwareInfo)
    Private latestSoft As List(Of SoftwareInfo)
    ' ✅ Récupérer les logiciels installés sur le PC
    Private Function GetInstalledSoftware() As List(Of SoftwareInfo)
        Dim softwares As New List(Of SoftwareInfo)
        Dim regKeys = New String() {
            "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            "SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        }

        For Each regKey In regKeys
            Using key As RegistryKey = Registry.LocalMachine.OpenSubKey(regKey)
                If key Is Nothing Then Continue For
                For Each subKeyName In key.GetSubKeyNames()
                    Using subKey As RegistryKey = key.OpenSubKey(subKeyName)
                        If subKey Is Nothing Then Continue For
                        Dim name = TryCast(subKey.GetValue("DisplayName"), String)
                        Dim version = TryCast(subKey.GetValue("DisplayVersion"), String)
                        If Not String.IsNullOrEmpty(name) Then
                            softwares.Add(New SoftwareInfo With {.Name = name, .Version = If(version, "0")})
                        End If
                    End Using
                Next
            End Using
        Next

        Return softwares
    End Function

    ' ✅ Charger le JSON de GitHub
    Private Async Function LoadLatestSoftwareAsync(url As String) As Task(Of List(Of SoftwareInfo))
        Try
            Using wc As New WebClient()
                Dim jsonData As String = Await wc.DownloadStringTaskAsync(url)
                Dim softwares As List(Of SoftwareInfo) = JsonConvert.DeserializeObject(Of List(Of SoftwareInfo))(jsonData)
                Return If(softwares, New List(Of SoftwareInfo)())
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement du JSON : " & ex.Message)
            Return New List(Of SoftwareInfo)()
        End Try
    End Function

    ' ✅ Mettre à jour la liste visuelle
    Private Sub UpdateSoftwareList()
        clbSoftware.Items.Clear()

        For Each soft In installedSoft
            Dim latest = latestSoft.FirstOrDefault(Function(l) l.Name.Equals(soft.Name, StringComparison.OrdinalIgnoreCase))

            If latest IsNot Nothing Then
                If latest.Version <> soft.Version Then
                    clbSoftware.Items.Add($"{soft.Name} (Installée: {soft.Version}, Disponible: {latest.Version})", False)
                Else
                    clbSoftware.Items.Add($"{soft.Name} (À jour)", False)
                End If
            Else
                clbSoftware.Items.Add($"{soft.Name} (Non trouvé dans la base)", False)
            End If
        Next
    End Sub

    ' ✅ Télécharger et installer les mises à jour sélectionnées
    Private Async Sub btnUpdateSelected_Click(sender As Object, e As EventArgs) Handles btnUpdateSelected.Click
        For Each idx As Integer In clbSoftware.CheckedIndices
            Dim itemText As String = clbSoftware.Items(idx).ToString()
            Dim name = itemText.Split("("c)(0).Trim()

            Dim soft = latestSoft.FirstOrDefault(Function(l) l.Name.Equals(name, StringComparison.OrdinalIgnoreCase))

            If soft IsNot Nothing AndAlso Not String.IsNullOrEmpty(soft.InstallerUrl) Then
                Try
                    Dim tempFile = Path.Combine(Path.GetTempPath(), Path.GetFileName(soft.InstallerUrl))
                    Using wc As New WebClient()
                        Await wc.DownloadFileTaskAsync(New Uri(soft.InstallerUrl), tempFile)
                    End Using

                    Process.Start(tempFile)
                Catch ex As Exception
                    MessageBox.Show($"Erreur lors de la mise à jour de {name}: {ex.Message}")
                End Try
            Else
                MessageBox.Show($"Aucune URL trouvée pour {name}. Impossible de mettre à jour.")
            End If
        Next
    End Sub
#End Region


#Region "Réparer Windows"


    Private Sub InitRepairTab()
        ' === Label Info ===
        Dim lblInfo As New Label()
        lblInfo.Text = "Répare les fichiers système corrompus et restaure l’intégrité de Windows."
        lblInfo.Width = 400
        lblInfo.Height = 30
        lblInfo.Top = 10
        lblInfo.Left = (421 - lblInfo.Width) \ 2
        lblInfo.TextAlign = ContentAlignment.MiddleCenter
        lblInfo.ForeColor = Color.Blue
        tabRepair.Controls.Add(lblInfo)

        ' === Bouton Vérifier ===
        Dim btnCheck As New Button()
        btnCheck.Text = "🔍 Vérifier les fichiers système"
        btnCheck.Width = 250
        btnCheck.Height = 35
        btnCheck.Top = lblInfo.Bottom + 10
        btnCheck.Left = (421 - btnCheck.Width) \ 2
        btnCheck.Name = "btnCheckSystem"
        AddHandler btnCheck.Click, AddressOf BtnCheckSystem_Click
        tabRepair.Controls.Add(btnCheck)

        ' === Bouton Réparer Windows ===
        Dim btnRepair As New Button()
        btnRepair.Text = "🛠️ Réparer Windows"
        btnRepair.Width = 250
        btnRepair.Height = 35
        btnRepair.Top = btnCheck.Bottom + 8
        btnRepair.Left = (421 - btnRepair.Width) \ 2
        btnRepair.Name = "btnRepairSystem"
        btnRepair.ForeColor = Color.Green
        AddHandler btnRepair.Click, AddressOf BtnRepairSystem_Click
        tabRepair.Controls.Add(btnRepair)

        ' === Bouton Réparer le démarrage (Bootmgr) ===
        Dim btnRepairBoot As New Button()
        btnRepairBoot.Text = "💾 Réparer le démarrage (Bootmgr)"
        btnRepairBoot.Width = 250
        btnRepairBoot.Height = 35
        btnRepairBoot.Top = btnRepair.Bottom + 8
        btnRepairBoot.Left = (421 - btnRepairBoot.Width) \ 2
        btnRepairBoot.Name = "btnRepairBoot"
        AddHandler btnRepairBoot.Click, AddressOf BtnRepairBoot_Click
        tabRepair.Controls.Add(btnRepairBoot)
        btnRepairBoot.ForeColor = Color.Green

        ' === Bouton Annuler ===
        Dim btnCancel As Button = TryCast(tabRepair.Controls("btnCancelRepair"), Button)
        If btnCancel Is Nothing Then
            btnCancel = New Button()
            btnCancel.Text = "❌ Annuler"
            btnCancel.Width = 250
            btnCancel.Height = 35
            btnCancel.Top = btnRepairBoot.Bottom + 8
            btnCancel.Left = (421 - btnCancel.Width) \ 2
            btnCancel.Name = "btnCancelRepair"
            btnCancel.ForeColor = Color.Red
            AddHandler btnCancel.Click, AddressOf BtnCancelRepair_Click

            tabRepair.Controls.Add(btnCancel)
        End If

        ' === ProgressBar ===
        Dim progress As New ProgressBar()
        progress.Name = "progressRepair"
        progress.Width = 370
        progress.Height = 20
        progress.Top = btnCancel.Bottom + 8
        progress.Left = (421 - progress.Width) \ 2
        progress.Style = ProgressBarStyle.Blocks
        tabRepair.Controls.Add(progress)

        ' === Zone de log ===
        Dim txtLog As New TextBox()
        txtLog.Multiline = True
        txtLog.ScrollBars = ScrollBars.Vertical
        txtLog.Width = 400
        txtLog.Height = 80
        txtLog.Top = progress.Bottom + 8
        txtLog.Left = (421 - txtLog.Width) \ 2
        txtLog.ReadOnly = True
        txtLog.ForeColor = Color.LightGreen

        txtLog.Font = New Font("Consolas", 9)
        txtLog.Name = "txtRepairLog"
        tabRepair.Controls.Add(txtLog)
    End Sub
    ' === Variables globales ===
    Private repairCts As CancellationTokenSource
    Private repairInProgress As Boolean = False

    Private Async Sub BtnRepairBoot_Click(sender As Object, e As EventArgs)
        Dim result = MessageBox.Show("Cette opération va tenter de réparer le démarrage de Windows (Bootmgr)." &
                                 vbCrLf & "Souhaitez-vous continuer ?", "Réparation du démarrage",
                                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.No Then Exit Sub

        Dim txtLog As TextBox = CType(tabRepair.Controls("txtRepairLog"), TextBox)
        Dim progress As ProgressBar = CType(tabRepair.Controls("progressRepair"), ProgressBar)
        Dim btnCheck = CType(tabRepair.Controls("btnCheckSystem"), Button)
        Dim btnRepair = CType(tabRepair.Controls("btnRepairSystem"), Button)
        Dim btnBoot = CType(tabRepair.Controls("btnRepairBoot"), Button)

        If repairInProgress Then
            MessageBox.Show("Une opération est déjà en cours.")
            Return
        End If

        repairInProgress = True
        btnCheck.Enabled = False
        btnRepair.Enabled = False


        txtLog.AppendText("=== Réparation du démarrage (Bootmgr) ===" & Environment.NewLine)
        progress.Style = ProgressBarStyle.Marquee

        Try
            Await Task.Run(Sub()
                               RunCmd("bootrec /fixmbr", txtLog)
                               RunCmd("bootrec /fixboot", txtLog)
                               RunCmd("bootrec /scanos", txtLog)
                               RunCmd("bootrec /rebuildbcd", txtLog)
                           End Sub)

            txtLog.AppendText("✅ Réparation du démarrage terminée !" & Environment.NewLine)
        Catch ex As Exception
            txtLog.AppendText("❌ Erreur pendant la réparation du démarrage : " & ex.Message & Environment.NewLine)
        Finally
            progress.Style = ProgressBarStyle.Blocks
            repairInProgress = False
            btnCheck.Enabled = True
            btnRepair.Enabled = True
        End Try
    End Sub

    ' === Vérifier les fichiers système ===
    Private Async Sub BtnCheckSystem_Click(sender As Object, e As EventArgs)

        Dim txtLog = GetControlByName(Of TextBox)("txtRepairLog")
        Dim progress = GetControlByName(Of ProgressBar)("progressRepair")
        Dim btnCheck = CType(tabRepair.Controls("btnCheckSystem"), Button)
        Dim btnRepair = CType(tabRepair.Controls("btnRepairSystem"), Button)
        Dim btnBoot = CType(tabRepair.Controls("btnRepairBoot"), Button)

        If repairInProgress Then
            MessageBox.Show("Une opération est déjà en cours.")
            Return
        End If

        repairInProgress = True
        btnRepair.Enabled = False
        btnBoot.Enabled = False
        btnCheck.Enabled = False

        repairCts = New CancellationTokenSource()
        Dim token = repairCts.Token

        txtLog.AppendText("🔍 Vérification des fichiers système en cours..." & Environment.NewLine)
        progress.Style = ProgressBarStyle.Marquee

        Try
            Dim result = Await RunCommandAsync("sfc /verifyonly", txtLog, token)
            txtLog.AppendText(Environment.NewLine & "✅ Vérification terminée." & Environment.NewLine)
        Catch ex As OperationCanceledException
            txtLog.AppendText(Environment.NewLine & "⚠️ Vérification annulée par l'utilisateur." & Environment.NewLine)
        Catch ex As Exception
            txtLog.AppendText(Environment.NewLine & "❌ Erreur : " & ex.Message & Environment.NewLine)
        Finally
            progress.Style = ProgressBarStyle.Blocks
            repairInProgress = False
            btnRepair.Enabled = True
            btnBoot.Enabled = True
            btnCheck.Enabled = True
        End Try
    End Sub


    ' === Réparer Windows ===
    Private Async Sub BtnRepairSystem_Click(sender As Object, e As EventArgs)
        Dim txtLog = GetControlByName(Of TextBox)("txtRepairLog")
        Dim progress = GetControlByName(Of ProgressBar)("progressRepair")
        Dim btnCheck = CType(tabRepair.Controls("btnCheckSystem"), Button)
        Dim btnBoot = CType(tabRepair.Controls("btnRepairBoot"), Button)
        Dim btnRepair = CType(tabRepair.Controls("btnRepairSystem"), Button)

        If repairInProgress Then
            MessageBox.Show("Une opération est déjà en cours.")
            Return
        End If

        repairInProgress = True
        btnCheck.Enabled = False
        btnBoot.Enabled = False
        btnRepair.Enabled = False
        repairCts = New CancellationTokenSource()
        Dim token = repairCts.Token

        txtLog.AppendText("🛠️ Réparation de Windows en cours..." & Environment.NewLine)
        progress.Style = ProgressBarStyle.Marquee

        Try
            ' --- DISM ---
            txtLog.AppendText("Exécution de DISM..." & Environment.NewLine)
            Dim dismResult = Await RunCommandAsync("DISM /Online /Cleanup-Image /RestoreHealth", txtLog, token)
            token.ThrowIfCancellationRequested()

            ' --- SFC ---
            txtLog.AppendText(Environment.NewLine & "Exécution de SFC..." & Environment.NewLine)
            Dim sfcResult = Await RunCommandAsync("sfc /scannow", txtLog, token)
            token.ThrowIfCancellationRequested()

            txtLog.AppendText(Environment.NewLine & "✅ Réparation terminée." & Environment.NewLine)

            ' Vérifier si redémarrage requis
            If dismResult.ToLower().Contains("restart required") OrElse sfcResult.ToLower().Contains("restart required") Then
                txtLog.AppendText(Environment.NewLine & "⚠️ Un redémarrage du système est nécessaire." & Environment.NewLine)
                Dim res = MessageBox.Show("Un redémarrage est nécessaire pour terminer la réparation. Redémarrer maintenant ?", "Redémarrage requis",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If res = DialogResult.Yes Then Process.Start("shutdown", "/r /t 5")
            End If

        Catch ex As OperationCanceledException
            txtLog.AppendText(Environment.NewLine & "⚠️ Réparation annulée par l'utilisateur." & Environment.NewLine)
        Catch ex As Exception
            txtLog.AppendText(Environment.NewLine & "❌ Erreur : " & ex.Message & Environment.NewLine)
        Finally
            progress.Style = ProgressBarStyle.Blocks
            repairInProgress = False
            btnCheck.Enabled = True
            btnBoot.Enabled = True
            btnRepair.Enabled = True

        End Try
    End Sub


    ' === Récupère un contrôle par son nom ===
    Private Function GetControlByName(Of T As Control)(name As String) As T
        For Each tp As TabPage In tabMain.TabPages
            For Each ctrl As Control In tp.Controls
                If TypeOf ctrl Is T AndAlso ctrl.Name = name Then
                    Return DirectCast(ctrl, T)
                End If
            Next
        Next
        Return Nothing
    End Function


    ' === Exécute une commande système avec support d'annulation ===
    Private Async Function RunCommandAsync(cmd As String, outputBox As TextBox, token As CancellationToken) As Task(Of String)
        Return Await Task.Run(Function()
                                  Dim output As String = ""
                                  Dim proc As Process = Nothing
                                  Try
                                      Dim psi As New ProcessStartInfo("cmd.exe", "/c " & cmd) With {
                                      .RedirectStandardOutput = True,
                                      .RedirectStandardError = True,
                                      .UseShellExecute = False,
                                      .CreateNoWindow = True
                                  }

                                      proc = Process.Start(psi)

                                      While Not proc.StandardOutput.EndOfStream
                                          If token.IsCancellationRequested Then
                                              Try
                                                  proc.Kill()
                                              Catch
                                              End Try
                                              token.ThrowIfCancellationRequested()
                                          End If

                                          Dim line = proc.StandardOutput.ReadLine()
                                          output &= line & Environment.NewLine
                                          outputBox.Invoke(Sub() outputBox.AppendText(line & Environment.NewLine))
                                      End While

                                      proc.WaitForExit()
                                  Catch ex As OperationCanceledException
                                      outputBox.Invoke(Sub() outputBox.AppendText(vbCrLf & "⚠️ Processus interrompu." & vbCrLf))
                                      Throw
                                  Catch ex As Exception
                                      outputBox.Invoke(Sub() outputBox.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine))
                                  Finally
                                      If proc IsNot Nothing AndAlso Not proc.HasExited Then
                                          Try : proc.Kill() : Catch : End Try
                                      End If
                                  End Try

                                  Return output
                              End Function, token)
    End Function


    ' === Bouton Annuler ===
    Private Sub BtnCancelRepair_Click(sender As Object, e As EventArgs)
        If repairInProgress Then
            If repairCts IsNot Nothing AndAlso Not repairCts.IsCancellationRequested Then
                repairCts.Cancel()
                Dim txtLog = GetControlByName(Of TextBox)("txtRepairLog")
                If txtLog IsNot Nothing Then
                    txtLog.AppendText(vbCrLf & "⚠️ Annulation demandée par l'utilisateur..." & vbCrLf)
                End If
            End If
        Else
            MessageBox.Show("Aucune réparation n'est en cours.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    Private Sub RunCmd(command As String, txtLog As TextBox)
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c " & command) With {
            .RedirectStandardOutput = True,
            .RedirectStandardError = True,
            .UseShellExecute = False,
            .CreateNoWindow = True
        }

            Using proc As Process = Process.Start(psi)
                Dim output As String = proc.StandardOutput.ReadToEnd()
                Dim errors As String = proc.StandardError.ReadToEnd()
                proc.WaitForExit()

                If output.Trim() <> "" Then txtLog.Invoke(Sub() txtLog.AppendText(output & Environment.NewLine))
                If errors.Trim() <> "" Then txtLog.Invoke(Sub() txtLog.AppendText("Erreur : " & errors & Environment.NewLine))
            End Using
        Catch ex As Exception
            txtLog.Invoke(Sub() txtLog.AppendText("Erreur : " & ex.Message & Environment.NewLine))
        End Try
    End Sub


#End Region

#Region "Tester RAM"
    ' === Déclaration globale dans la Form ===
    Private ramTestCts As CancellationTokenSource

    Private Sub InitTabRAM()
        Dim tabRAM As New TabPage()
        tabRAM.Text = "Tester la RAM"

        If tabMain.TabPages.Count >= 6 Then
            tabMain.TabPages.Insert(5, tabRAM)
        Else
            tabMain.TabPages.Add(tabRAM)
        End If

        ' === Label Info ===
        Dim lblRamInfo As New Label()
        lblRamInfo.Text = "Tester les barrettes de RAM de votre système."
        lblRamInfo.Width = 400
        lblRamInfo.Height = 40
        lblRamInfo.Top = 10
        lblRamInfo.Left = (421 - lblRamInfo.Width) \ 2
        lblRamInfo.TextAlign = ContentAlignment.MiddleCenter
        lblRamInfo.ForeColor = Color.Blue
        tabRAM.Controls.Add(lblRamInfo)

        ' === Bouton Test Rapide ===
        Dim btnQuickTest As New Button()
        btnQuickTest.Text = "⚡ Test rapide des barrettes RAM"
        btnQuickTest.Width = 250
        btnQuickTest.Height = 35
        btnQuickTest.Top = lblRamInfo.Bottom + 10
        btnQuickTest.Left = (421 - btnQuickTest.Width) \ 2
        AddHandler btnQuickTest.Click, Async Sub() Await RunQuickRamTestAsync()
        tabRAM.Controls.Add(btnQuickTest)

        ' === Bouton Test Complet ===
        Dim btnFullTest As New Button()
        btnFullTest.Text = "🧠 Test complet (redémarrage requis)"
        btnFullTest.Width = 250
        btnFullTest.Height = 35
        btnFullTest.Top = btnQuickTest.Bottom + 10
        btnFullTest.Left = (421 - btnFullTest.Width) \ 2
        AddHandler btnFullTest.Click, Async Sub() Await RunFullRamTestAsync()
        tabRAM.Controls.Add(btnFullTest)
        btnFullTest.Name = "btnFullTest"

        ' === Bouton Annuler ===
        Dim btnCancelRam As New Button()
        btnCancelRam.Text = "❌ Annuler"
        btnCancelRam.Width = 250
        btnCancelRam.Height = 35
        btnCancelRam.Top = btnFullTest.Bottom + 10
        btnCancelRam.Left = (421 - btnCancelRam.Width) \ 2
        btnCancelRam.ForeColor = Color.Red
        AddHandler btnCancelRam.Click, Sub(sender, e)
                                           If ramTestCts IsNot Nothing Then
                                               ramTestCts.Cancel()
                                               MessageBox.Show("Annulation demandée...")
                                           End If
                                       End Sub
        tabRAM.Controls.Add(btnCancelRam)

        ' === ProgressBar ===
        Dim progressRam As New ProgressBar()
        progressRam.Name = "progressRam"
        progressRam.Width = 350
        progressRam.Height = 20
        progressRam.Top = btnCancelRam.Bottom + 15
        progressRam.Left = (421 - progressRam.Width) \ 2
        progressRam.Style = ProgressBarStyle.Blocks
        tabRAM.Controls.Add(progressRam)

        ' === TextBox Log ===
        Dim txtRamLog As New TextBox()
        txtRamLog.Multiline = True
        txtRamLog.ScrollBars = ScrollBars.Vertical
        txtRamLog.Width = 400
        txtRamLog.Height = 140
        txtRamLog.Top = progressRam.Bottom + 10
        txtRamLog.Left = 10
        txtRamLog.ReadOnly = True
        txtRamLog.ForeColor = Color.LightGreen
        txtRamLog.Font = New Font("Consolas", 9)
        txtRamLog.Name = "txtRamLog"
        tabRAM.Controls.Add(txtRamLog)
    End Sub

    ' === Test rapide RAM réel sous Windows ===
    Private Async Function RunQuickRamTestAsync() As Task
        Dim txtRamLog = GetControlByName(Of TextBox)("txtRamLog")
        Dim progressRam = GetControlByName(Of ProgressBar)("progressRam")
        Dim btnFullTest = GetControlByName(Of Button)("btnFullTest") ' Test complet
        ramTestCts = New CancellationTokenSource()
        Dim token = ramTestCts.Token

        ' Désactiver le bouton test complet
        If btnFullTest IsNot Nothing Then btnFullTest.Enabled = False

        ' Vérifier la RAM disponible
        Dim requiredMemory As Long = 500L * 1024L * 1024L ' 500 Mo
        If My.Computer.Info.AvailablePhysicalMemory < requiredMemory Then
            MessageBox.Show("Pas assez de mémoire libre pour tester.")
            If btnFullTest IsNot Nothing Then btnFullTest.Enabled = True
            Return
        End If

        Dim testDurationMinutes As Double = 2 ' Durée du test en minutes
        Dim hasError As Boolean = False
        Dim totalMilliseconds As Double = testDurationMinutes * 60 * 1000

        Try
            txtRamLog.AppendText("⚡ Test rapide des barrettes RAM démarré...               ⚠️ Merci de patienter " & testDurationMinutes & " minutes ⚠️" & Environment.NewLine)
            progressRam.Style = ProgressBarStyle.Continuous
            progressRam.Minimum = 0
            progressRam.Maximum = 100
            progressRam.Value = 0

            Dim sw As Stopwatch = Stopwatch.StartNew()

            While sw.Elapsed.TotalMinutes < testDurationMinutes
                token.ThrowIfCancellationRequested()

                ' Allouer un bloc mémoire de 500 Mo
                Dim memoryBlock(requiredMemory - 1) As Byte

                ' Remplissage
                For i As Long = 0 To requiredMemory - 1
                    memoryBlock(i) = CByte(i Mod 256)
                Next

                ' Vérification
                For i As Long = 0 To requiredMemory - 1
                    If memoryBlock(i) <> CByte(i Mod 256) Then
                        hasError = True
                        Exit For
                    End If
                Next

                ' Libération mémoire
                memoryBlock = Nothing
                GC.Collect()

                ' Mise à jour ProgressBar et temps restant
                Dim percent = CInt(Math.Min(100, (sw.Elapsed.TotalMilliseconds / totalMilliseconds) * 100))
                progressRam.Value = percent
                Dim remaining = Math.Max(0, testDurationMinutes - sw.Elapsed.TotalMinutes)
                txtRamLog.Text = $"⚡ Test rapide des barrettes RAM en cours...             ⏳ Temps restant estimé : {remaining:F1} minutes ⏳"

                ' Pause pour UI responsive
                Await Task.Delay(50, token)
            End While

            ' Affichage résultat final
            txtRamLog.Clear()
            txtRamLog.AppendText(If(hasError,
                              "⚠️ Test rapide terminé — Erreurs détectées !" & Environment.NewLine,
                              "✅ Test rapide terminé — Pas d'erreurs." & Environment.NewLine))

        Catch ex As OperationCanceledException
            txtRamLog.Clear()
            txtRamLog.AppendText("❌ Test RAM annulé." & Environment.NewLine)
        Catch ex As Exception
            txtRamLog.Clear()
            txtRamLog.AppendText("❌ Erreur pendant le test : " & ex.Message & Environment.NewLine)
            txtRamLog.ForeColor = Color.Red
        Finally
            progressRam.Style = ProgressBarStyle.Blocks
            progressRam.Value = 0
            ramTestCts = Nothing

            ' Réactiver le bouton Test complet
            If btnFullTest IsNot Nothing Then btnFullTest.Enabled = True

            ' Libération mémoire finale
            GC.Collect()
        End Try
    End Function



    ' === Test complet RAM nécessitant redémarrage ===
    Private Async Function RunFullRamTestAsync() As Task
        Dim txtRamLog = GetControlByName(Of TextBox)("txtRamLog")
        Dim progressRam = GetControlByName(Of ProgressBar)("progressRam")
        ramTestCts = New CancellationTokenSource()
        Dim token = ramTestCts.Token

        Try
            progressRam.Style = ProgressBarStyle.Marquee
            txtRamLog.AppendText("🧠 Test complet des barrettes RAM démarré..." & Environment.NewLine)

            ' Simulation test complet réel (ex : allocation plus grande ou plus de passes)
            Dim memoryBlock As Byte() = New Byte(10000000) {} ' 10 Mo
            For i = 0 To memoryBlock.Length - 1
                token.ThrowIfCancellationRequested()
                memoryBlock(i) = CByte(i Mod 256)
            Next

            Dim hasError As Boolean = False
            For i = 0 To memoryBlock.Length - 1
                token.ThrowIfCancellationRequested()
                If memoryBlock(i) <> CByte(i Mod 256) Then
                    hasError = True
                    Exit For
                End If
            Next

            txtRamLog.AppendText(If(hasError, "⚠️ Test complet terminé — Erreurs détectées !" & Environment.NewLine,
                                 "✅ Test complet terminé — Pas d'erreurs." & Environment.NewLine))

            ' Redémarrage automatique si non annulé
            If Not token.IsCancellationRequested Then
                Dim res = MessageBox.Show("Le test complet nécessite un redémarrage pour finir. Redémarrer maintenant ?", "Redémarrage requis",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If res = DialogResult.Yes Then
                    Process.Start("mdsched.exe")
                Else
                    txtRamLog.AppendText("❌ Redémarrage refusé, test complet non terminé." & Environment.NewLine)
                End If
            End If

        Catch ex As OperationCanceledException
            txtRamLog.AppendText("❌ Test RAM annulé." & Environment.NewLine)
        Finally
            progressRam.Style = ProgressBarStyle.Blocks
            ramTestCts = Nothing
        End Try
    End Function


#End Region
#Region "Option de démarrage"
    ' === Onglet : Options de démarrage ===
    Private Sub InitTabBootOptions()
        ' Créer la page
        Dim TabBoot As New TabPage("Option de démarrage")
        TabBoot.Name = "TabBoot"

        ' === Label d’information ===
        Dim lblInfo As New Label()
        lblInfo.Text = "Choisissez un mode de démarrage pour le prochain redémarrage de Windows."
        lblInfo.Width = 400
        lblInfo.Height = 40
        lblInfo.Top = 10
        lblInfo.Left = (421 - lblInfo.Width) \ 2
        lblInfo.TextAlign = ContentAlignment.MiddleCenter
        lblInfo.ForeColor = Color.Blue
        TabBoot.Controls.Add(lblInfo)

        ' === Bouton BIOS / UEFI ===
        Dim btnUEFI As New Button()
        btnUEFI.Text = "🔧 Accèder au BIOS / UEFI"
        btnUEFI.Width = 250
        btnUEFI.Height = 35
        btnUEFI.Top = lblInfo.Bottom + 10
        btnUEFI.Left = (421 - btnUEFI.Width) \ 2
        AddHandler btnUEFI.Click, AddressOf BtnUEFI_Click
        TabBoot.Controls.Add(btnUEFI)

        ' === Bouton Mode sans échec ===
        Dim btnSafeMode As New Button()
        btnSafeMode.Text = "🪟 Démarrer en mode sans échec"
        btnSafeMode.Width = 250
        btnSafeMode.Height = 35
        btnSafeMode.Top = btnUEFI.Bottom + 10
        btnSafeMode.Left = (421 - btnSafeMode.Width) \ 2
        AddHandler btnSafeMode.Click, AddressOf BtnSafeMode_Click
        TabBoot.Controls.Add(btnSafeMode)

        ' === Bouton Mode Recovery ===
        Dim btnRecovery As New Button()
        btnRecovery.Text = "♻️ Démarrer dans l’environnement de récupération"
        btnRecovery.Width = 300
        btnRecovery.Height = 35
        btnRecovery.Top = btnSafeMode.Bottom + 10
        btnRecovery.Left = (421 - btnRecovery.Width) \ 2
        AddHandler btnRecovery.Click, AddressOf BtnRecovery_Click
        TabBoot.Controls.Add(btnRecovery)
        ' === Ajout de la page au bon endroit ===
        tabMain.TabPages.Add(TabBoot)

        ' Réorganisation des onglets
        If tabMain.TabPages.Contains(TabBoot) Then
            tabMain.TabPages.Remove(TabBoot)
        End If

        Dim indexReparer As Integer = tabMain.TabPages.IndexOf(TabPage4)
        If indexReparer >= 0 Then
            tabMain.TabPages.Insert(indexReparer + 1, TabBoot)
        End If

        ' "Mise à jour logiciels" toujours en dernier
        If tabMain.TabPages.Contains(TabPage8) Then
            tabMain.TabPages.Remove(TabPage8)
            tabMain.TabPages.Add(TabPage8)
        End If

    End Sub
    ' === Ouvrir le BIOS / UEFI au redémarrage ===
    Private Sub BtnUEFI_Click(sender As Object, e As EventArgs)
        Dim res = MessageBox.Show("Voulez-vous redémarrer maintenant pour entrer dans le BIOS / UEFI ?",
                              "Démarrage UEFI", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If res = DialogResult.Yes Then
            Try
                Process.Start(New ProcessStartInfo("shutdown", "/r /fw /t 0") With {.CreateNoWindow = True, .UseShellExecute = False})
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try
        End If
    End Sub

    ' === Démarrer en mode sans échec ===
    Private Sub BtnSafeMode_Click(sender As Object, e As EventArgs)
        Dim res = MessageBox.Show("Le mode sans échec va être activé au prochain redémarrage. Redémarrer maintenant ?",
                              "Mode sans échec", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If res = DialogResult.Yes Then
            Try
                ' Active le mode sans échec
                Process.Start(New ProcessStartInfo("bcdedit", "/set {current} safeboot minimal") With {.CreateNoWindow = True, .UseShellExecute = False})
                ' Redémarrage immédiat
                Process.Start(New ProcessStartInfo("shutdown", "/r /t 0") With {.CreateNoWindow = True, .UseShellExecute = False})
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try
        End If
    End Sub

    ' === Démarrer dans le mode de récupération Windows ===
    Private Sub BtnRecovery_Click(sender As Object, e As EventArgs)
        Dim res = MessageBox.Show("Redémarrer maintenant dans l'environnement de récupération Windows ?",
                              "Mode récupération", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If res = DialogResult.Yes Then
            Try
                Process.Start(New ProcessStartInfo("shutdown", "/r /o /t 0") With {.CreateNoWindow = True, .UseShellExecute = False})
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try
        End If
    End Sub

#End Region

#Region "Tester les périphériques"
    Private Sub InitTabDevices()


    End Sub

    Private Async Sub BtnTestStorage_Click(sender As Object, e As EventArgs)
        Dim txtLog = GetControlByName(Of TextBox)("txtDevicesLog")
        Dim progress = GetControlByName(Of ProgressBar)("progressDevices")
        txtLog.AppendText("💾 Test SSD/HDD démarré..." & Environment.NewLine)
        progress.Style = ProgressBarStyle.Marquee

        Try
            ' Récupération des disques via WMI
            Dim searcher As New Management.ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive")
            For Each drive As Management.ManagementObject In searcher.Get()
                txtLog.AppendText($"🔹 {drive("Model")} - {drive("Size") / 1024 / 1024 / 1024:N2} Go" & Environment.NewLine)
                Dim status As String = If(drive("Status") IsNot Nothing, drive("Status").ToString(), "Inconnu")
                txtLog.AppendText($"   Statut SMART : {status}" & Environment.NewLine)
                Await Task.Delay(500) ' petit délai pour UI
            Next
            txtLog.AppendText("✅ Test SSD/HDD terminé." & Environment.NewLine)
        Catch ex As Exception
            txtLog.AppendText("❌ Erreur SSD/HDD : " & ex.Message & Environment.NewLine)
        Finally
            progress.Style = ProgressBarStyle.Blocks
        End Try
    End Sub
    Private Async Sub BtnTestGPU_Click(sender As Object, e As EventArgs)
        Dim txtLog = GetControlByName(Of TextBox)("txtDevicesLog")
        Dim progress = GetControlByName(Of ProgressBar)("progressDevices")
        txtLog.AppendText("🎮 Test Carte Graphique démarré..." & Environment.NewLine)
        progress.Style = ProgressBarStyle.Marquee

        Try
            Dim searcher As New Management.ManagementObjectSearcher("SELECT * FROM Win32_VideoController")
            For Each gpu As Management.ManagementObject In searcher.Get()
                txtLog.AppendText($"🔹 {gpu("Name")} - RAM: {gpu("AdapterRAM") / 1024 / 1024:N0} Mo" & Environment.NewLine)
                Dim status As String = If(gpu("Status") IsNot Nothing, gpu("Status").ToString(), "Inconnu")
                txtLog.AppendText($"   Statut : {status}" & Environment.NewLine)
                Await Task.Delay(500)
            Next
            txtLog.AppendText("✅ Test Carte Graphique terminé." & Environment.NewLine)
        Catch ex As Exception
            txtLog.AppendText("❌ Erreur GPU : " & ex.Message & Environment.NewLine)
        Finally
            progress.Style = ProgressBarStyle.Blocks
        End Try
    End Sub
    Private Async Sub BtnTestBattery_Click(sender As Object, e As EventArgs)
        Dim txtLog = GetControlByName(Of TextBox)("txtDevicesLog")
        Dim progress = GetControlByName(Of ProgressBar)("progressDevices")
        txtLog.AppendText("🔋 Test Batterie démarré..." & Environment.NewLine)
        progress.Style = ProgressBarStyle.Marquee

        Try
            Dim searcher As New Management.ManagementObjectSearcher("SELECT * FROM Win32_Battery")
            For Each battery As Management.ManagementObject In searcher.Get()
                txtLog.AppendText($"🔹 {battery("Name")} - État : {battery("BatteryStatus")}" & Environment.NewLine)
                Await Task.Delay(500)
            Next
            txtLog.AppendText("✅ Test Batterie terminé." & Environment.NewLine)
        Catch ex As Exception
            txtLog.AppendText("❌ Erreur Batterie : " & ex.Message & Environment.NewLine)
        Finally
            progress.Style = ProgressBarStyle.Blocks
        End Try

    End Sub
#End Region


#Region "MediaCreationFull"

    ' --- Champs globaux ---
    Private tabMediaCreation As TabPage
    Private usbCheckBoxes As New List(Of CheckBox)
    Private panelUSB As Panel

    Private btnDownloadISO As Button
    Private btnInstallSetup As Button
    Private btnCreateUSB As Button
    Private btnCancelMedia As Button
    Private btnDeleteISO As Button
    Private cbVersion As ComboBox
    Private cbArch As ComboBox
    Private txtMediaLogInfo As TextBox
    Private progressMedia As ProgressBar

    Private cancelSource As CancellationTokenSource
    Private downloadInProgress As Boolean = False

    ' Dossier où seront stockés les ISO
    Private ReadOnly ISO_FOLDER As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PcTool", "ISO")

    ' ===========================
    ' Méthode pour Lock/Unlock l'interface
    ' ===========================
    Private Sub SetMediaUIEnabled(enabled As Boolean)
        Try
            If btnDownloadISO.InvokeRequired Then
                btnDownloadISO.Invoke(Sub() SetMediaUIEnabled(enabled))
                Return
            End If

            btnDownloadISO.Enabled = enabled
            btnInstallSetup.Enabled = enabled

            ' Bloquer "Créer clé USB" si "Windows 11 Bypass" est sélectionné
            Dim isBypass As Boolean = (cbVersion IsNot Nothing AndAlso cbVersion.SelectedItem IsNot Nothing AndAlso cbVersion.SelectedItem.ToString().Contains("Bypass"))
            btnCreateUSB.Enabled = enabled AndAlso Not isBypass

            cbVersion.Enabled = enabled
            ' cbArch désactivé si Windows 11 (uniquement x64)
            cbArch.Enabled = enabled AndAlso Not (cbVersion IsNot Nothing AndAlso cbVersion.SelectedItem IsNot Nothing AndAlso cbVersion.SelectedItem.ToString().Contains("11"))

            btnCancelMedia.Enabled = Not enabled
            btnDeleteISO.Enabled = enabled
            SetUSBPanelEnabled(enabled)
        Catch ex As Exception
            ' Ignorer les erreurs UI
        End Try
    End Sub

    ' --- Nom canonique des ISO ---
    Private Function CanonicalISOName(version As String, arch As String) As String
        Dim a = If(arch.Contains("64"), "x64", "x86")
        Dim v As String
        If version.Contains("11") Then
            v = "Windows_11"
        Else
            v = "Windows_10"
        End If
        Return $"{v}_{a}.iso"
    End Function

    ' ===========================
    ' Événement changement de version
    ' ===========================
    Private Sub CbVersion_SelectedIndexChanged(sender As Object, e As EventArgs)
        If cbVersion Is Nothing OrElse cbArch Is Nothing Then Return

        Dim selectedVersion As String = cbVersion.SelectedItem.ToString()

        ' Si Windows 11 (normal ou Bypass) sélectionné, bloquer x86
        If selectedVersion.Contains("11") Then
            cbArch.Items.Clear()
            cbArch.Items.Add("x64 (64 bits)")
            cbArch.SelectedIndex = 0
            cbArch.Enabled = False
        Else
            ' Windows 10 : réactiver les deux architectures
            cbArch.Enabled = True
            If cbArch.Items.Count < 2 Then
                cbArch.Items.Clear()
                cbArch.Items.AddRange(New String() {"x64 (64 bits)", "x86 (32 bits)"})
                cbArch.SelectedIndex = 0
            End If
        End If

        ' Bloquer le bouton "Créer clé USB" si Bypass sélectionné
        If selectedVersion.Contains("Bypass") Then
            btnCreateUSB.Enabled = False
            btnCreateUSB.BackColor = Color.LightGray
        Else
            btnCreateUSB.Enabled = True
            btnCreateUSB.BackColor = SystemColors.Control
        End If
    End Sub


#Region "Initialisation Media Creation Tool"
    ' ===========================
    ' Initialisation de l'onglet
    ' ===========================
    Private Sub InitMediaCreationTab()
        ' Créer la tab
        tabMediaCreation = New TabPage("Media Creation Windows")
        tabMediaCreation.Name = "tabMediaCreation"

        ' Titre
        Dim lblInfo As New Label() With {
            .Text = "Créer ou installer Windows depuis un ISO officiel.",
            .Width = 400,
            .Height = 20,
            .Top = 5,
            .Left = (421 - 400) \ 2,
            .TextAlign = ContentAlignment.MiddleCenter,
            .ForeColor = Color.Blue,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        }
        tabMediaCreation.Controls.Add(lblInfo)

        ' Version label + combobox
        Dim lblVersion As New Label() With {
            .Text = "Version :",
            .AutoSize = True,
            .Top = lblInfo.Bottom + 8,
            .Left = 10
        }
        tabMediaCreation.Controls.Add(lblVersion)

        cbVersion = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 140,
            .Top = lblVersion.Top - 3,
            .Left = lblVersion.Right + 5
        }
        cbVersion.Items.AddRange(New String() {"Windows 11", "Windows 11 Bypass TPM", "Windows 10"})
        cbVersion.SelectedIndex = 0
        AddHandler cbVersion.SelectedIndexChanged, AddressOf CbVersion_SelectedIndexChanged
        tabMediaCreation.Controls.Add(cbVersion)

        ' Arch label + combobox
        Dim lblArch As New Label() With {
            .Text = "Arch :",
            .AutoSize = True,
            .Top = lblVersion.Bottom + 8,
            .Left = 10
        }
        tabMediaCreation.Controls.Add(lblArch)

        cbArch = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Width = 140,
            .Top = lblArch.Top - 3,
            .Left = lblArch.Right + 5
        }
        cbArch.Items.AddRange(New String() {"x64 (64 bits)", "x86 (32 bits)"})
        cbArch.SelectedIndex = 0
        tabMediaCreation.Controls.Add(cbArch)

        ' === Bouton Supprimer dossier ISO ===
        btnDeleteISO = New Button() With {
            .Text = "🗑️ Supprimer",
            .Width = 90,
            .Height = 22,
            .Top = lblArch.Top - 2,
            .Left = cbArch.Right + 5,
            .Font = New Font("Segoe UI", 7.5F),
            .BackColor = Color.LightCoral,
            .Name = "btnDeleteISO"
        }
        AddHandler btnDeleteISO.Click, AddressOf BtnDeleteISO_Click
        tabMediaCreation.Controls.Add(btnDeleteISO)

        ' Panel USB à droite
        Dim lblUSB As New Label() With {
            .Text = "USB :",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8, FontStyle.Bold),
            .Left = 305,
            .Top = lblInfo.Bottom + 8
        }
        tabMediaCreation.Controls.Add(lblUSB)

        panelUSB = New Panel() With {
            .Name = "panelUSB",
            .BorderStyle = BorderStyle.FixedSingle,
            .Width = 95,
            .Left = 310,
            .Top = lblUSB.Bottom + 2,
            .AutoScroll = True
        }
        tabMediaCreation.Controls.Add(panelUSB)

        ' Boutons (colonne gauche)
        btnDownloadISO = New Button() With {
            .Text = "⬇️ Télécharger ISO",
            .Width = 180,
            .Height = 26,
            .Top = lblArch.Bottom + 10,
            .Left = 10
        }
        AddHandler btnDownloadISO.Click, AddressOf BtnDownloadISO_Click
        tabMediaCreation.Controls.Add(btnDownloadISO)

        btnInstallSetup = New Button() With {
            .Text = "💻 Installer (Setup)",
            .Width = 180,
            .Height = 26,
            .Top = btnDownloadISO.Bottom + 4,
            .Left = 10
        }
        AddHandler btnInstallSetup.Click, AddressOf BtnInstallSetup_Click
        tabMediaCreation.Controls.Add(btnInstallSetup)

        btnCreateUSB = New Button() With {
            .Text = "🔑 Créer clé USB",
            .Width = 180,
            .Height = 26,
            .Top = btnInstallSetup.Bottom + 4,
            .Left = 10
        }
        AddHandler btnCreateUSB.Click, AddressOf BtnCreateUSB_Click
        tabMediaCreation.Controls.Add(btnCreateUSB)

        btnCancelMedia = New Button() With {
            .Text = "❌ Annuler",
            .Width = 180,
            .Height = 26,
            .Top = btnCreateUSB.Bottom + 4,
            .Left = 10,
            .Enabled = False,
            .ForeColor = Color.Red
        }
        AddHandler btnCancelMedia.Click, AddressOf BtnCancelMedia_Click
        tabMediaCreation.Controls.Add(btnCancelMedia)

        ' Ajuster la hauteur du panel USB pour qu'il arrive au niveau du dernier bouton
        panelUSB.Height = btnCancelMedia.Bottom - panelUSB.Top

        ' Progress + log
        progressMedia = New ProgressBar() With {
            .Width = 395,
            .Height = 18,
            .Top = btnCancelMedia.Bottom + 5,
            .Left = 10,
            .Visible = True
        }
        tabMediaCreation.Controls.Add(progressMedia)

        txtMediaLogInfo = New TextBox() With {
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Width = 395,
            .Left = 10,
            .ReadOnly = True,
            .Font = New Font("Consolas", 8),
            .ForeColor = Color.Black,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle,
            .Visible = True,
            .Name = "txtMediaLogInfo"
        }

        ' === AJOUTER L'ONGLET À LA 6ÈME POSITION AVANT de définir txtMediaLogInfo ===
        If tabMain.TabPages.Count >= 6 Then
            tabMain.TabPages.Insert(5, tabMediaCreation)
        Else
            tabMain.TabPages.Add(tabMediaCreation)
        End If

        ' Maintenant calculer la position et hauteur
        txtMediaLogInfo.Top = progressMedia.Bottom + 5
        txtMediaLogInfo.Height = Math.Max(80, tabMediaCreation.ClientSize.Height - txtMediaLogInfo.Top - 5)

        tabMediaCreation.Controls.Add(txtMediaLogInfo)
        txtMediaLogInfo.BringToFront()

        LogMedia("-------------------     En attente     -------------------")

        ' Créer le dossier ISO
        Try
            Directory.CreateDirectory(ISO_FOLDER)
        Catch
        End Try

        ' Détection USB
        DetectUSBDrives()
        StartUSBWatcher()
    End Sub

    ' ===========================
    ' Détection USB
    ' ===========================
    Private Sub DetectUSBDrives()
        Try
            If panelUSB Is Nothing Then Return
            Dim currentlySelected As String = GetSelectedUSB()

            panelUSB.Controls.Clear()
            usbCheckBoxes.Clear()
            Dim topPos As Integer = 5

            For Each d As DriveInfo In DriveInfo.GetDrives()
                If d.DriveType = DriveType.Removable AndAlso d.IsReady Then
                    Dim labelText As String = d.Name
                    Dim chk As New CheckBox() With {
                        .Text = labelText,
                        .AutoSize = True,
                        .Top = topPos,
                        .Left = 5,
                        .Font = New Font("Segoe UI", 8, FontStyle.Regular)
                    }
                    AddHandler chk.CheckedChanged, AddressOf USBCheckBox_CheckedChanged
                    panelUSB.Controls.Add(chk)
                    usbCheckBoxes.Add(chk)
                    If Not String.IsNullOrEmpty(currentlySelected) AndAlso String.Equals(currentlySelected, labelText, StringComparison.OrdinalIgnoreCase) Then
                        chk.Checked = True
                    End If
                    topPos += 22
                End If
            Next
        Catch ex As Exception
            LogMedia("⚠️ Erreur détection USB : " & ex.Message)
        End Try
    End Sub

    Private Sub StartUSBWatcher()
        Try
            usbWatcher = New ManagementEventWatcher("root\CIMV2", "SELECT * FROM Win32_VolumeChangeEvent WHERE EventType = 2 OR EventType = 3")
            AddHandler usbWatcher.EventArrived, AddressOf USBChanged
            usbWatcher.Start()
        Catch ex As Exception
            LogMedia("⚠️ Impossible de démarrer la surveillance USB : " & ex.Message)
        End Try
    End Sub

    Private Sub USBChanged(sender As Object, e As EventArrivedEventArgs)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() DetectUSBDrives())
        Else
            DetectUSBDrives()
        End If
    End Sub

    Private Sub USBCheckBox_CheckedChanged(sender As Object, e As EventArgs)
        Dim chk = TryCast(sender, CheckBox)
        If chk Is Nothing Then Return
        If chk.Checked Then
            For Each c In usbCheckBoxes
                If c IsNot chk Then c.Checked = False
            Next
        End If
    End Sub

    Private Function GetSelectedUSB() As String
        Dim sel = usbCheckBoxes.FirstOrDefault(Function(cb) cb.Checked)
        If sel IsNot Nothing Then Return sel.Text
        Return ""
    End Function

    Private Sub SetUSBPanelEnabled(state As Boolean)
        If panelUSB IsNot Nothing Then
            If panelUSB.InvokeRequired Then
                panelUSB.Invoke(Sub() panelUSB.Enabled = state)
            Else
                panelUSB.Enabled = state
            End If
        End If
    End Sub

    ' ===========================
    ' Log helper
    ' ===========================
    Private Sub LogMedia(message As String)
        If txtMediaLogInfo.InvokeRequired Then
            txtMediaLogInfo.Invoke(New Action(Sub() LogMedia(message)))
        Else
            txtMediaLogInfo.AppendText(message & Environment.NewLine)
            txtMediaLogInfo.SelectionStart = txtMediaLogInfo.Text.Length
            txtMediaLogInfo.ScrollToCaret()
        End If
    End Sub

    ' ===========================
    ' Bouton Supprimer dossier ISO
    ' ===========================
    Private Sub BtnDeleteISO_Click(sender As Object, e As EventArgs)
        Try
            If Not Directory.Exists(ISO_FOLDER) Then
                MessageBox.Show("Le dossier ISO n'existe pas.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim isoFiles = Directory.GetFiles(ISO_FOLDER, "*.iso")
            If isoFiles.Length = 0 Then
                MessageBox.Show("Aucun fichier ISO à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim totalSize As Long = 0
            For Each f In isoFiles
                totalSize += (New FileInfo(f)).Length
            Next
            Dim sizeGB As Double = totalSize / 1024.0 / 1024.0 / 1024.0

            Dim result = MessageBox.Show(
                $"Voulez-vous supprimer tous les fichiers ISO ?" & vbCrLf & vbCrLf &
                $"Nombre de fichiers : {isoFiles.Length}" & vbCrLf &
                $"Espace disque libéré : {sizeGB:F2} Go" & vbCrLf & vbCrLf,
         "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If result = DialogResult.Yes Then
                Dim deletedCount As Integer = 0
                Dim failedCount As Integer = 0

                For Each f In isoFiles
                    Try
                        File.Delete(f)
                        LogMedia($"🗑️ Supprimé : {Path.GetFileName(f)}")
                        deletedCount += 1
                    Catch ex As Exception
                        LogMedia($"⚠️ Erreur suppression {Path.GetFileName(f)} : {ex.Message}")
                        failedCount += 1
                    End Try
                Next

                Dim msg As String = $"Suppression terminée !" & vbCrLf & vbCrLf &
                                   $"✅ Fichiers supprimés : {deletedCount}" & vbCrLf &
                                   $"💾 Espace libéré : {sizeGB:F2} Go"

                If failedCount > 0 Then
                    msg &= vbCrLf & $"⚠️ Échecs : {failedCount}"
                End If

                msg &= vbCrLf & vbCrLf & $"📁 Le dossier a été conservé pour les prochains téléchargements."

                MessageBox.Show(msg, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Erreur lors de la suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===========================
    ' Bouton Annuler
    ' ===========================
    Private Sub BtnCancelMedia_Click(sender As Object, e As EventArgs)
        If cancelSource IsNot Nothing AndAlso Not cancelSource.IsCancellationRequested Then
            cancelSource.Cancel()
            LogMedia("⚠️ Annulation en cours...")
            btnCancelMedia.Enabled = False
        End If
    End Sub

    ' ===========================
    ' Résolution du chemin ISO
    ' ===========================
    Private Function ResolveISOPathFromSelection() As String
        Dim version As String = If(cbVersion IsNot Nothing AndAlso cbVersion.SelectedItem IsNot Nothing, cbVersion.SelectedItem.ToString(), "Windows 11")
        Dim arch As String = If(cbArch IsNot Nothing AndAlso cbArch.SelectedItem IsNot Nothing, cbArch.SelectedItem.ToString(), "x64 (64 bits)")

        Dim archSuffix As String = If(arch.Contains("64"), "x64", "x86")
        Dim verSuffix As String = If(version.Contains("11"), "Windows_11", "Windows_10")
        Dim fileName As String = $"{verSuffix}_{archSuffix}.iso"
        Dim full As String = Path.Combine(ISO_FOLDER, fileName)

        Return full
    End Function

    ' ===========================
    ' Formatage USB (avec support annulation)
    ' ===========================
    Private Sub FormatUSBAndLabel(driveLetter As String, labelName As String, token As CancellationToken)
        Try
            token.ThrowIfCancellationRequested()

            Dim letterOnly As String = driveLetter.Replace(":", "").Replace("\", "")
            Dim cmd As String = $"-NoProfile -Command ""Format-Volume -DriveLetter {letterOnly} -FileSystem NTFS -NewFileSystemLabel '{labelName}' -Confirm:$false -Force"""

            Dim psi As New ProcessStartInfo("powershell.exe", cmd) With {
                .CreateNoWindow = True,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True
            }

            Using p As Process = Process.Start(psi)
                While Not p.HasExited
                    token.ThrowIfCancellationRequested()
                    Threading.Thread.Sleep(100)
                End While

                Dim output As String = p.StandardOutput.ReadToEnd()
                Dim err As String = p.StandardError.ReadToEnd()

                If Not String.IsNullOrEmpty(output) Then
                    LogMedia($"[PowerShell] {output}")
                End If
                If Not String.IsNullOrEmpty(err) Then
                    LogMedia($"[Erreur PS] {err}")
                End If
            End Using

        Catch opEx As OperationCanceledException
            LogMedia("⚠️ Formatage annulé.")
            Throw
        Catch ex As Exception
            LogMedia($"❌ Erreur formatage clé USB : {ex.Message}")
            Throw
        End Try
    End Sub

    ' ===========================
    ' Montage / Démontage ISO
    ' ===========================
    Private Function MountISO_GetDriveLetter(isoPath As String) As String
        Try
            Dim cmd As String = $"-NoProfile -Command ""$v = Mount-DiskImage -ImagePath '{isoPath}' -PassThru; Start-Sleep -Milliseconds 800; ($v | Get-Volume).DriveLetter"""
            Dim psi As New ProcessStartInfo("powershell.exe", cmd) With {
                .RedirectStandardOutput = True,
                .UseShellExecute = False,
                .CreateNoWindow = True
            }
            Using p As Process = Process.Start(psi)
                Dim out As String = p.StandardOutput.ReadToEnd()
                p.WaitForExit()
                out = out.Trim()
                If String.IsNullOrEmpty(out) Then Return ""
                Return out & ":\"
            End Using
        Catch ex As Exception
            LogMedia("❌ Erreur montage ISO : " & ex.Message)
            Return ""
        End Try
    End Function

    Private Sub DismountISO(isoPath As String)
        Try
            Dim cmd As String = $"-NoProfile -Command ""Dismount-DiskImage -ImagePath '{isoPath}'"""
            Dim psi As New ProcessStartInfo("powershell.exe", cmd) With {
                .CreateNoWindow = True,
                .UseShellExecute = False
            }
            Using p As Process = Process.Start(psi)
                p.WaitForExit()
            End Using
        Catch ex As Exception
            LogMedia("⚠️ Erreur au démontage : " & ex.Message)
        End Try
    End Sub

    ' ===========================
    ' Copie des fichiers (avec support annulation)
    ' ===========================
    Private Sub CopyFilesFromMountedISO(mountedDrive As String, targetDrive As String, progress As ProgressBar, token As CancellationToken, ByRef createdPaths As List(Of String))
        Try
            token.ThrowIfCancellationRequested()

            Dim files = Directory.GetFiles(mountedDrive, "*", SearchOption.AllDirectories)
            Dim total = If(files.Length = 0, 1, files.Length)
            Dim count = 0

            For Each src In files
                token.ThrowIfCancellationRequested()

                Dim rel = src.Substring(mountedDrive.Length).TrimStart("\"c)
                Dim dest = Path.Combine(targetDrive, rel)
                Dim destDir = Path.GetDirectoryName(dest)
                If Not Directory.Exists(destDir) Then
                    Directory.CreateDirectory(destDir)
                    createdPaths.Add(destDir)
                End If

                File.Copy(src, dest, True)
                createdPaths.Add(dest)

                count += 1
                Dim pct = CInt((count / total) * 100)
                If progress IsNot Nothing Then
                    If progress.InvokeRequired Then
                        progress.Invoke(Sub()
                                            progress.Value = pct
                                            Application.DoEvents()
                                        End Sub)
                    Else
                        progress.Value = pct
                        Application.DoEvents()
                    End If
                End If
                LogMedia($"📄 Copie : {rel} ({pct}%)")
            Next

        Catch op As OperationCanceledException
            LogMedia("⚠️ Copie de fichiers annulée.")

        Catch ex As Exception
            LogMedia("⚠️ Erreur pendant la copie : " & ex.Message)
            Throw
        End Try
    End Sub

    ' ===========================
    ' Nettoyage (avec gestion erreurs d'accès)
    ' ===========================
    Private Sub CleanupCreatedPaths(createdPaths As List(Of String))
        If createdPaths Is Nothing OrElse createdPaths.Count = 0 Then Return
        Try
            Dim uniq = createdPaths.Distinct().ToList()
            Dim deletedCount As Integer = 0
            Dim failedCount As Integer = 0

            For Each p In uniq
                Try
                    If File.Exists(p) Then
                        Try
                            File.SetAttributes(p, FileAttributes.Normal)
                        Catch
                        End Try
                        File.Delete(p)
                        deletedCount += 1
                    End If
                Catch ex As Exception
                    LogMedia($"⚠️ Impossible de supprimer : {Path.GetFileName(p)}")
                    failedCount += 1
                End Try
            Next

            Dim dirs = uniq.Where(Function(x) Directory.Exists(x)).OrderByDescending(Function(s) s.Length).ToList()
            For Each d In dirs
                Try
                    Dim dirInfo As New DirectoryInfo(d)
                    dirInfo.Attributes = FileAttributes.Normal
                    Directory.Delete(d, True)
                Catch
                End Try
            Next

            If deletedCount > 0 Then
                LogMedia($"✅ {deletedCount} fichier(s) nettoyé(s).")
            End If
            If failedCount > 0 Then
                LogMedia($"⚠️ {failedCount} fichier(s) protégés ignorés.")
            End If

        Catch ex As Exception
            LogMedia("⚠️ Erreur cleanup : " & ex.Message)
        End Try
    End Sub

    ' ===========================
    ' BOUTON: Créer clé USB
    ' ===========================
    Private Async Sub BtnCreateUSB_Click(sender As Object, e As EventArgs)
        Dim selected = GetSelectedUSB()
        If String.IsNullOrEmpty(selected) Then
            MessageBox.Show("Veuillez sélectionner une clé USB avant de continuer.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim targetDrive As String = selected
        If Not targetDrive.EndsWith(":\") AndAlso targetDrive.Length = 2 Then targetDrive &= "\"

        Dim isoPath As String = ResolveISOPathFromSelection()
        If Not File.Exists(isoPath) Then
            MessageBox.Show("ISO introuvable : " & isoPath, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim volumeLabel As String = If(cbVersion.SelectedItem IsNot Nothing AndAlso cbVersion.SelectedItem.ToString().Contains("11"), "WIN_11INSTAL", "WIN_10INSTAL")

        cancelSource = New CancellationTokenSource()
        Dim token = cancelSource.Token

        SetMediaUIEnabled(False)
        progressMedia.Style = ProgressBarStyle.Continuous
        progressMedia.Value = 0

        LogMedia($"🔹 Début création clé USB sur {targetDrive}")
        Dim createdPaths As New List(Of String)()
        Dim needCleanup As Boolean = False
        Dim mounted As String = ""
        Dim wasCancelled As Boolean = False

        Try
            LogMedia("🧹 Formatage de la clé USB...")
            Await Task.Run(Sub() FormatUSBAndLabel(targetDrive, volumeLabel, token), token)

            token.ThrowIfCancellationRequested()
            LogMedia("✅ Format terminé.")

            LogMedia("📀 Montage de l'ISO...")
            mounted = Await Task.Run(Function()
                                         token.ThrowIfCancellationRequested()
                                         Return MountISO_GetDriveLetter(isoPath)
                                     End Function, token)

            token.ThrowIfCancellationRequested()

            If String.IsNullOrEmpty(mounted) Then
                Throw New Exception("Impossible de monter l'ISO.")
            End If
            LogMedia($"✅ ISO monté sur {mounted}")

            LogMedia("📂 Copie des fichiers (cela peut prendre du temps)...")
            token.ThrowIfCancellationRequested()
            Await Task.Run(Sub() CopyFilesFromMountedISO(mounted, targetDrive, progressMedia, token, createdPaths), token)

            token.ThrowIfCancellationRequested()

            LogMedia("✅ Copie terminée.")
            LogMedia("✅ Clé USB bootable créée avec succès !")

        Catch op As OperationCanceledException
            LogMedia("⚠️ Opération annulée par l'utilisateur !")
            wasCancelled = True
            needCleanup = True

        Catch ex As Exception
            LogMedia("❌ Erreur : " & ex.Message)
            needCleanup = True

        Finally
            If Not String.IsNullOrEmpty(mounted) Then
                Try
                    LogMedia("💿 Démontage de l'ISO...")
                    DismountISO(isoPath)
                    LogMedia("✅ ISO démontée.")
                Catch ex As Exception
                    LogMedia("⚠️ Erreur démontage : " & ex.Message)
                End Try
            End If

            SetMediaUIEnabled(True)
            progressMedia.Value = 0
            progressMedia.Style = ProgressBarStyle.Blocks
            cancelSource = Nothing
            Application.DoEvents()
        End Try

        If needCleanup AndAlso createdPaths.Count > 0 Then
            LogMedia("🧹 Nettoyage de la clé USB en cours...")
            Try
                Await Task.Run(Sub() CleanupCreatedPaths(createdPaths))
                LogMedia("✅ Nettoyage terminé.")
            Catch cleanEx As Exception
                LogMedia("⚠️ Erreur nettoyage : " & cleanEx.Message)
            End Try
        End If

        If wasCancelled Then
            MessageBox.Show("La création de la clé USB a été annulée et les fichiers ont été nettoyés.",
                          "Annulation", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ===========================
    ' BOUTON: Télécharger ISO
    ' ===========================
    Private Async Sub BtnDownloadISO_Click(sender As Object, e As EventArgs)
        txtMediaLogInfo.Text = ""
        If downloadInProgress Then
            MessageBox.Show("Un téléchargement est déjà en cours.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        downloadInProgress = True
        cancelSource = New CancellationTokenSource()
        Dim token = cancelSource.Token

        Dim version As String = If(cbVersion IsNot Nothing AndAlso cbVersion.SelectedItem IsNot Nothing, cbVersion.SelectedItem.ToString(), "Windows 11")
        Dim arch As String = If(cbArch IsNot Nothing AndAlso cbArch.SelectedItem IsNot Nothing, cbArch.SelectedItem.ToString(), "x64 (64 bits)")

        Dim canonicalName = CanonicalISOName(version, arch)
        Dim savePath = Path.Combine(ISO_FOLDER, canonicalName)

        ' URLs des ISO
        Dim isoUrl As String = ""
        If version.Contains("11") Then
            isoUrl = "https://telecharger.techabeille.fr/ISO/Win11/Win11_24H2_French_x64.iso"
        Else
            If arch.Contains("64") Then
                isoUrl = "https://telecharger.techabeille.fr/ISO/Win10/Win10_22H2_French_x64v1.iso"
            Else
                isoUrl = "https://telecharger.techabeille.fr/ISO/Win10/Win10_22H2_French_x32v1.iso"
            End If
        End If

        SetMediaUIEnabled(False)

        LogMedia($"⬇️ Téléchargement de {canonicalName}")
        progressMedia.Value = 0
        progressMedia.Style = ProgressBarStyle.Continuous

        Dim success As Boolean = False
        Dim wasCancelled As Boolean = False
        Dim webClientRef As WebClient = Nothing
        Dim needHttpFallback As Boolean = False
        Dim cancelHandler As EventHandler = Nothing

        Try
            webClientRef = New WebClient()
            webClientRef.CachePolicy = New System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore)

            cancelHandler = Sub(s2, ev2)
                                Try
                                    If webClientRef IsNot Nothing AndAlso webClientRef.IsBusy Then
                                        webClientRef.CancelAsync()
                                        LogMedia("⚠️ Annulation du téléchargement...")
                                    End If
                                Catch
                                End Try
                            End Sub
            AddHandler btnCancelMedia.Click, cancelHandler

            AddHandler webClientRef.DownloadProgressChanged, Sub(s, ev)
                                                                 Try
                                                                     If token.IsCancellationRequested Then
                                                                         If webClientRef IsNot Nothing AndAlso webClientRef.IsBusy Then webClientRef.CancelAsync()
                                                                         Return
                                                                     End If
                                                                     If progressMedia.InvokeRequired Then
                                                                         progressMedia.Invoke(Sub() progressMedia.Value = ev.ProgressPercentage)
                                                                     Else
                                                                         progressMedia.Value = ev.ProgressPercentage
                                                                     End If
                                                                 Catch
                                                                 End Try
                                                             End Sub

            Try
                Await webClientRef.DownloadFileTaskAsync(New Uri(isoUrl), savePath)
                LogMedia("✅ Téléchargement terminé : " & canonicalName)
                success = True
            Catch wex As WebException
                If wex.Status = WebExceptionStatus.RequestCanceled Then
                    LogMedia("⚠️ Téléchargement annulé.")
                    wasCancelled = True
                    Try
                        If File.Exists(savePath) Then File.Delete(savePath)
                        LogMedia("🧹 Fichier partiel supprimé.")
                    Catch
                    End Try
                Else
                    LogMedia("⚠️ WebClient échoué -> HttpClient")
                    needHttpFallback = True
                End If
            End Try

        Catch ex As Exception
            LogMedia("❌ Erreur : " & ex.Message)
            needHttpFallback = True
        Finally
            Try
                If cancelHandler IsNot Nothing Then RemoveHandler btnCancelMedia.Click, cancelHandler
            Catch
            End Try
            Try
                If webClientRef IsNot Nothing Then
                    webClientRef.Dispose()
                    webClientRef = Nothing
                End If
            Catch
            End Try
        End Try

        If Not success AndAlso needHttpFallback AndAlso Not wasCancelled Then
            Try
                Await DownloadWithHttpClientAsync(isoUrl, savePath, token)
                success = True
            Catch oce As OperationCanceledException
                LogMedia("⚠️ Téléchargement annulé (HttpClient).")
                wasCancelled = True
                Try
                    If File.Exists(savePath) Then File.Delete(savePath)
                    LogMedia("🧹 Fichier partiel supprimé.")
                Catch
                End Try
            Catch ex2 As Exception
                LogMedia("❌ HttpClient échoué : " & ex2.Message)
            End Try
        End If

        SetMediaUIEnabled(True)
        progressMedia.Value = 0
        progressMedia.Style = ProgressBarStyle.Blocks
        Application.DoEvents()

        cancelSource = Nothing
        downloadInProgress = False

        If wasCancelled Then
            MessageBox.Show("Le téléchargement a été annulé et le fichier partiel a été supprimé.", "Annulation", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ===========================
    ' Téléchargement avec HttpClient (OPTIMISÉ)
    ' ===========================
    Private Async Function DownloadWithHttpClientAsync(isoUrl As String, savePath As String, token As CancellationToken) As Task
        Using http As New HttpClient()
            http.Timeout = TimeSpan.FromHours(3)
            http.DefaultRequestHeaders.ConnectionClose = False

            Using resp = Await http.GetAsync(isoUrl, HttpCompletionOption.ResponseHeadersRead, token)
                resp.EnsureSuccessStatusCode()

                Dim totalBytes As Long = If(resp.Content.Headers.ContentLength.HasValue, resp.Content.Headers.ContentLength.Value, -1)

                Using contentStream = Await resp.Content.ReadAsStreamAsync()
                    Using fs As New FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None, 1048576, True)
                        Dim buffer(1048575) As Byte
                        Dim totalRead As Long = 0
                        Dim bytesRead As Integer
                        Dim lastUpdate As Integer = 0

                        Do
                            bytesRead = Await contentStream.ReadAsync(buffer, 0, buffer.Length, token)
                            If bytesRead = 0 Then Exit Do

                            Await fs.WriteAsync(buffer, 0, bytesRead, token)
                            totalRead += bytesRead

                            If totalBytes > 0 Then
                                Dim percent = CInt((totalRead * 100) / totalBytes)
                                If percent > lastUpdate Then
                                    lastUpdate = percent
                                    If progressMedia.InvokeRequired Then
                                        progressMedia.Invoke(Sub() progressMedia.Value = Math.Min(100, percent))
                                    Else
                                        progressMedia.Value = Math.Min(100, percent)
                                    End If
                                End If
                            End If
                        Loop
                    End Using
                End Using
            End Using
        End Using

        LogMedia("✅ Téléchargement terminé (HttpClient)")
    End Function

    ' ===========================
    ' BOUTON: Installer Setup (avec Bypass TPM)
    ' ===========================
    Private Async Sub BtnInstallSetup_Click(sender As Object, e As EventArgs)
        Dim isoPath As String = ResolveISOPathFromSelection()
        Dim selectedVersion As String = If(cbVersion.SelectedItem IsNot Nothing, cbVersion.SelectedItem.ToString(), "Windows 11")
        Dim isBypass As Boolean = selectedVersion.Contains("Bypass")

        If Not File.Exists(isoPath) Then
            MessageBox.Show("Aucun ISO trouvé pour l'installation : " & isoPath, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        SetMediaUIEnabled(False)
        cancelSource = New CancellationTokenSource()
        Dim token = cancelSource.Token

        Try
            LogMedia("📀 Montage de l'ISO pour installation...")
            Dim mounted As String = Await Task.Run(Function() MountISO_GetDriveLetter(isoPath))
            If String.IsNullOrEmpty(mounted) Then Throw New Exception("Impossible de monter l'ISO.")
            LogMedia($"✅ ISO monté sur {mounted}.")

            If isBypass Then
                ' === MODE BYPASS TPM 2.0 ===
                LogMedia("🔓 Mode Bypass TPM 2.0 activé...")
                LogMedia("📝 Création du script PowerShell de contournement...")

                ' Créer le script PowerShell de bypass
                Dim scriptPath As String = Path.Combine(Path.GetTempPath(), "bypass_tpm.ps1")
                Dim scriptContent As String = "# Bypass TPM 2.0 pour Windows 11" & vbCrLf &
                    "New-Item -Path 'HKLM:\SYSTEM\Setup\LabConfig' -Force | Out-Null" & vbCrLf &
                    "Set-ItemProperty -Path 'HKLM:\SYSTEM\Setup\LabConfig' -Name 'BypassTPMCheck' -Value 1 -Type DWord -Force" & vbCrLf &
                    "Set-ItemProperty -Path 'HKLM:\SYSTEM\Setup\LabConfig' -Name 'BypassSecureBootCheck' -Value 1 -Type DWord -Force" & vbCrLf &
                    "Set-ItemProperty -Path 'HKLM:\SYSTEM\Setup\LabConfig' -Name 'BypassRAMCheck' -Value 1 -Type DWord -Force" & vbCrLf &
                    "Set-ItemProperty -Path 'HKLM:\SYSTEM\Setup\LabConfig' -Name 'BypassStorageCheck' -Value 1 -Type DWord -Force" & vbCrLf &
                    "Write-Host 'Bypass TPM 2.0 applique avec succes !' -ForegroundColor Green" & vbCrLf &
                    "Start-Sleep -Seconds 2" & vbCrLf &
                    "# Lancer Setup" & vbCrLf &
                    "Start-Process -FilePath '" & Path.Combine(mounted, "setup.exe") & "' -Verb RunAs"

                File.WriteAllText(scriptPath, scriptContent, Encoding.UTF8)
                LogMedia("✅ Script créé.")

                ' Lancer le script PowerShell en administrateur
                Try
                    Dim psi As New ProcessStartInfo() With {
                        .FileName = "powershell.exe",
                        .Arguments = $"-ExecutionPolicy Bypass -NoProfile -File ""{scriptPath}""",
                        .Verb = "runas",
                        .UseShellExecute = True
                    }
                    Process.Start(psi)
                    LogMedia("✅ Script de bypass lancé en administrateur.")
                    LogMedia("✅ Setup va démarrer avec contournement TPM 2.0...")
                Catch ex As Exception
                    LogMedia("❌ Erreur lors du lancement du script : " & ex.Message)
                End Try

            Else
                ' === MODE NORMAL ===
                LogMedia("Lancement de setup.exe...")
                Try
                    Process.Start(Path.Combine(mounted, "setup.exe"))
                    LogMedia("✅ Setup lancé.")
                Catch ex As Exception
                    LogMedia("❌ Impossible de lancer setup.exe : " & ex.Message)
                End Try
            End If

            Await Task.Delay(2000)
        Catch ex As Exception
            LogMedia("❌ Erreur installation : " & ex.Message)
        Finally
            Try
                DismountISO(isoPath)
                LogMedia("✅ ISO démontée.")
            Catch
            End Try

            ' === UNLOCK UI (TOUJOURS exécuté) ===
            SetMediaUIEnabled(True)
            cancelSource = Nothing

            ' Force le rafraîchissement de l'interface
            Application.DoEvents()
        End Try
    End Sub

#End Region
#End Region


#Region "Activation Windows"
    Private Sub InitTabMain()
        ' === Création de l’onglet Activation Windows ===
        Dim tabActivation As New TabPage("Activation de Windows")

        ' Ajout et déplacement en 5e position (index 3 car base 0)
        tabMain.TabPages.Add(tabActivation)
        tabMain.TabPages.Remove(tabActivation)
        tabMain.TabPages.Insert(3, tabActivation)

        ' Initialisation du contenu
        InitActivationTab(tabActivation)
    End Sub

    Private Sub InitActivationTab(tab As TabPage)
        ' === Label titre ===
        Dim lblInfo As New Label With {
        .Text = "Outils d’activation et de maintenance de Windows",
        .Width = 380,
        .Height = 22,
        .Top = 8,
        .Left = (421 - 380) \ 2,
        .TextAlign = ContentAlignment.MiddleCenter,
        .ForeColor = Color.Blue
    }
        tab.Controls.Add(lblInfo)

        ' === Zone de logs ===
        Dim txtActivationLog As New RichTextBox With {
        .Name = "txtActivationLog",
        .Text = "--------------------     En attente    --------------------",
        .Width = 380,
        .Height = 90,
        .Top = 230,
        .Left = (421 - 380) \ 2,
        .ReadOnly = True,
        .ScrollBars = RichTextBoxScrollBars.Vertical,
        .Font = New Font("Consolas", 8.5),
        .ForeColor = Color.Black
    }
        tab.Controls.Add(txtActivationLog)

        ' === Paramètres communs ===
        Dim btnWidth As Integer = 360
        Dim btnHeight As Integer = 32
        Dim leftPos As Integer = (421 - btnWidth) \ 2
        Dim currentTop As Integer = lblInfo.Bottom + 10

        ' === Boutons ===
        Dim btnCheck As New Button With {.Text = "🔍 Vérifier l’état d’activation", .Width = btnWidth, .Height = btnHeight, .Top = currentTop, .Left = leftPos}
        AddHandler btnCheck.Click, Sub() CheckActivationState(txtActivationLog)
        tab.Controls.Add(btnCheck)
        currentTop += btnHeight + 6

        Dim btnEnterKey As New Button With {.Text = "🔑 Entrer une clé produit", .Width = btnWidth, .Height = btnHeight, .Top = currentTop, .Left = leftPos}
        AddHandler btnEnterKey.Click, Sub() EnterProductKey(txtActivationLog)
        tab.Controls.Add(btnEnterKey)
        currentTop += btnHeight + 6

        Dim btnActivate As New Button With {.Text = "🚀 Activer Windows (slmgr /ato)", .Width = btnWidth, .Height = btnHeight, .Top = currentTop, .Left = leftPos, .ForeColor = Color.Green}
        AddHandler btnActivate.Click, Sub() ActivateWindows(txtActivationLog)
        tab.Controls.Add(btnActivate)
        currentTop += btnHeight + 6

        Dim btnRearm As New Button With {.Text = "♻️ Réinitialiser l’activation (slmgr /rearm)", .Width = btnWidth, .Height = btnHeight, .Top = currentTop, .Left = leftPos}
        AddHandler btnRearm.Click, Sub() RunSlmgrRearm(txtActivationLog)
        tab.Controls.Add(btnRearm)
        currentTop += btnHeight + 6

        Dim btnHide As New Button With {.Text = "🚫 Masquer 'Activer Windows'", .Width = btnWidth, .Height = btnHeight, .Top = currentTop, .Left = leftPos}
        AddHandler btnHide.Click, Sub() HideActivationWatermark(txtActivationLog)
        tab.Controls.Add(btnHide)
        currentTop += btnHeight + 6

        Dim btnShow As New Button With {.Text = "👁️ Réactiver 'Activer Windows'", .Width = btnWidth, .Height = btnHeight, .Top = currentTop, .Left = leftPos}
        AddHandler btnShow.Click, Sub() ShowActivationWatermark(txtActivationLog)
        tab.Controls.Add(btnShow)
    End Sub

    ' === Vérifier l’état d’activation ===
    Private Sub CheckActivationState(txtLog As RichTextBox)
        Try
            txtLog.Clear()
            txtLog.AppendText("🔍 Vérification de l’état d’activation..." & Environment.NewLine & Environment.NewLine)

            Dim query As New ManagementObjectSearcher("SELECT * FROM SoftwareLicensingProduct WHERE PartialProductKey IS NOT NULL")
            Dim found As Boolean = False

            For Each obj As ManagementObject In query.Get()
                Dim name As String = obj("Name")?.ToString()
                Dim desc As String = obj("Description")?.ToString()
                Dim partialKey As String = obj("PartialProductKey")?.ToString()
                Dim licenseStatus As Integer = Convert.ToInt32(obj("LicenseStatus"))

                If licenseStatus = 1 Then
                    found = True
                    txtLog.AppendText("✅ Windows est activé !" & Environment.NewLine)
                    txtLog.AppendText($"🪪 Nom du produit : {name}" & Environment.NewLine)
                    txtLog.AppendText($"🔑 Clé partielle : {partialKey}" & Environment.NewLine)
                    txtLog.AppendText($"📦 Type de licence : {GetLicenseType(desc)}" & Environment.NewLine)

                    ' 🔓 Récupérer la clé complète
                    Dim fullKey As String = GetWindowsProductKey()
                    If Not String.IsNullOrEmpty(fullKey) Then
                        txtLog.AppendText(Environment.NewLine & "🔐 Clé complète : " & fullKey & Environment.NewLine)
                    Else
                        txtLog.AppendText(Environment.NewLine & "⚠️ Impossible de récupérer la clé complète." & Environment.NewLine)
                    End If

                    Exit For
                End If
            Next

            If Not found Then
                txtLog.AppendText("❌ Windows n’est pas activé." & Environment.NewLine)
            End If

        Catch ex As Exception
            txtLog.AppendText("⚠️ Erreur lors de la vérification : " & ex.Message & Environment.NewLine)
        End Try
    End Sub

    Private Function GetLicenseType(description As String) As String
        If description Is Nothing Then Return "Inconnu"
        Dim d = description.ToLower()
        If d.Contains("retail") Then Return "Retail"
        If d.Contains("oem") Then Return "OEM"
        If d.Contains("volume") Then Return "Volume"
        Return "Inconnu"
    End Function

    Private Sub EnterProductKey(rtb As RichTextBox)
        Dim key As String = InputBox("Entrez votre clé produit Windows :", "Clé produit")
        If String.IsNullOrWhiteSpace(key) Then
            rtb.AppendText("⚠️ Aucune clé saisie." & Environment.NewLine)
            Return
        End If
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c slmgr /ipk " & key) With {.UseShellExecute = True, .Verb = "runas"}
            Process.Start(psi)
            rtb.AppendText("✅ Clé installée avec succès." & Environment.NewLine)
        Catch ex As Exception
            rtb.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine)
        End Try
    End Sub

    Private Sub ActivateWindows(rtb As RichTextBox)
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c slmgr /ato") With {.UseShellExecute = True, .Verb = "runas"}
            Process.Start(psi)
            rtb.AppendText("🚀 Tentative d’activation..." & Environment.NewLine)
        Catch ex As Exception
            rtb.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine)
        End Try
    End Sub

    Private Sub RunSlmgrRearm(rtb As RichTextBox)
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c slmgr /rearm") With {.UseShellExecute = True, .Verb = "runas"}
            Process.Start(psi)
            rtb.AppendText("♻️ Réinitialisation effectuée. Redémarrage requis." & Environment.NewLine)
        Catch ex As Exception
            rtb.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine)
        End Try
    End Sub

    Private Sub HideActivationWatermark(rtb As RichTextBox)
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c reg add HKCU\Control Panel\Desktop /v PaintDesktopVersion /t REG_DWORD /d 0 /f") With {.UseShellExecute = True, .Verb = "runas"}
            Process.Start(psi)
            rtb.AppendText("🚫 Watermark masqué." & Environment.NewLine)
        Catch ex As Exception
            rtb.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine)
        End Try
    End Sub

    Private Sub ShowActivationWatermark(rtb As RichTextBox)
        Try
            Dim psi As New ProcessStartInfo("cmd.exe", "/c reg add HKCU\Control Panel\Desktop /v PaintDesktopVersion /t REG_DWORD /d 1 /f") With {.UseShellExecute = True, .Verb = "runas"}
            Process.Start(psi)
            rtb.AppendText("👁️ Watermark réactivé." & Environment.NewLine)
        Catch ex As Exception
            rtb.AppendText("❌ Erreur : " & ex.Message & Environment.NewLine)
        End Try
    End Sub
    ' === Récupère la clé produit complète depuis le registre ===
    Private Function GetWindowsProductKey() As String
        Try
            ' --- 1️⃣ Tentative depuis le registre ---
            Using regKey As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\SoftwareProtectionPlatform")
                If regKey IsNot Nothing Then
                    Dim digitalProductId As Byte() = TryCast(regKey.GetValue("BackupProductKeyDefault"), Byte())
                    If digitalProductId IsNot Nothing Then
                        Dim decodedKey As String = DecodeProductKey(digitalProductId)
                        If Not String.IsNullOrEmpty(decodedKey) Then
                            Return decodedKey
                        End If
                    End If
                End If
            End Using

            ' --- 2️⃣ Tentative via BIOS / UEFI ---
            Dim searcher As New ManagementObjectSearcher("root\WMI", "SELECT OA3xOriginalProductKey FROM SoftwareLicensingTable")
            For Each obj As ManagementObject In searcher.Get()
                Dim biosKey As String = TryCast(obj("OA3xOriginalProductKey"), String)
                If Not String.IsNullOrEmpty(biosKey) Then
                    Return biosKey
                End If
            Next

        Catch ex As Exception
            ' Ignorer les erreurs, renverra une valeur vide
        End Try

        ' --- 3️⃣ Si rien du tout ---
        Return ""
    End Function

    ' === Décode la clé produit à partir du registre ===
    Private Function DecodeProductKey(digitalProductId As Byte()) As String
        Const keyStartIndex As Integer = 52
        Const keyEndIndex As Integer = keyStartIndex + 15
        Const chars As String = "BCDFGHJKMPQRTVWXY2346789"
        Dim decodedKey(24) As Char
        Dim hexPid(14) As Byte

        For i As Integer = 0 To 14
            hexPid(i) = digitalProductId(keyStartIndex + i)
        Next

        For i As Integer = 24 To 0 Step -1
            Dim current As Integer = 0
            For j As Integer = 14 To 0 Step -1
                current = current * 256 + hexPid(j)
                hexPid(j) = CByte(Math.Truncate(current / 24))
                current = current Mod 24
            Next
            decodedKey(i) = chars(current)
        Next

        Dim key As String = ""
        For i As Integer = 0 To 24
            key &= decodedKey(i)
            If (i + 1) Mod 5 = 0 AndAlso i <> 24 Then key &= "-"
        Next

        Return key
    End Function

#End Region

#Region "Température du PC"

    ' === Déclarations globales ===
    Private txtTempLog As RichTextBox
    Private progressCPU As ProgressBar
    Private progressMB As ProgressBar
    Private progressGPU As ProgressBar
    Private btnAuto As Button
    Private autoActive As Boolean = False



    Private Sub InitTabTemperature()
        ' === Onglet ===
        Dim tabTemp As New TabPage("Température du PC")
        tabMain.TabPages.Insert(3, tabTemp)

        ' === Label titre ===
        Dim lblTitle As New Label With {
            .Text = "Surveillance des températures système",
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .Width = 380,
            .Height = 22,
            .Top = 6,
            .Left = (421 - 380) \ 2,
            .TextAlign = ContentAlignment.MiddleCenter,
            .ForeColor = Color.DarkRed
        }
        tabTemp.Controls.Add(lblTitle)

        ' === Zone de logs ===
        txtTempLog = New RichTextBox With {
            .Name = "txtTempLog",
            .Width = 380,
            .Height = 70, ' réduit pour gagner de la place
            .Top = lblTitle.Bottom + 6,
            .Left = (421 - 380) \ 2,
            .ReadOnly = True,
            .ScrollBars = RichTextBoxScrollBars.Vertical,
            .Font = New Font("Consolas", 9),
            .ForeColor = Color.Black
        }
        tabTemp.Controls.Add(txtTempLog)

        ' === Espacement vertical de base ===
        Dim topBase As Integer = txtTempLog.Bottom + 12

        ' === Label + Progress CPU ===
        Dim lblCPU As New Label With {
            .Text = "🧠 CPU :",
            .AutoSize = True,
            .Top = topBase + 3,
            .Left = 10
        }
        progressCPU = New ProgressBar With {
            .Left = 80,
            .Top = topBase,
            .Width = 320,
            .Height = 18,
            .Maximum = 120
        }
        tabTemp.Controls.Add(lblCPU)
        tabTemp.Controls.Add(progressCPU)

        ' === Label + Progress MB ===
        Dim lblMB As New Label With {
            .Text = "💻 Carte mère :",
            .AutoSize = True,
            .Top = progressCPU.Bottom + 10,
            .Left = 10
        }
        progressMB = New ProgressBar With {
            .Left = 120,
            .Top = progressCPU.Bottom + 7,
            .Width = 280,
            .Height = 18,
            .Maximum = 120
        }
        tabTemp.Controls.Add(lblMB)
        tabTemp.Controls.Add(progressMB)

        ' === Label + Progress GPU ===
        Dim lblGPU As New Label With {
            .Text = "🎮 GPU :",
            .AutoSize = True,
            .Top = progressMB.Bottom + 10,
            .Left = 10
        }
        progressGPU = New ProgressBar With {
            .Left = 80,
            .Top = progressMB.Bottom + 7,
            .Width = 320,
            .Height = 18,
            .Maximum = 120
        }
        tabTemp.Controls.Add(lblGPU)
        tabTemp.Controls.Add(progressGPU)

        ' === Bouton Actualiser ===
        Dim btnRefreshTemp As New Button With {
            .Text = "🔄 Actualiser les températures",
            .Width = 360,
            .Height = 30,
            .Top = progressGPU.Bottom + 12,
            .Left = (421 - 360) \ 2
        }
        AddHandler btnRefreshTemp.Click, Sub() LireTemperatures(tabTemp)
        tabTemp.Controls.Add(btnRefreshTemp)

        ' === Bouton Auto Refresh ===
        btnAuto = New Button With {
            .Text = "🕐 Rafraîchissement auto (5s)",
            .Width = 360,
            .Height = 30,
            .Top = btnRefreshTemp.Bottom + 6,
            .Left = (421 - 360) \ 2
        }
        AddHandler btnAuto.Click, Sub() ToggleAutoRefresh(tabTemp)
        tabTemp.Controls.Add(btnAuto)

        AutoRefreshTemps.Interval = 5000
        LireTemperatures(tabTemp)
    End Sub


    ' === Lecture des températures ===
    Private Sub LireTemperatures(tabTemp As TabPage)
        Try
            txtTempLog.Clear()
            txtTempLog.AppendText("🌡️ Lecture des températures en cours..." & Environment.NewLine & Environment.NewLine)

            Dim computer As New OpenHardwareMonitor.Hardware.Computer With {
            .CPUEnabled = True,
            .GPUEnabled = True,
            .MainboardEnabled = True
        }
            computer.Open()

            Dim cpuTemp As Single? = Nothing
            Dim motherboardTemp As Single? = Nothing
            Dim gpuTemp As Single? = Nothing

            txtTempLog.AppendText("=== 🔧 Capteurs détectés ===" & Environment.NewLine)

            For Each hw In computer.Hardware
                hw.Update()
                txtTempLog.AppendText($"[HARDWARE] {hw.Name} ({hw.HardwareType})" & Environment.NewLine)

                ' --- CPU ---
                If hw.HardwareType = HardwareType.CPU Then
                    For Each sensor In hw.Sensors
                        If sensor.SensorType = SensorType.Temperature AndAlso sensor.Value.HasValue Then
                            ' On prend la température la plus haute trouvée
                            If Not cpuTemp.HasValue OrElse sensor.Value > cpuTemp Then
                                cpuTemp = sensor.Value
                            End If
                        End If
                    Next
                End If

                ' --- Carte mère ---
                If hw.HardwareType = HardwareType.Mainboard Then
                    For Each subHw In hw.SubHardware
                        subHw.Update()
                        For Each sensor In subHw.Sensors
                            If sensor.SensorType = SensorType.Temperature AndAlso sensor.Value.HasValue AndAlso sensor.Value > 0 Then
                                ' On prend la moyenne des valeurs positives cohérentes
                                motherboardTemp = sensor.Value
                                Exit For
                            End If
                        Next
                    Next
                End If

                ' --- GPU ---
                If hw.HardwareType = HardwareType.GpuNvidia Or hw.HardwareType = HardwareType.GpuAti Then
                    For Each sensor In hw.Sensors
                        If sensor.SensorType = SensorType.Temperature AndAlso sensor.Name.ToLower.Contains("core") Then
                            gpuTemp = sensor.Value
                        End If
                    Next
                End If
            Next

            ' === Affichage ===
            txtTempLog.AppendText(Environment.NewLine & "=== 🌡️ Températures ===" & Environment.NewLine)
            txtTempLog.AppendText($"🧠 Processeur : {(If(cpuTemp.HasValue, cpuTemp.Value.ToString("F1") & " °C", "N/A"))}{Environment.NewLine}")
            txtTempLog.AppendText($"💻 Carte mère : {(If(motherboardTemp.HasValue, motherboardTemp.Value.ToString("F1") & " °C", "N/A"))}{Environment.NewLine}")
            txtTempLog.AppendText($"🎮 Carte graphique : {(If(gpuTemp.HasValue, gpuTemp.Value.ToString("F1") & " °C", "N/A"))}{Environment.NewLine}")

            progressCPU.Value = Math.Min(If(cpuTemp.HasValue, CInt(cpuTemp.Value), 0), progressCPU.Maximum)
            progressMB.Value = Math.Min(If(motherboardTemp.HasValue, CInt(motherboardTemp.Value), 0), progressMB.Maximum)
            progressGPU.Value = Math.Min(If(gpuTemp.HasValue, CInt(gpuTemp.Value), 0), progressGPU.Maximum)

            computer.Close()

        Catch ex As Exception
            txtTempLog.AppendText($"❌ Erreur : {ex.Message}" & Environment.NewLine)
        End Try
    End Sub

    ' === Activation / désactivation auto refresh ===
    Private Sub ToggleAutoRefresh(tabTemp As TabPage)
        autoActive = Not autoActive
        If autoActive Then
            btnAuto.Text = "🛑 Arrêter le rafraîchissement auto"
            AutoRefreshTemps.Start()
            txtTempLog.AppendText(Environment.NewLine & "🔁 Rafraîchissement automatique activé (5s)" & Environment.NewLine)
        Else
            btnAuto.Text = "🕐 Rafraîchissement auto (5s)"
            AutoRefreshTemps.Stop()
            txtTempLog.AppendText(Environment.NewLine & "⏹️ Rafraîchissement automatique arrêté." & Environment.NewLine)
        End If
    End Sub

    ' === Timer Tick ===
    Private Sub AutoRefreshTemps_Tick(sender As Object, e As EventArgs) Handles AutoRefreshTemps.Tick
        LireTemperatures(tabMain.TabPages(3))
    End Sub

#End Region

#Region "Destructeur de fichiers"
    Private Sub InitTabDestructeur()
        ' === Onglet Destructeur de fichiers ===
        Dim tabDestructeur As New TabPage("Destructeur de fichiers")
        tabMain.TabPages.Insert(12, tabDestructeur)

        ' === Label titre ===
        Dim lblTitleLocal As New Label With {
        .Text = "🧨 Destruction sécurisée de fichiers",
        .Font = New Font("Segoe UI", 10, FontStyle.Bold),
        .Width = 400,
        .Height = 25,
        .Top = 8,
        .Left = (421 - 400) \ 2,
        .TextAlign = ContentAlignment.MiddleCenter,
        .ForeColor = Color.DarkRed
    }
        tabDestructeur.Controls.Add(lblTitleLocal)

        ' === Label + TextBox fichiers à détruire ===
        Dim lblFile As New Label With {
        .Text = "Fichier(s) à détruire :",
        .AutoSize = True,
        .Top = lblTitleLocal.Bottom + 10,
        .Left = 10
    }
        tabDestructeur.Controls.Add(lblFile)

        Dim txtFichiersDetruire As New TextBox With {
        .Left = 10,
        .Top = lblFile.Bottom + 3,
        .Width = 315,
        .Height = 60,
        .Multiline = True,
        .ScrollBars = ScrollBars.Vertical,
        .ReadOnly = True
    }
        tabDestructeur.Controls.Add(txtFichiersDetruire)

        ' === Bouton Parcourir ===
        Dim btnParcourir As New Button With {
        .Text = "Parcourir...",
        .Left = txtFichiersDetruire.Right + 5,
        .Top = txtFichiersDetruire.Top,
        .Width = 75,
        .Height = 28
    }
        AddHandler btnParcourir.Click, Sub()
                                           Using ofd As New OpenFileDialog With {
                                           .Multiselect = True,
                                           .Title = "Sélectionner un ou plusieurs fichiers à détruire"
                                       }
                                               If ofd.ShowDialog() = DialogResult.OK Then
                                                   txtFichiersDetruire.Text = String.Join(Environment.NewLine, ofd.FileNames)
                                               End If
                                           End Using
                                       End Sub
        tabDestructeur.Controls.Add(btnParcourir)

        ' === Bouton Supprimer fichier sélectionné ===
        Dim btnSupprimerFichier As New Button With {
        .Text = "🗑️ Supprimer fichier sélectionné",
        .Left = txtFichiersDetruire.Left,
        .Top = txtFichiersDetruire.Bottom + 5,
        .Width = 380,
        .Height = 28
    }
        AddHandler btnSupprimerFichier.Click, Sub()
                                                  If txtFichiersDetruire.SelectionLength > 0 Then
                                                      Dim lignes As List(Of String) = txtFichiersDetruire.Text.Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries).ToList()
                                                      Dim ligneSel As String = txtFichiersDetruire.SelectedText.Trim()
                                                      lignes.RemoveAll(Function(l) l = ligneSel)
                                                      txtFichiersDetruire.Text = String.Join(Environment.NewLine, lignes)
                                                  End If
                                              End Sub
        tabDestructeur.Controls.Add(btnSupprimerFichier)

        ' === Label méthode ===
        Dim lblMethod As New Label With {
        .Text = "Méthode de destruction :",
        .AutoSize = True,
        .Top = btnSupprimerFichier.Bottom + 8,
        .Left = 10
    }
        tabDestructeur.Controls.Add(lblMethod)

        Dim cmbMethod As New ComboBox With {
        .Left = 160,
        .Top = lblMethod.Top - 3,
        .Width = 230,
        .DropDownStyle = ComboBoxStyle.DropDownList
    }
        cmbMethod.Items.AddRange(New String() {
        "Simple (1 passage)",
        "Avancé (3 passages)",
        "Complexe (7 passages)",
        "Très complexe (35 passages)"
    })
        cmbMethod.SelectedIndex = 0
        tabDestructeur.Controls.Add(cmbMethod)

        ' === Zone de logs ===
        Dim txtLogDestructeur As New RichTextBox With {
        .Width = 380,
        .Height = 80,
        .Top = cmbMethod.Bottom + 8,
        .Left = (421 - 380) \ 2,
        .ReadOnly = True,
        .Font = New Font("Consolas", 9),
        .ScrollBars = RichTextBoxScrollBars.Vertical
    }
        tabDestructeur.Controls.Add(txtLogDestructeur)

        ' === ProgressBar ===
        Dim progressDestruction As New ProgressBar With {
        .Width = 380,
        .Height = 20,
        .Top = txtLogDestructeur.Bottom + 5,
        .Left = (421 - 380) \ 2
    }
        tabDestructeur.Controls.Add(progressDestruction)

        ' === Bouton Détruire ===
        Dim btnDetruire As New Button With {
        .Text = "💣 Détruire le(s) fichier(s)",
        .Width = 380,
        .Height = 35,
        .Top = progressDestruction.Bottom + 8,
        .Left = (421 - 380) \ 2
    }
        tabDestructeur.Controls.Add(btnDetruire)

        ' === Fonction destruction ===
        AddHandler btnDetruire.Click, Async Sub()
                                          Dim fichiers = txtFichiersDetruire.Text.Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
                                          If fichiers.Length = 0 Then
                                              MessageBox.Show("Aucun fichier sélectionné.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                              Return
                                          End If

                                          Dim passes As Integer = {1, 3, 7, 35}(cmbMethod.SelectedIndex)
                                          progressDestruction.Value = 0
                                          progressDestruction.Maximum = fichiers.Length * passes
                                          txtLogDestructeur.Clear()

                                          For Each fichier In fichiers
                                              If Not IO.File.Exists(fichier) Then
                                                  txtLogDestructeur.AppendText($"[ERREUR] Fichier introuvable : {fichier}" & Environment.NewLine)
                                                  Continue For
                                              End If

                                              txtLogDestructeur.AppendText($"Destruction de : {fichier}" & Environment.NewLine)
                                              Try
                                                  Dim fileInfo As New IO.FileInfo(fichier)
                                                  Dim fileLength As Long = fileInfo.Length

                                                  For p As Integer = 1 To passes
                                                      txtLogDestructeur.AppendText($"  → Passage {p}/{passes}..." & Environment.NewLine)
                                                      Await Task.Run(Sub()
                                                                         Using fs As New IO.FileStream(fichier, IO.FileMode.Open, IO.FileAccess.Write)
                                                                             Dim rnd As New Random()
                                                                             Dim buffer(4095) As Byte
                                                                             Dim written As Long = 0
                                                                             While written < fileLength
                                                                                 rnd.NextBytes(buffer)
                                                                                 Dim toWrite As Integer = Math.Min(buffer.Length, fileLength - written)
                                                                                 fs.Write(buffer, 0, toWrite)
                                                                                 written += toWrite
                                                                             End While
                                                                         End Using
                                                                     End Sub)
                                                      progressDestruction.Value += 1
                                                  Next

                                                  IO.File.Delete(fichier)
                                                  txtLogDestructeur.AppendText($"✅ {fichier} supprimé avec succès." & Environment.NewLine)
                                              Catch ex As Exception
                                                  txtLogDestructeur.AppendText($"[ERREUR] {ex.Message}" & Environment.NewLine)
                                              End Try
                                          Next

                                          txtLogDestructeur.AppendText(Environment.NewLine & "🔥 Destruction terminée.")
                                          MessageBox.Show("Destruction terminée !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                      End Sub
    End Sub

#End Region

#Region "Page d'accueil"
    Private Sub InitHomeTab()
        Dim tabHome As New TabPage("Accueil")
        tabHome.Name = "tabHome"
        tabHome.BackColor = Color.FromArgb(240, 240, 240)

        ' Largeur utile du TabPage (approximativement)
        Dim tabWidth = 380

        ' === Titre Principal ===
        Dim lblTitle As New Label()
        lblTitle.Text = "PC Cleaner"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(0, 102, 204)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Width = 250
        lblTitle.Height = 40
        lblTitle.Top = 15
        lblTitle.Left = (tabWidth - lblTitle.Width) \ 2
        lblTitle.AutoSize = False
        tabHome.Controls.Add(lblTitle)

        ' === Icône ===
        Dim lblIcon As New Label()
        lblIcon.Text = "🖥️"
        lblIcon.Font = New Font("Segoe UI", 50)
        lblIcon.TextAlign = ContentAlignment.MiddleCenter
        lblIcon.Width = 100
        lblIcon.Height = 60
        lblIcon.Top = 55
        lblIcon.Left = (tabWidth - lblIcon.Width) \ 2
        lblIcon.AutoSize = False
        tabHome.Controls.Add(lblIcon)

        ' === Message de bienvenue ===
        Dim lblWelcome As New Label()
        lblWelcome.Text = "Bienvenue dans PC Cleaner"
        lblWelcome.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblWelcome.ForeColor = Color.FromArgb(0, 102, 204)
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        lblWelcome.Width = 280
        lblWelcome.Height = 25
        lblWelcome.Top = 120
        lblWelcome.Left = (tabWidth - lblWelcome.Width) \ 2
        lblWelcome.AutoSize = False
        tabHome.Controls.Add(lblWelcome)

        ' === Description courte ===
        Dim lblDescription As New Label()
        lblDescription.Text = "Optimisez votre ordinateur" & vbCrLf & vbCrLf &
                             "Température - Restauration" & vbCrLf &
                             "Installation - Diagnostics"
        lblDescription.Font = New Font("Segoe UI", 10)
        lblDescription.ForeColor = Color.FromArgb(80, 80, 80)
        lblDescription.TextAlign = ContentAlignment.MiddleCenter
        lblDescription.Width = 280
        lblDescription.Height = 90
        lblDescription.Top = 150
        lblDescription.Left = (tabWidth - lblDescription.Width) \ 2
        lblDescription.AutoSize = False
        tabHome.Controls.Add(lblDescription)

        ' === Crédits ===
        Dim lblCredits As New Label()
        lblCredits.Text = "Développé par Lucas.Nrc"
        lblCredits.Font = New Font("Segoe UI", 9, FontStyle.Italic)
        lblCredits.ForeColor = Color.FromArgb(150, 150, 150)
        lblCredits.TextAlign = ContentAlignment.MiddleCenter
        lblCredits.Width = 280
        lblCredits.Height = 25
        lblCredits.Top = 245
        lblCredits.Left = (tabWidth - lblCredits.Width) \ 2
        lblCredits.AutoSize = False
        tabHome.Controls.Add(lblCredits)

        ' Ajouter l'onglet à la première position
        If tabMain.TabPages.Contains(tabHome) Then
            tabMain.TabPages.Remove(tabHome)
        End If
        tabMain.TabPages.Insert(0, tabHome)

        ' Afficher cet onglet en premier
        tabMain.SelectedIndex = 0
    End Sub
#End Region


End Class



