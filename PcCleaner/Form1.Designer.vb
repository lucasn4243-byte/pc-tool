<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.chkRecycle = New System.Windows.Forms.CheckBox()
        Me.chkCache = New System.Windows.Forms.CheckBox()
        Me.btnAnalyze = New System.Windows.Forms.Button()
        Me.btnClean = New System.Windows.Forms.Button()
        Me.progressClean = New System.Windows.Forms.ProgressBar()
        Me.txtLog = New System.Windows.Forms.TextBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.WebViewPub = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.chkTemp = New System.Windows.Forms.CheckBox()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.lblRegInfo = New System.Windows.Forms.Label()
        Me.progressRegistry = New System.Windows.Forms.ProgressBar()
        Me.lstRegistry = New System.Windows.Forms.ListBox()
        Me.btnBackupRegistry = New System.Windows.Forms.Button()
        Me.btnCleanRegistry = New System.Windows.Forms.Button()
        Me.btnAnalyzeRegistry = New System.Windows.Forms.Button()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnRefreshStartup = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnDisable = New System.Windows.Forms.Button()
        Me.btnEnable = New System.Windows.Forms.Button()
        Me.lvStartup = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.btnCancelScan = New System.Windows.Forms.Button()
        Me.pbDiskProgress = New System.Windows.Forms.ProgressBar()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rbRepairAndRecover = New System.Windows.Forms.RadioButton()
        Me.rbRepair = New System.Windows.Forms.RadioButton()
        Me.rbScanOnly = New System.Windows.Forms.RadioButton()
        Me.txtDiskOutput = New System.Windows.Forms.TextBox()
        Me.btnScanDisks = New System.Windows.Forms.Button()
        Me.clbDisks = New System.Windows.Forms.CheckedListBox()
        Me.TabPage6 = New System.Windows.Forms.TabPage()
        Me.txtEraseOutput = New System.Windows.Forms.TextBox()
        Me.pbEraseProgress = New System.Windows.Forms.ProgressBar()
        Me.btnCancelErase = New System.Windows.Forms.Button()
        Me.btnStartErase = New System.Windows.Forms.Button()
        Me.clbEraseDrives = New System.Windows.Forms.CheckedListBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cbEraseType = New System.Windows.Forms.ComboBox()
        Me.cbSecurityLevel = New System.Windows.Forms.ComboBox()
        Me.TabPage7 = New System.Windows.Forms.TabPage()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.rtbScanLog = New System.Windows.Forms.RichTextBox()
        Me.btnDeleteSelected = New System.Windows.Forms.Button()
        Me.btnQuarantineSelected = New System.Windows.Forms.Button()
        Me.lvScanResults = New System.Windows.Forms.ListView()
        Me.ColumnHeader9 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader10 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader12 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader11 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader13 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.pbScan = New System.Windows.Forms.ProgressBar()
        Me.btnScanCancel = New System.Windows.Forms.Button()
        Me.btnScanStart = New System.Windows.Forms.Button()
        Me.txtVirusTotalApiKey = New System.Windows.Forms.TextBox()
        Me.btnRemoveFolder = New System.Windows.Forms.Button()
        Me.btnAddFolder = New System.Windows.Forms.Button()
        Me.clbScanTargets = New System.Windows.Forms.CheckedListBox()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSearchPrograms = New System.Windows.Forms.TextBox()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.btnUninstallProgram = New System.Windows.Forms.Button()
        Me.btnRefreshPrograms = New System.Windows.Forms.Button()
        Me.lvPrograms = New System.Windows.Forms.ListView()
        Me.imgPrograms = New System.Windows.Forms.ImageList(Me.components)
        Me.TabPage8 = New System.Windows.Forms.TabPage()
        Me.txtJsonUrl = New System.Windows.Forms.TextBox()
        Me.rtbUpdateLog = New System.Windows.Forms.RichTextBox()
        Me.clbSoftware = New System.Windows.Forms.CheckedListBox()
        Me.pbUpdate = New System.Windows.Forms.ProgressBar()
        Me.btnUpdateSelected = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnCheckUpdates = New System.Windows.Forms.Button()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.pnlSystemInfo = New System.Windows.Forms.Panel()
        Me.lblSystemInfo = New System.Windows.Forms.Label()
        Me.imgListStartup = New System.Windows.Forms.ImageList(Me.components)
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.cmsTrayMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.tsmiOpen = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader7 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader8 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TimerADS = New System.Windows.Forms.Timer(Me.components)
        Me.tabMain.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.WebViewPub, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.TabPage6.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.TabPage7.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.TabPage8.SuspendLayout()
        Me.pnlSystemInfo.SuspendLayout()
        Me.cmsTrayMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'chkRecycle
        '
        Me.chkRecycle.AutoSize = True
        Me.chkRecycle.Location = New System.Drawing.Point(178, 51)
        Me.chkRecycle.Name = "chkRecycle"
        Me.chkRecycle.Size = New System.Drawing.Size(103, 17)
        Me.chkRecycle.TabIndex = 1
        Me.chkRecycle.Text = "Vider la corbeille"
        Me.chkRecycle.UseVisualStyleBackColor = True
        '
        'chkCache
        '
        Me.chkCache.AutoSize = True
        Me.chkCache.Location = New System.Drawing.Point(287, 51)
        Me.chkCache.Name = "chkCache"
        Me.chkCache.Size = New System.Drawing.Size(115, 17)
        Me.chkCache.TabIndex = 2
        Me.chkCache.Text = "Cache navigateurs"
        Me.chkCache.UseVisualStyleBackColor = True
        '
        'btnAnalyze
        '
        Me.btnAnalyze.Location = New System.Drawing.Point(6, 92)
        Me.btnAnalyze.Name = "btnAnalyze"
        Me.btnAnalyze.Size = New System.Drawing.Size(75, 23)
        Me.btnAnalyze.TabIndex = 3
        Me.btnAnalyze.Text = "🔍 Analyser"
        Me.btnAnalyze.UseVisualStyleBackColor = True
        '
        'btnClean
        '
        Me.btnClean.ForeColor = System.Drawing.Color.Red
        Me.btnClean.Location = New System.Drawing.Point(340, 92)
        Me.btnClean.Name = "btnClean"
        Me.btnClean.Size = New System.Drawing.Size(75, 23)
        Me.btnClean.TabIndex = 4
        Me.btnClean.Text = "🧹 Nettoyer"
        Me.btnClean.UseVisualStyleBackColor = True
        '
        'progressClean
        '
        Me.progressClean.Location = New System.Drawing.Point(6, 144)
        Me.progressClean.Name = "progressClean"
        Me.progressClean.Size = New System.Drawing.Size(409, 23)
        Me.progressClean.TabIndex = 5
        '
        'txtLog
        '
        Me.txtLog.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLog.ForeColor = System.Drawing.Color.Blue
        Me.txtLog.Location = New System.Drawing.Point(6, 173)
        Me.txtLog.Multiline = True
        Me.txtLog.Name = "txtLog"
        Me.txtLog.ReadOnly = True
        Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLog.Size = New System.Drawing.Size(412, 159)
        Me.txtLog.TabIndex = 6
        Me.txtLog.Text = "----------------------------------------------------      En attente      -------" &
    "------------------------------------------"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("lazer84", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.Red
        Me.lblTitle.Location = New System.Drawing.Point(134, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(105, 23)
        Me.lblTitle.TabIndex = 7
        Me.lblTitle.Text = "PC  Tool"
        Me.lblTitle.Visible = False
        '
        'tabMain
        '
        Me.tabMain.Controls.Add(Me.TabPage1)
        Me.tabMain.Controls.Add(Me.TabPage2)
        Me.tabMain.Controls.Add(Me.TabPage4)
        Me.tabMain.Controls.Add(Me.TabPage5)
        Me.tabMain.Controls.Add(Me.TabPage6)
        Me.tabMain.Controls.Add(Me.TabPage7)
        Me.tabMain.Controls.Add(Me.TabPage3)
        Me.tabMain.Controls.Add(Me.TabPage8)
        Me.tabMain.Location = New System.Drawing.Point(3, 4)
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.ShowToolTips = True
        Me.tabMain.Size = New System.Drawing.Size(429, 364)
        Me.tabMain.TabIndex = 8
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.WebViewPub)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.txtLog)
        Me.TabPage1.Controls.Add(Me.lblTitle)
        Me.TabPage1.Controls.Add(Me.chkTemp)
        Me.TabPage1.Controls.Add(Me.btnClean)
        Me.TabPage1.Controls.Add(Me.progressClean)
        Me.TabPage1.Controls.Add(Me.chkCache)
        Me.TabPage1.Controls.Add(Me.btnAnalyze)
        Me.TabPage1.Controls.Add(Me.chkRecycle)
        Me.TabPage1.ForeColor = System.Drawing.Color.Black
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(421, 338)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Fichiers (cleaner)"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'WebViewPub
        '
        Me.WebViewPub.AllowExternalDrop = True
        Me.WebViewPub.CreationProperties = Nothing
        Me.WebViewPub.DefaultBackgroundColor = System.Drawing.Color.White
        Me.WebViewPub.Enabled = False
        Me.WebViewPub.Location = New System.Drawing.Point(138, 199)
        Me.WebViewPub.Name = "WebViewPub"
        Me.WebViewPub.Size = New System.Drawing.Size(154, 124)
        Me.WebViewPub.TabIndex = 9
        Me.WebViewPub.Visible = False
        Me.WebViewPub.ZoomFactor = 1.0R
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.Gray
        Me.Label3.Location = New System.Drawing.Point(120, 128)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(172, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Logiciel développer par LucasNRC"
        '
        'chkTemp
        '
        Me.chkTemp.AutoSize = True
        Me.chkTemp.Location = New System.Drawing.Point(6, 51)
        Me.chkTemp.Name = "chkTemp"
        Me.chkTemp.Size = New System.Drawing.Size(166, 17)
        Me.chkTemp.TabIndex = 0
        Me.chkTemp.Text = "Fichiers temporaires Windows"
        Me.chkTemp.UseVisualStyleBackColor = True
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.lblRegInfo)
        Me.TabPage2.Controls.Add(Me.progressRegistry)
        Me.TabPage2.Controls.Add(Me.lstRegistry)
        Me.TabPage2.Controls.Add(Me.btnBackupRegistry)
        Me.TabPage2.Controls.Add(Me.btnCleanRegistry)
        Me.TabPage2.Controls.Add(Me.btnAnalyzeRegistry)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(421, 338)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Registre (cleaner)"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'lblRegInfo
        '
        Me.lblRegInfo.AutoSize = True
        Me.lblRegInfo.ForeColor = System.Drawing.Color.Blue
        Me.lblRegInfo.Location = New System.Drawing.Point(3, 15)
        Me.lblRegInfo.Name = "lblRegInfo"
        Me.lblRegInfo.Size = New System.Drawing.Size(128, 13)
        Me.lblRegInfo.TabIndex = 14
        Me.lblRegInfo.Text = "Prêt à analyser le registre."
        '
        'progressRegistry
        '
        Me.progressRegistry.Location = New System.Drawing.Point(6, 305)
        Me.progressRegistry.Name = "progressRegistry"
        Me.progressRegistry.Size = New System.Drawing.Size(407, 23)
        Me.progressRegistry.TabIndex = 13
        '
        'lstRegistry
        '
        Me.lstRegistry.FormattingEnabled = True
        Me.lstRegistry.HorizontalScrollbar = True
        Me.lstRegistry.Location = New System.Drawing.Point(6, 31)
        Me.lstRegistry.Name = "lstRegistry"
        Me.lstRegistry.ScrollAlwaysVisible = True
        Me.lstRegistry.Size = New System.Drawing.Size(407, 238)
        Me.lstRegistry.TabIndex = 12
        '
        'btnBackupRegistry
        '
        Me.btnBackupRegistry.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnBackupRegistry.Location = New System.Drawing.Point(147, 276)
        Me.btnBackupRegistry.Name = "btnBackupRegistry"
        Me.btnBackupRegistry.Size = New System.Drawing.Size(120, 23)
        Me.btnBackupRegistry.TabIndex = 11
        Me.btnBackupRegistry.Text = "💾 Sauvegarder avant nettoyage"
        Me.btnBackupRegistry.UseVisualStyleBackColor = True
        '
        'btnCleanRegistry
        '
        Me.btnCleanRegistry.ForeColor = System.Drawing.Color.Red
        Me.btnCleanRegistry.Location = New System.Drawing.Point(278, 276)
        Me.btnCleanRegistry.Name = "btnCleanRegistry"
        Me.btnCleanRegistry.Size = New System.Drawing.Size(135, 23)
        Me.btnCleanRegistry.TabIndex = 10
        Me.btnCleanRegistry.Text = "🧹 Nettoyer le registre"
        Me.btnCleanRegistry.UseVisualStyleBackColor = True
        '
        'btnAnalyzeRegistry
        '
        Me.btnAnalyzeRegistry.Location = New System.Drawing.Point(6, 276)
        Me.btnAnalyzeRegistry.Name = "btnAnalyzeRegistry"
        Me.btnAnalyzeRegistry.Size = New System.Drawing.Size(131, 23)
        Me.btnAnalyzeRegistry.TabIndex = 9
        Me.btnAnalyzeRegistry.Text = "🔍 Analyser le registre"
        Me.btnAnalyzeRegistry.UseVisualStyleBackColor = True
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.Label1)
        Me.TabPage4.Controls.Add(Me.btnRefreshStartup)
        Me.TabPage4.Controls.Add(Me.btnDelete)
        Me.TabPage4.Controls.Add(Me.btnDisable)
        Me.TabPage4.Controls.Add(Me.btnEnable)
        Me.TabPage4.Controls.Add(Me.lvStartup)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(421, 338)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Démarrage Windows"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 286)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(275, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Double-cliquez pour modifier l’état ou utilisez les boutons."
        '
        'btnRefreshStartup
        '
        Me.btnRefreshStartup.Location = New System.Drawing.Point(327, 302)
        Me.btnRefreshStartup.Name = "btnRefreshStartup"
        Me.btnRefreshStartup.Size = New System.Drawing.Size(77, 23)
        Me.btnRefreshStartup.TabIndex = 4
        Me.btnRefreshStartup.Text = "🔄 Actualiser"
        Me.btnRefreshStartup.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.ForeColor = System.Drawing.Color.Red
        Me.btnDelete.Location = New System.Drawing.Point(222, 302)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(81, 23)
        Me.btnDelete.TabIndex = 3
        Me.btnDelete.Text = "🚫 Supprimer"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnDisable
        '
        Me.btnDisable.Location = New System.Drawing.Point(109, 302)
        Me.btnDisable.Name = "btnDisable"
        Me.btnDisable.Size = New System.Drawing.Size(82, 23)
        Me.btnDisable.TabIndex = 2
        Me.btnDisable.Text = "🔒 Désactiver"
        Me.btnDisable.UseVisualStyleBackColor = True
        '
        'btnEnable
        '
        Me.btnEnable.ForeColor = System.Drawing.Color.Green
        Me.btnEnable.Location = New System.Drawing.Point(6, 302)
        Me.btnEnable.Name = "btnEnable"
        Me.btnEnable.Size = New System.Drawing.Size(75, 23)
        Me.btnEnable.TabIndex = 1
        Me.btnEnable.Text = "✅ Activer"
        Me.btnEnable.UseVisualStyleBackColor = True
        '
        'lvStartup
        '
        Me.lvStartup.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3})
        Me.lvStartup.FullRowSelect = True
        Me.lvStartup.GridLines = True
        Me.lvStartup.HideSelection = False
        Me.lvStartup.Location = New System.Drawing.Point(6, 6)
        Me.lvStartup.MultiSelect = False
        Me.lvStartup.Name = "lvStartup"
        Me.lvStartup.Size = New System.Drawing.Size(409, 279)
        Me.lvStartup.TabIndex = 0
        Me.lvStartup.UseCompatibleStateImageBehavior = False
        Me.lvStartup.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Nom du logiciel"
        Me.ColumnHeader1.Width = 172
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Dossier du fichier"
        Me.ColumnHeader2.Width = 181
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Activé"
        Me.ColumnHeader3.Width = 261
        '
        'TabPage5
        '
        Me.TabPage5.Controls.Add(Me.btnCancelScan)
        Me.TabPage5.Controls.Add(Me.pbDiskProgress)
        Me.TabPage5.Controls.Add(Me.GroupBox1)
        Me.TabPage5.Controls.Add(Me.txtDiskOutput)
        Me.TabPage5.Controls.Add(Me.btnScanDisks)
        Me.TabPage5.Controls.Add(Me.clbDisks)
        Me.TabPage5.Location = New System.Drawing.Point(4, 22)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(421, 338)
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "Analyse de disque"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'btnCancelScan
        '
        Me.btnCancelScan.ForeColor = System.Drawing.Color.Red
        Me.btnCancelScan.Location = New System.Drawing.Point(299, 141)
        Me.btnCancelScan.Name = "btnCancelScan"
        Me.btnCancelScan.Size = New System.Drawing.Size(105, 23)
        Me.btnCancelScan.TabIndex = 5
        Me.btnCancelScan.Text = "❌ Annuler"
        Me.btnCancelScan.UseVisualStyleBackColor = True
        '
        'pbDiskProgress
        '
        Me.pbDiskProgress.Location = New System.Drawing.Point(6, 170)
        Me.pbDiskProgress.Name = "pbDiskProgress"
        Me.pbDiskProgress.Size = New System.Drawing.Size(398, 23)
        Me.pbDiskProgress.TabIndex = 4
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbRepairAndRecover)
        Me.GroupBox1.Controls.Add(Me.rbRepair)
        Me.GroupBox1.Controls.Add(Me.rbScanOnly)
        Me.GroupBox1.Location = New System.Drawing.Point(199, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(204, 94)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Options d'analyse:"
        '
        'rbRepairAndRecover
        '
        Me.rbRepairAndRecover.AutoSize = True
        Me.rbRepairAndRecover.Location = New System.Drawing.Point(6, 65)
        Me.rbRepairAndRecover.Name = "rbRepairAndRecover"
        Me.rbRepairAndRecover.Size = New System.Drawing.Size(182, 17)
        Me.rbRepairAndRecover.TabIndex = 2
        Me.rbRepairAndRecover.TabStop = True
        Me.rbRepairAndRecover.Text = "Réparer et récupérer les secteurs"
        Me.rbRepairAndRecover.UseVisualStyleBackColor = True
        '
        'rbRepair
        '
        Me.rbRepair.AutoSize = True
        Me.rbRepair.Location = New System.Drawing.Point(6, 42)
        Me.rbRepair.Name = "rbRepair"
        Me.rbRepair.Size = New System.Drawing.Size(147, 17)
        Me.rbRepair.TabIndex = 1
        Me.rbRepair.TabStop = True
        Me.rbRepair.Text = "Réparer automatiquement"
        Me.rbRepair.UseVisualStyleBackColor = True
        '
        'rbScanOnly
        '
        Me.rbScanOnly.AutoSize = True
        Me.rbScanOnly.Location = New System.Drawing.Point(6, 19)
        Me.rbScanOnly.Name = "rbScanOnly"
        Me.rbScanOnly.Size = New System.Drawing.Size(90, 17)
        Me.rbScanOnly.TabIndex = 0
        Me.rbScanOnly.TabStop = True
        Me.rbScanOnly.Text = "Analyse seule"
        Me.rbScanOnly.UseVisualStyleBackColor = True
        '
        'txtDiskOutput
        '
        Me.txtDiskOutput.Location = New System.Drawing.Point(6, 196)
        Me.txtDiskOutput.Multiline = True
        Me.txtDiskOutput.Name = "txtDiskOutput"
        Me.txtDiskOutput.ReadOnly = True
        Me.txtDiskOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDiskOutput.Size = New System.Drawing.Size(398, 129)
        Me.txtDiskOutput.TabIndex = 2
        Me.txtDiskOutput.Text = "-------------------------------------------------      En attente      ----------" &
    "------------------------------------"
        '
        'btnScanDisks
        '
        Me.btnScanDisks.Location = New System.Drawing.Point(6, 141)
        Me.btnScanDisks.Name = "btnScanDisks"
        Me.btnScanDisks.Size = New System.Drawing.Size(107, 23)
        Me.btnScanDisks.TabIndex = 1
        Me.btnScanDisks.Text = "🔍 Lancer l'analyse"
        Me.btnScanDisks.UseVisualStyleBackColor = True
        '
        'clbDisks
        '
        Me.clbDisks.FormattingEnabled = True
        Me.clbDisks.HorizontalScrollbar = True
        Me.clbDisks.Location = New System.Drawing.Point(6, 6)
        Me.clbDisks.Name = "clbDisks"
        Me.clbDisks.ScrollAlwaysVisible = True
        Me.clbDisks.Size = New System.Drawing.Size(187, 124)
        Me.clbDisks.TabIndex = 0
        '
        'TabPage6
        '
        Me.TabPage6.Controls.Add(Me.txtEraseOutput)
        Me.TabPage6.Controls.Add(Me.pbEraseProgress)
        Me.TabPage6.Controls.Add(Me.btnCancelErase)
        Me.TabPage6.Controls.Add(Me.btnStartErase)
        Me.TabPage6.Controls.Add(Me.clbEraseDrives)
        Me.TabPage6.Controls.Add(Me.GroupBox2)
        Me.TabPage6.Location = New System.Drawing.Point(4, 22)
        Me.TabPage6.Name = "TabPage6"
        Me.TabPage6.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage6.Size = New System.Drawing.Size(421, 338)
        Me.TabPage6.TabIndex = 5
        Me.TabPage6.Text = "Effaceur de disque"
        Me.TabPage6.UseVisualStyleBackColor = True
        '
        'txtEraseOutput
        '
        Me.txtEraseOutput.Location = New System.Drawing.Point(6, 196)
        Me.txtEraseOutput.Multiline = True
        Me.txtEraseOutput.Name = "txtEraseOutput"
        Me.txtEraseOutput.ReadOnly = True
        Me.txtEraseOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtEraseOutput.Size = New System.Drawing.Size(398, 129)
        Me.txtEraseOutput.TabIndex = 6
        Me.txtEraseOutput.Text = "-------------------------------------------------      En attente      ----------" &
    "------------------------------------"
        '
        'pbEraseProgress
        '
        Me.pbEraseProgress.Location = New System.Drawing.Point(6, 170)
        Me.pbEraseProgress.Name = "pbEraseProgress"
        Me.pbEraseProgress.Size = New System.Drawing.Size(398, 23)
        Me.pbEraseProgress.TabIndex = 5
        '
        'btnCancelErase
        '
        Me.btnCancelErase.ForeColor = System.Drawing.Color.Red
        Me.btnCancelErase.Location = New System.Drawing.Point(299, 141)
        Me.btnCancelErase.Name = "btnCancelErase"
        Me.btnCancelErase.Size = New System.Drawing.Size(105, 23)
        Me.btnCancelErase.TabIndex = 4
        Me.btnCancelErase.Text = "❌ Annuler"
        Me.btnCancelErase.UseVisualStyleBackColor = True
        '
        'btnStartErase
        '
        Me.btnStartErase.Location = New System.Drawing.Point(6, 141)
        Me.btnStartErase.Name = "btnStartErase"
        Me.btnStartErase.Size = New System.Drawing.Size(105, 23)
        Me.btnStartErase.TabIndex = 3
        Me.btnStartErase.Text = "▶️ Démarrer"
        Me.btnStartErase.UseVisualStyleBackColor = True
        '
        'clbEraseDrives
        '
        Me.clbEraseDrives.FormattingEnabled = True
        Me.clbEraseDrives.HorizontalScrollbar = True
        Me.clbEraseDrives.Location = New System.Drawing.Point(6, 6)
        Me.clbEraseDrives.Name = "clbEraseDrives"
        Me.clbEraseDrives.ScrollAlwaysVisible = True
        Me.clbEraseDrives.Size = New System.Drawing.Size(187, 124)
        Me.clbEraseDrives.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cbEraseType)
        Me.GroupBox2.Controls.Add(Me.cbSecurityLevel)
        Me.GroupBox2.Location = New System.Drawing.Point(199, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(204, 94)
        Me.GroupBox2.TabIndex = 7
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Options de supression:"
        '
        'cbEraseType
        '
        Me.cbEraseType.FormattingEnabled = True
        Me.cbEraseType.Items.AddRange(New Object() {"Espace libre seulement", "Tout le lecteur"})
        Me.cbEraseType.Location = New System.Drawing.Point(6, 28)
        Me.cbEraseType.Name = "cbEraseType"
        Me.cbEraseType.Size = New System.Drawing.Size(194, 21)
        Me.cbEraseType.TabIndex = 1
        '
        'cbSecurityLevel
        '
        Me.cbSecurityLevel.FormattingEnabled = True
        Me.cbSecurityLevel.Items.AddRange(New Object() {"Simple (1 passage)", "Avancé (3 passages)", "Complexe (7 passages)", "Très complexe (35 passages)"})
        Me.cbSecurityLevel.Location = New System.Drawing.Point(6, 67)
        Me.cbSecurityLevel.Name = "cbSecurityLevel"
        Me.cbSecurityLevel.Size = New System.Drawing.Size(194, 21)
        Me.cbSecurityLevel.TabIndex = 2
        '
        'TabPage7
        '
        Me.TabPage7.Controls.Add(Me.Label4)
        Me.TabPage7.Controls.Add(Me.rtbScanLog)
        Me.TabPage7.Controls.Add(Me.btnDeleteSelected)
        Me.TabPage7.Controls.Add(Me.btnQuarantineSelected)
        Me.TabPage7.Controls.Add(Me.lvScanResults)
        Me.TabPage7.Controls.Add(Me.pbScan)
        Me.TabPage7.Controls.Add(Me.btnScanCancel)
        Me.TabPage7.Controls.Add(Me.btnScanStart)
        Me.TabPage7.Controls.Add(Me.txtVirusTotalApiKey)
        Me.TabPage7.Controls.Add(Me.btnRemoveFolder)
        Me.TabPage7.Controls.Add(Me.btnAddFolder)
        Me.TabPage7.Controls.Add(Me.clbScanTargets)
        Me.TabPage7.ForeColor = System.Drawing.Color.Black
        Me.TabPage7.Location = New System.Drawing.Point(4, 22)
        Me.TabPage7.Name = "TabPage7"
        Me.TabPage7.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage7.Size = New System.Drawing.Size(421, 338)
        Me.TabPage7.TabIndex = 6
        Me.TabPage7.Text = "Anti SpyWare (Bêta)"
        Me.TabPage7.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.Red
        Me.Label4.Location = New System.Drawing.Point(148, 140)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 13)
        Me.Label4.TabIndex = 11
        '
        'rtbScanLog
        '
        Me.rtbScanLog.Location = New System.Drawing.Point(284, 0)
        Me.rtbScanLog.Name = "rtbScanLog"
        Me.rtbScanLog.ReadOnly = True
        Me.rtbScanLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.rtbScanLog.Size = New System.Drawing.Size(131, 100)
        Me.rtbScanLog.TabIndex = 10
        Me.rtbScanLog.Text = ""
        '
        'btnDeleteSelected
        '
        Me.btnDeleteSelected.ForeColor = System.Drawing.Color.Red
        Me.btnDeleteSelected.Location = New System.Drawing.Point(284, 135)
        Me.btnDeleteSelected.Name = "btnDeleteSelected"
        Me.btnDeleteSelected.Size = New System.Drawing.Size(131, 23)
        Me.btnDeleteSelected.TabIndex = 9
        Me.btnDeleteSelected.Text = "🗑️ Supprimer"
        Me.btnDeleteSelected.UseVisualStyleBackColor = True
        '
        'btnQuarantineSelected
        '
        Me.btnQuarantineSelected.ForeColor = System.Drawing.Color.Green
        Me.btnQuarantineSelected.Location = New System.Drawing.Point(6, 135)
        Me.btnQuarantineSelected.Name = "btnQuarantineSelected"
        Me.btnQuarantineSelected.Size = New System.Drawing.Size(136, 23)
        Me.btnQuarantineSelected.TabIndex = 8
        Me.btnQuarantineSelected.Text = "🛡️ Mettre en quarantaine"
        Me.btnQuarantineSelected.UseVisualStyleBackColor = True
        '
        'lvScanResults
        '
        Me.lvScanResults.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader9, Me.ColumnHeader10, Me.ColumnHeader12, Me.ColumnHeader11, Me.ColumnHeader13})
        Me.lvScanResults.HideSelection = False
        Me.lvScanResults.Location = New System.Drawing.Point(6, 164)
        Me.lvScanResults.Name = "lvScanResults"
        Me.lvScanResults.Size = New System.Drawing.Size(409, 164)
        Me.lvScanResults.TabIndex = 7
        Me.lvScanResults.UseCompatibleStateImageBehavior = False
        Me.lvScanResults.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader9
        '
        Me.ColumnHeader9.Text = "Fichier"
        Me.ColumnHeader9.Width = 120
        '
        'ColumnHeader10
        '
        Me.ColumnHeader10.Text = "SHA256"
        Me.ColumnHeader10.Width = 80
        '
        'ColumnHeader12
        '
        Me.ColumnHeader12.DisplayIndex = 3
        Me.ColumnHeader12.Text = "VirusTotal"
        Me.ColumnHeader12.Width = 70
        '
        'ColumnHeader11
        '
        Me.ColumnHeader11.DisplayIndex = 2
        Me.ColumnHeader11.Text = "Local"
        Me.ColumnHeader11.Width = 70
        '
        'ColumnHeader13
        '
        Me.ColumnHeader13.Text = "Action"
        Me.ColumnHeader13.Width = 100
        '
        'pbScan
        '
        Me.pbScan.Location = New System.Drawing.Point(105, 106)
        Me.pbScan.Name = "pbScan"
        Me.pbScan.Size = New System.Drawing.Size(199, 23)
        Me.pbScan.TabIndex = 6
        '
        'btnScanCancel
        '
        Me.btnScanCancel.ForeColor = System.Drawing.Color.Red
        Me.btnScanCancel.Location = New System.Drawing.Point(310, 106)
        Me.btnScanCancel.Name = "btnScanCancel"
        Me.btnScanCancel.Size = New System.Drawing.Size(105, 23)
        Me.btnScanCancel.TabIndex = 5
        Me.btnScanCancel.Text = "❌ Annuler le scan"
        Me.btnScanCancel.UseVisualStyleBackColor = True
        '
        'btnScanStart
        '
        Me.btnScanStart.ForeColor = System.Drawing.Color.Blue
        Me.btnScanStart.Location = New System.Drawing.Point(6, 106)
        Me.btnScanStart.Name = "btnScanStart"
        Me.btnScanStart.Size = New System.Drawing.Size(93, 23)
        Me.btnScanStart.TabIndex = 4
        Me.btnScanStart.Text = "🔍 Scan"
        Me.btnScanStart.UseVisualStyleBackColor = True
        '
        'txtVirusTotalApiKey
        '
        Me.txtVirusTotalApiKey.Location = New System.Drawing.Point(131, 64)
        Me.txtVirusTotalApiKey.Name = "txtVirusTotalApiKey"
        Me.txtVirusTotalApiKey.Size = New System.Drawing.Size(139, 20)
        Me.txtVirusTotalApiKey.TabIndex = 3
        '
        'btnRemoveFolder
        '
        Me.btnRemoveFolder.Location = New System.Drawing.Point(131, 35)
        Me.btnRemoveFolder.Name = "btnRemoveFolder"
        Me.btnRemoveFolder.Size = New System.Drawing.Size(139, 23)
        Me.btnRemoveFolder.TabIndex = 2
        Me.btnRemoveFolder.Text = "Supprimer sélection cible"
        Me.btnRemoveFolder.UseVisualStyleBackColor = True
        '
        'btnAddFolder
        '
        Me.btnAddFolder.Location = New System.Drawing.Point(131, 3)
        Me.btnAddFolder.Name = "btnAddFolder"
        Me.btnAddFolder.Size = New System.Drawing.Size(139, 23)
        Me.btnAddFolder.TabIndex = 1
        Me.btnAddFolder.Text = "Ajouter dossier cible"
        Me.btnAddFolder.UseVisualStyleBackColor = True
        '
        'clbScanTargets
        '
        Me.clbScanTargets.FormattingEnabled = True
        Me.clbScanTargets.HorizontalScrollbar = True
        Me.clbScanTargets.Location = New System.Drawing.Point(5, 6)
        Me.clbScanTargets.Name = "clbScanTargets"
        Me.clbScanTargets.ScrollAlwaysVisible = True
        Me.clbScanTargets.Size = New System.Drawing.Size(120, 94)
        Me.clbScanTargets.TabIndex = 0
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.Label2)
        Me.TabPage3.Controls.Add(Me.txtSearchPrograms)
        Me.TabPage3.Controls.Add(Me.ProgressBar1)
        Me.TabPage3.Controls.Add(Me.btnUninstallProgram)
        Me.TabPage3.Controls.Add(Me.btnRefreshPrograms)
        Me.TabPage3.Controls.Add(Me.lvPrograms)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(421, 338)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Désinstalleur de programme"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(110, 284)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Recherche:"
        '
        'txtSearchPrograms
        '
        Me.txtSearchPrograms.Location = New System.Drawing.Point(179, 279)
        Me.txtSearchPrograms.Name = "txtSearchPrograms"
        Me.txtSearchPrograms.Size = New System.Drawing.Size(111, 20)
        Me.txtSearchPrograms.TabIndex = 4
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(6, 305)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(409, 23)
        Me.ProgressBar1.TabIndex = 3
        '
        'btnUninstallProgram
        '
        Me.btnUninstallProgram.ForeColor = System.Drawing.Color.Red
        Me.btnUninstallProgram.Location = New System.Drawing.Point(331, 276)
        Me.btnUninstallProgram.Name = "btnUninstallProgram"
        Me.btnUninstallProgram.Size = New System.Drawing.Size(84, 23)
        Me.btnUninstallProgram.TabIndex = 2
        Me.btnUninstallProgram.Text = "🗑️ Désinstaller"
        Me.btnUninstallProgram.UseVisualStyleBackColor = True
        '
        'btnRefreshPrograms
        '
        Me.btnRefreshPrograms.Location = New System.Drawing.Point(6, 279)
        Me.btnRefreshPrograms.Name = "btnRefreshPrograms"
        Me.btnRefreshPrograms.Size = New System.Drawing.Size(83, 23)
        Me.btnRefreshPrograms.TabIndex = 1
        Me.btnRefreshPrograms.Text = "🔄 Actualiser"
        Me.btnRefreshPrograms.UseVisualStyleBackColor = True
        '
        'lvPrograms
        '
        Me.lvPrograms.FullRowSelect = True
        Me.lvPrograms.HideSelection = False
        Me.lvPrograms.LargeImageList = Me.imgPrograms
        Me.lvPrograms.Location = New System.Drawing.Point(6, 15)
        Me.lvPrograms.MultiSelect = False
        Me.lvPrograms.Name = "lvPrograms"
        Me.lvPrograms.Size = New System.Drawing.Size(409, 258)
        Me.lvPrograms.TabIndex = 0
        Me.lvPrograms.UseCompatibleStateImageBehavior = False
        '
        'imgPrograms
        '
        Me.imgPrograms.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
        Me.imgPrograms.ImageSize = New System.Drawing.Size(32, 32)
        Me.imgPrograms.TransparentColor = System.Drawing.Color.Transparent
        '
        'TabPage8
        '
        Me.TabPage8.Controls.Add(Me.txtJsonUrl)
        Me.TabPage8.Controls.Add(Me.rtbUpdateLog)
        Me.TabPage8.Controls.Add(Me.clbSoftware)
        Me.TabPage8.Controls.Add(Me.pbUpdate)
        Me.TabPage8.Controls.Add(Me.btnUpdateSelected)
        Me.TabPage8.Controls.Add(Me.lblStatus)
        Me.TabPage8.Controls.Add(Me.btnCheckUpdates)
        Me.TabPage8.Location = New System.Drawing.Point(4, 22)
        Me.TabPage8.Name = "TabPage8"
        Me.TabPage8.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage8.Size = New System.Drawing.Size(421, 338)
        Me.TabPage8.TabIndex = 7
        Me.TabPage8.Text = "Mise à jours logiciels"
        Me.TabPage8.UseVisualStyleBackColor = True
        '
        'txtJsonUrl
        '
        Me.txtJsonUrl.Enabled = False
        Me.txtJsonUrl.Location = New System.Drawing.Point(139, 281)
        Me.txtJsonUrl.Name = "txtJsonUrl"
        Me.txtJsonUrl.Size = New System.Drawing.Size(100, 20)
        Me.txtJsonUrl.TabIndex = 8
        Me.txtJsonUrl.Visible = False
        '
        'rtbUpdateLog
        '
        Me.rtbUpdateLog.Location = New System.Drawing.Point(5, 210)
        Me.rtbUpdateLog.Name = "rtbUpdateLog"
        Me.rtbUpdateLog.ReadOnly = True
        Me.rtbUpdateLog.Size = New System.Drawing.Size(410, 63)
        Me.rtbUpdateLog.TabIndex = 7
        Me.rtbUpdateLog.Text = ""
        '
        'clbSoftware
        '
        Me.clbSoftware.CheckOnClick = True
        Me.clbSoftware.FormattingEnabled = True
        Me.clbSoftware.Location = New System.Drawing.Point(6, 6)
        Me.clbSoftware.Name = "clbSoftware"
        Me.clbSoftware.Size = New System.Drawing.Size(409, 184)
        Me.clbSoftware.TabIndex = 6
        '
        'pbUpdate
        '
        Me.pbUpdate.Location = New System.Drawing.Point(124, 302)
        Me.pbUpdate.Name = "pbUpdate"
        Me.pbUpdate.Size = New System.Drawing.Size(173, 23)
        Me.pbUpdate.TabIndex = 5
        '
        'btnUpdateSelected
        '
        Me.btnUpdateSelected.ForeColor = System.Drawing.Color.Green
        Me.btnUpdateSelected.Location = New System.Drawing.Point(288, 279)
        Me.btnUpdateSelected.Name = "btnUpdateSelected"
        Me.btnUpdateSelected.Size = New System.Drawing.Size(127, 23)
        Me.btnUpdateSelected.TabIndex = 4
        Me.btnUpdateSelected.Text = "🆕 Mettre à jour"
        Me.btnUpdateSelected.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(6, 315)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(39, 13)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = "Label5"
        Me.lblStatus.Visible = False
        '
        'btnCheckUpdates
        '
        Me.btnCheckUpdates.Location = New System.Drawing.Point(6, 279)
        Me.btnCheckUpdates.Name = "btnCheckUpdates"
        Me.btnCheckUpdates.Size = New System.Drawing.Size(127, 23)
        Me.btnCheckUpdates.TabIndex = 1
        Me.btnCheckUpdates.Text = "▶️ Lancer la vérification"
        Me.btnCheckUpdates.UseVisualStyleBackColor = True
        '
        'pnlSystemInfo
        '
        Me.pnlSystemInfo.Controls.Add(Me.lblSystemInfo)
        Me.pnlSystemInfo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlSystemInfo.Location = New System.Drawing.Point(0, 370)
        Me.pnlSystemInfo.Name = "pnlSystemInfo"
        Me.pnlSystemInfo.Size = New System.Drawing.Size(435, 40)
        Me.pnlSystemInfo.TabIndex = 8
        '
        'lblSystemInfo
        '
        Me.lblSystemInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSystemInfo.Location = New System.Drawing.Point(0, 0)
        Me.lblSystemInfo.Name = "lblSystemInfo"
        Me.lblSystemInfo.Size = New System.Drawing.Size(435, 40)
        Me.lblSystemInfo.TabIndex = 0
        Me.lblSystemInfo.Text = "None"
        Me.lblSystemInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'imgListStartup
        '
        Me.imgListStartup.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
        Me.imgListStartup.ImageSize = New System.Drawing.Size(32, 32)
        Me.imgListStartup.TransparentColor = System.Drawing.Color.Transparent
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.Icon = CType(resources.GetObject("NotifyIcon1.Icon"), System.Drawing.Icon)
        Me.NotifyIcon1.Text = "NotifyIcon1"
        Me.NotifyIcon1.Visible = True
        '
        'cmsTrayMenu
        '
        Me.cmsTrayMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsmiOpen, Me.tsmiExit})
        Me.cmsTrayMenu.Name = "ContextMenuStrip1"
        Me.cmsTrayMenu.Size = New System.Drawing.Size(163, 48)
        '
        'tsmiOpen
        '
        Me.tsmiOpen.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsmiOpen.Name = "tsmiOpen"
        Me.tsmiOpen.Size = New System.Drawing.Size(162, 22)
        Me.tsmiOpen.Text = "Ouvrir PC Tool..."
        '
        'tsmiExit
        '
        Me.tsmiExit.Name = "tsmiExit"
        Me.tsmiExit.Size = New System.Drawing.Size(162, 22)
        Me.tsmiExit.Text = "Quitter"
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.DisplayIndex = 0
        Me.ColumnHeader4.Text = "Fichier"
        Me.ColumnHeader4.Width = 120
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.DisplayIndex = 1
        Me.ColumnHeader5.Text = "SHA256"
        Me.ColumnHeader5.Width = 120
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.DisplayIndex = 2
        Me.ColumnHeader6.Text = "VerdictLocal"
        Me.ColumnHeader6.Width = 80
        '
        'ColumnHeader7
        '
        Me.ColumnHeader7.DisplayIndex = 3
        Me.ColumnHeader7.Text = "VTInfo"
        Me.ColumnHeader7.Width = 80
        '
        'ColumnHeader8
        '
        Me.ColumnHeader8.DisplayIndex = 4
        Me.ColumnHeader8.Text = "ActionSuggested"
        Me.ColumnHeader8.Width = 80
        '
        'TimerADS
        '
        Me.TimerADS.Interval = 300000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(435, 410)
        Me.Controls.Add(Me.pnlSystemInfo)
        Me.Controls.Add(Me.tabMain)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PC Tool"
        Me.tabMain.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.WebViewPub, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.TabPage6.ResumeLayout(False)
        Me.TabPage6.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.TabPage7.ResumeLayout(False)
        Me.TabPage7.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.TabPage8.ResumeLayout(False)
        Me.TabPage8.PerformLayout()
        Me.pnlSystemInfo.ResumeLayout(False)
        Me.cmsTrayMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents chkRecycle As CheckBox
    Friend WithEvents chkCache As CheckBox
    Friend WithEvents btnAnalyze As Button
    Friend WithEvents btnClean As Button
    Friend WithEvents progressClean As ProgressBar
    Friend WithEvents txtLog As TextBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents tabMain As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents chkTemp As CheckBox
    Friend WithEvents lblRegInfo As Label
    Friend WithEvents progressRegistry As ProgressBar
    Friend WithEvents lstRegistry As ListBox
    Friend WithEvents btnBackupRegistry As Button
    Friend WithEvents btnCleanRegistry As Button
    Friend WithEvents btnAnalyzeRegistry As Button
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents pnlSystemInfo As Panel
    Friend WithEvents lblSystemInfo As Label
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents btnRefreshPrograms As Button
    Friend WithEvents lvPrograms As ListView
    Friend WithEvents txtSearchPrograms As TextBox
    Friend WithEvents imgPrograms As ImageList
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents lvStartup As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnDisable As Button
    Friend WithEvents btnEnable As Button
    Friend WithEvents imgListStartup As ImageList
    Friend WithEvents Label1 As Label
    Friend WithEvents btnRefreshStartup As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents btnUninstallProgram As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents txtDiskOutput As TextBox
    Friend WithEvents btnScanDisks As Button
    Friend WithEvents clbDisks As CheckedListBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rbRepairAndRecover As RadioButton
    Friend WithEvents rbRepair As RadioButton
    Friend WithEvents rbScanOnly As RadioButton
    Friend WithEvents pbDiskProgress As ProgressBar
    Friend WithEvents btnCancelScan As Button
    Friend WithEvents TabPage6 As TabPage
    Friend WithEvents cbEraseType As ComboBox
    Friend WithEvents clbEraseDrives As CheckedListBox
    Friend WithEvents pbEraseProgress As ProgressBar
    Friend WithEvents btnCancelErase As Button
    Friend WithEvents btnStartErase As Button
    Friend WithEvents cbSecurityLevel As ComboBox
    Friend WithEvents txtEraseOutput As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents cmsTrayMenu As ContextMenuStrip
    Friend WithEvents tsmiOpen As ToolStripMenuItem
    Friend WithEvents tsmiExit As ToolStripMenuItem
    Friend WithEvents TabPage7 As TabPage
    Friend WithEvents Label4 As Label
    Friend WithEvents rtbScanLog As RichTextBox
    Friend WithEvents btnDeleteSelected As Button
    Friend WithEvents btnQuarantineSelected As Button
    Friend WithEvents lvScanResults As ListView
    Friend WithEvents pbScan As ProgressBar
    Friend WithEvents btnScanCancel As Button
    Friend WithEvents btnScanStart As Button
    Friend WithEvents txtVirusTotalApiKey As TextBox
    Friend WithEvents btnRemoveFolder As Button
    Friend WithEvents btnAddFolder As Button
    Friend WithEvents clbScanTargets As CheckedListBox
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents ColumnHeader8 As ColumnHeader
    Friend WithEvents TabPage8 As TabPage
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnCheckUpdates As Button
    Friend WithEvents pbUpdate As ProgressBar
    Friend WithEvents btnUpdateSelected As Button
    Friend WithEvents rtbUpdateLog As RichTextBox
    Friend WithEvents clbSoftware As CheckedListBox
    Friend WithEvents txtJsonUrl As TextBox
    Friend WithEvents ColumnHeader9 As ColumnHeader
    Friend WithEvents ColumnHeader11 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents ColumnHeader13 As ColumnHeader
    Friend WithEvents ColumnHeader10 As ColumnHeader
    Friend WithEvents WebViewPub As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents TimerADS As Timer
End Class
