VERSION 5.00
Begin VB.Form Zagr 
   BorderStyle     =   4  'Fixed ToolWindow
   ClientHeight    =   3030
   ClientLeft      =   15
   ClientTop       =   15
   ClientWidth     =   4680
   ControlBox      =   0   'False
   LinkTopic       =   "Form5"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   ScaleHeight     =   3030
   ScaleWidth      =   4680
   ShowInTaskbar   =   0   'False
   StartUpPosition =   2  'CenterScreen
   Begin VB.Frame Frame1 
      Caption         =   "Загрузка"
      Height          =   3015
      Left            =   0
      TabIndex        =   0
      Top             =   0
      Width           =   4575
      Begin VB.CommandButton Command1 
         Caption         =   "Назад"
         Height          =   375
         Left            =   480
         TabIndex        =   7
         Top             =   2520
         Width           =   3735
      End
      Begin VB.Label Label6 
         BackStyle       =   0  'Transparent
         Caption         =   "Слот 3"
         Height          =   255
         Left            =   240
         TabIndex        =   6
         Top             =   1920
         Width           =   615
      End
      Begin VB.Label Label5 
         BackStyle       =   0  'Transparent
         Caption         =   "Слот 2"
         Height          =   255
         Left            =   240
         TabIndex        =   5
         Top             =   1200
         Width           =   615
      End
      Begin VB.Label Label4 
         BackStyle       =   0  'Transparent
         Caption         =   "Слот 1"
         Height          =   255
         Left            =   240
         TabIndex        =   4
         Top             =   480
         Width           =   975
      End
      Begin VB.Label Label3 
         Appearance      =   0  'Flat
         BackColor       =   &H80000005&
         BackStyle       =   0  'Transparent
         BorderStyle     =   1  'Fixed Single
         Caption         =   "Label3"
         ForeColor       =   &H80000008&
         Height          =   255
         Left            =   480
         TabIndex        =   3
         Top             =   2160
         Width           =   3735
      End
      Begin VB.Label Label2 
         Appearance      =   0  'Flat
         BackColor       =   &H80000005&
         BackStyle       =   0  'Transparent
         BorderStyle     =   1  'Fixed Single
         Caption         =   "Label2"
         ForeColor       =   &H80000008&
         Height          =   255
         Left            =   480
         TabIndex        =   2
         Top             =   1440
         Width           =   3735
      End
      Begin VB.Label Label1 
         Appearance      =   0  'Flat
         BackColor       =   &H80000005&
         BackStyle       =   0  'Transparent
         BorderStyle     =   1  'Fixed Single
         Caption         =   "Label1"
         ForeColor       =   &H80000008&
         Height          =   255
         Left            =   480
         TabIndex        =   1
         Top             =   720
         Width           =   3735
      End
   End
End
Attribute VB_Name = "Zagr"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
    Dim grosh As String
    Dim fnam As String
    Dim scau As String
    Dim osumk As String
    Dim Vx As String
    Dim Vy As String
    Dim hut As String
    Dim guk As String
    Dim muz As String
    Dim klm As String
    Dim klm2 As String
    Dim olis As String
    Dim omol As String
    Dim okas As String
    Dim oklu As String
    Dim lamp As String
    Dim dver As String
    Dim akn1 As String
    Dim akn2 As String
    Dim akn3 As String
    Dim tm5 As String
    Dim Mx As String
    Dim Ment5 As String
    Dim zdar As String
    Dim score As String
    Dim vitr1 As String
    Dim vitr2 As String
    
    
    Dim leve As String
    
    Dim ohleb As String
    Dim obaton As String
    Dim okaubasa As String
    Dim ocola As String
    Dim oalov As String
    Dim ovodka As String
    Dim omalako As String
    Dim osnatv As String
    Dim oasper As String
    Dim ovitam As String
    Dim opalka As String
    
    Dim eer As String
    
     
    Private Sub Command1_Click()
    Hide
    Opt.SetFocus
End Sub

Private Sub Form_Paint()
    Zagr.Label1.Caption = Zaho.Label1.Caption
    Zagr.Label2.Caption = Zaho.Label2.Caption
    Zagr.Label3.Caption = Zaho.Label3.Caption
End Sub




Private Sub Label1_Click()
    If Label1.Caption = "Пуста" Then
        MsgBox "ПУСТА!!!"
    Else
    
    LoadFromReg ("slot1")
        
    loading
    End If
End Sub
Private Sub LoadFromReg(slot As String)
    Unload Sumk
    Opt.Unall
    Opt.Unall2
    Opt.Hide
    
    fnam = GetSetting(App.Title, slot, "fnam")
    Vx = GetSetting(App.Title, slot, "Vx")
    Vy = GetSetting(App.Title, slot, "Vy")
    scau = GetSetting(App.Title, slot, "scau")
    osumk = GetSetting(App.Title, slot, "sumk")
    hut = GetSetting(App.Title, slot, "hut")
    muz = GetSetting(App.Title, slot, "muz")
    guk = GetSetting(App.Title, slot, "guk")
    klm = GetSetting(App.Title, slot, "klm")
    klm2 = GetSetting(App.Title, slot, "klm2")
    olis = GetSetting(App.Title, slot, "list")
    omol = GetSetting(App.Title, slot, "mol")
    oklu = GetSetting(App.Title, slot, "kluch")
    okas = GetSetting(App.Title, slot, "kash")
    lamp = GetSetting(App.Title, slot, "lamp")
    dver = GetSetting(App.Title, slot, "dver")
    zdar = GetSetting(App.Title, slot, "zdar")
    akn1 = GetSetting(App.Title, slot, "akn1")
    akn2 = GetSetting(App.Title, slot, "akn2")
    akn3 = GetSetting(App.Title, slot, "akn3")
    tm5 = GetSetting(App.Title, slot, "tm5")
    Ment5 = GetSetting(App.Title, slot, "Ment5")
    Mx = GetSetting(App.Title, slot, "Mx")
    grosh = GetSetting(App.Title, slot, "grosh")
        
    vitr1 = GetSetting(App.Title, slot, "vitr1")
    vitr2 = GetSetting(App.Title, slot, "vitr2")
    ohleb = GetSetting(App.Title, slot, "hleb")
    obaton = GetSetting(App.Title, slot, "baton")
    okaubasa = GetSetting(App.Title, slot, "kaubasa")
    ocola = GetSetting(App.Title, slot, "cola")
    oalov = GetSetting(App.Title, slot, "alov")
    ovodka = GetSetting(App.Title, slot, "vodka")
    omalako = GetSetting(App.Title, slot, "malako")
    osnatv = GetSetting(App.Title, slot, "snatv")
    oasper = GetSetting(App.Title, slot, "asper")
    ovitam = GetSetting(App.Title, slot, "vitam")
    opalka = GetSetting(App.Title, slot, "palka")
    score = GetSetting(App.Title, slot, "score")
End Sub
Private Sub Label2_Click()
    If Label2.Caption = "Пуста" Then
        MsgBox "ПУСТА!!!"
    Else
    LoadFromReg ("slot2")
        
    loading
    
    End If
End Sub

Private Sub Label3_Click()
    If Label3.Caption = "Пуста" Then
        MsgBox "ПУСТА!!!"
    Else
    LoadFromReg ("slot3")
    
    loading
    
    End If
End Sub

Public Sub loading()
        
    intro.osumk = CByte(osumk)
    intro.fnam = CInt(fnam)
    Sumk.grosh = CInt(grosh)
    'intro.score = CByte(score)
    
    Select Case intro.fnam
        Case 1
             LoadCommon1
             
            Form1.Image3.Left = CInt(Vx)
            Form1.Image3.Top = CInt(Vy)
            Form1.Timer1.Enabled = False
            Form1.Show
            Main.Show
            
        Case 2
             LoadCommon1
            Form1.Image3.Left = 360
            Form1.Image3.Top = 4440
            Form1.Timer1.Enabled = False
            Form2.Image3.Left = CInt(Vx)
            Form2.Image3.Top = CInt(Vy)
            Form2.Show
            Main.Show
            
        Case 3
             LoadCommon1
            Form1.Image3.Left = 960
            Form1.Image3.Top = 4560
            Form3.Image3.Left = CInt(Vx)
            Form3.Image3.Top = CInt(Vy)
            Form3.Image4.Left = Form3.Image3.Left
            Form3.Image4.Top = Form3.Image3.Top
            Form3.Show
            Main.Show
            
        Case 4
             LoadCommon1
            Form1.Image3.Left = 2040
            Form1.Image3.Top = 2640
            Form4.Image3.Left = CInt(Vx)
            Form4.Image3.Top = CInt(Vy)
            Form4.Show
            Main.Show
            
         Case 5
             LoadCommon2
            Form5.Timer1.Enabled = False
            Form5.Image3.Left = CInt(Vx)
            Form5.Image3.Top = CInt(Vy)
            Main.Command4.Enabled = True
            Main.Command4.Picture = Opt.Image1.Picture
            
            
            Main.Show
            Form5.Show
        Case 6
            LoadCommon2
            Form6.Image3.Left = CInt(Vx)
            Form6.Image3.Top = CInt(Vy)
            Form5.Image3.Left = 7600
            Form5.Image3.Top = 4080
            Form5.Timer1.Enabled = False
            Main.Command4.Enabled = True
            Main.Command4.Picture = Opt.Image1.Picture
            
            
            Main.Show
            Form6.Show
        Case 7
            LoadCommon2
            Form7.Image3.Left = CInt(Vx)
            Form7.Image3.Top = CInt(Vy)
            Form5.Timer1.Enabled = False
            Form6.Image3.Left = 7600
            Form6.Image3.Top = 4080
            Form5.Image3.Left = 7600
            Form5.Image3.Top = 4080
            Main.Command4.Enabled = True
            Main.Command4.Picture = Opt.Image1.Picture
            
            Main.Show
            Form7.Show
        Case 8
           LoadCommon2
            Form8.Image3.Left = CInt(Vx)
            Form8.Image3.Top = CInt(Vy)
            Form5.Timer1.Enabled = False
            Form6.Image3.Left = 7600
            Form6.Image3.Top = 4080
            Form5.Image3.Left = 7600
            Form5.Image3.Top = 4080
            Main.Command4.Enabled = True
            Main.Command4.Picture = Opt.Image1.Picture
            
            
            Main.Show
            Form8.Show
        Case 9
           LoadCommon2
            Form9.Image3.Left = CInt(Vx)
            Form9.Image3.Top = CInt(Vy)
            Form5.Timer1.Enabled = False
            Form6.Image3.Left = 7600
            Form6.Image3.Top = 4080
            Form5.Image3.Left = 7600
            Form5.Image3.Top = 4080
            Main.Command4.Enabled = True
            Main.Command4.Picture = Opt.Image1.Picture
            
            
            Main.Show
            Form8.Show
        Case 10
           LoadCommon2
            Form9.Image3.Left = CInt(Vx)
            Form9.Image3.Top = CInt(Vy)
            Form5.Timer1.Enabled = False
            Form6.Image3.Left = 7600
            Form6.Image3.Top = 4080
            Form5.Image3.Left = 7600
            Form5.Image3.Top = 4080
            Main.Command4.Enabled = True
            Main.Command4.Picture = Opt.Image1.Picture
            
            
            Main.Show
            Form8.Show
        Case 11
            LoadCommon3
    End Select
    intro.klm2 = CByte(klm2)
    intro.klm = CByte(klm)
    Select Case intro.klm
        Case 1
            Main.Naga
        Case 2
            Main.ruka
        Case 3
            Main.Voka
        Case 4
            Main.Command7.Picture = Sumk.Image2.Picture
            Main.Prad
        Case 5
            Main.Command7.Picture = Sumk.Image4.Picture
            Main.Prad
    End Select
        
    intro.zdar = CByte(zdar)
    intro.scau = CByte(scau)
    
    Opt.Check1.Value = CByte(muz)
    Opt.Slider1.Value = CInt(hut)
    Opt.Slider2.Value = CInt(guk)
    
    Opt.Ispl = 1
    Hide
End Sub
Private Sub LoadCommon1()
    Load Form1
     Load Form2
     Load Form3
     Load Form4
     Load Main
     Load Sumk
     
    If dver = "1" Then
         Form3.Picture1.Visible = True
     End If
     If lamp = "1" Then
         Form2.Image2.Visible = True
     End If
     If olis = "1" Then
         Form1.Image2.Visible = False
         Sumk.Image1.Visible = True
     End If
     If omol = "1" Then
         Form2.Image1.Visible = False
         Sumk.Image2.Visible = True
     End If
     If okas = "1" Then
         Form3.Image2.Visible = False
         Sumk.Image3.Visible = True
     End If
     If oklu = "1" Then
         Form3.Image1.Visible = False
         Sumk.Image4.Visible = True
     End If
     If intro.osumk = 1 Then
         Main.Command4.Enabled = True
         Main.Command4.Picture = Form1.Image1.Picture
         Form1.Image1.Visible = False
     End If
End Sub
Private Sub LoadCommon2()
    Load Form5
            Load Form6
            Load Form7
            Load Form8
            Load Form9
            Load Form10
            Load Krama
            Load Aptek
            Load Main
            Load Sumk
            
            If okas = "1" Then
                Sumk.Image3.Visible = True
            End If
            If omol = "1" Then
                Sumk.Image2.Visible = True
            End If
            If olis = "1" Then
                Sumk.Image1.Visible = True
            End If
            If akn1 = "1" Then
                Form5.Image1.Visible = True
            End If
            If akn2 = "1" Then
                Form5.Image2.Visible = True
            End If
            If akn3 = "1" Then
                Form5.Image4.Visible = True
                Form6.Image1.Visible = True
            End If
            If tm5 = "1" Then
                Form5.Timer4.Interval = 500
                Form5.Timer4.Enabled = True
            End If
            If Ment5 = "1" Then
                Form5.Image5.Left = CInt(Mx)
                Form5.Image5.Visible = True
                intro.dsalarm.Play DSBPLAY_LOOPING
                Form5.Timer5.Enabled = True
            End If
            
            If ohleb = "1" Then
                Sumk.Image5.Visible = True
                Krama.Command1.Enabled = False
                Form8.Image1.Visible = False
            End If
            If obaton = "1" Then
                Sumk.Image6.Visible = True
                Krama.Command2.Enabled = False
                Form8.Image2.Visible = False
            End If
            If okaubasa = "1" Then
                Sumk.Image9.Visible = True
                Krama.Command6.Enabled = False
                Form8.Image8.Visible = False
            End If
            If ovodka = "1" Then
                Sumk.Image10.Visible = True
                Krama.Command5.Enabled = False
            End If
            If omalako = "1" Then
                Sumk.Image7.Visible = True
                Krama.Command3.Enabled = False
                Form8.Image6.Visible = False
            End If
            If ocola = "1" Then
                Sumk.Image8.Visible = True
                Krama.Command4.Enabled = False
                Form8.Image4.Visible = False
            End If
            
            
            If oasper = "1" Then
                Sumk.Image12.Visible = True
                Aptek.Command2.Enabled = False
                Form9.Image2.Visible = False
            End If
            If ovitam = "1" Then
                Sumk.Image11.Visible = True
                Aptek.Command1.Enabled = False
                Form9.Image1.Visible = False
            End If
            If osnatv = "1" Then
                Sumk.Image13.Visible = True
                Aptek.Command3.Enabled = False
                Form9.Image6.Visible = True
                Form9.Image7.Visible = False
            End If
            If vitr1 = "1" Then
                Form6.Image2.Visible = True
            End If
            If vitr2 = "1" Then
                Form7.Image1.Visible = True
            End If
            
End Sub
Private Sub LoadCommon3()
    Load Form11
     Load Form12
     Load Form13
     
     Load Main
     Load Sumk
     
    
     If olis = "1" Then
         Form1.Image2.Visible = False
         Sumk.Image1.Visible = True
     End If
     If omol = "1" Then
         Form2.Image1.Visible = False
         Sumk.Image2.Visible = True
     End If
     If okas = "1" Then
         Form3.Image2.Visible = False
         Sumk.Image3.Visible = True
     End If
     
     If intro.osumk = 1 Then
         Main.Command4.Enabled = True
         Main.Command4.Picture = Form1.Image1.Picture
         
     End If
     If ohleb = "1" Then
                Sumk.Image5.Visible = True
               
            End If
            If obaton = "1" Then
                Sumk.Image6.Visible = True
                
            End If
            If okaubasa = "1" Then
                Sumk.Image9.Visible = True
                
            End If
            If ovodka = "1" Then
                Sumk.Image10.Visible = True
                
            End If
            If omalako = "1" Then
                Sumk.Image7.Visible = True
                
            End If
            If ocola = "1" Then
                Sumk.Image8.Visible = True
               
            End If
            
            
            If oasper = "1" Then
                Sumk.Image12.Visible = True
                
            End If
            If ovitam = "1" Then
                Sumk.Image11.Visible = True
                
            End If
            If osnatv = "1" Then
                Sumk.Image13.Visible = True
                
            End If
            If opalka = "1" Then
                Sumk.Image15.Visible = True
                Form11.Image4
            Else
            
            End If
End Sub
