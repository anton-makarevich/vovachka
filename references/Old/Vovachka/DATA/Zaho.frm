VERSION 5.00
Begin VB.Form Zaho 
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
      BackColor       =   &H8000000A&
      Caption         =   "Захоўванне"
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
         Caption         =   "Пуста"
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
         Caption         =   "Пуста"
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
         Caption         =   "Пуста"
         ForeColor       =   &H80000008&
         Height          =   255
         Left            =   480
         TabIndex        =   1
         Top             =   720
         Width           =   3735
      End
   End
End
Attribute VB_Name = "Zaho"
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
    Dim nazv As String
    Dim dat As String
    Dim hut As String
    Dim guk As String
    Dim muz As String
    Dim klm As String
    Dim klm2 As String
    Dim olis As String
    Dim omol As String
    Dim okas As String
    Dim oklu As String
    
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
    
    Dim chas As String
    Dim lamp As String
    Dim dver As String
    Dim zdar As String
    Dim score As String
    Dim akn1 As String
    Dim akn2 As String
    Dim akn3 As String
    Dim vitr1 As String
    Dim vitr2 As String
    
    'act 3
        
    
    Dim tm5 As String
    Dim Mx As String
    Dim Ment5 As String
    Dim leve As String
    
 
Private Sub Command1_Click()
    Hide
    Opt.SetFocus
End Sub

Private Sub Form_Load()
    Dim slot1 As String
    Dim slot2 As String
    Dim slot3 As String
    slot1 = GetSetting(App.Title, "Saves", "slot1", "Пуста")
    slot2 = GetSetting(App.Title, "Saves", "slot2", "Пуста")
    slot3 = GetSetting(App.Title, "Saves", "slot3", "Пуста")
    Zaho.Label1.Caption = slot1
    Zaho.Label2.Caption = slot2
    Zaho.Label3.Caption = slot3
End Sub





Private Sub Label2_Click()
    'DeleteSetting App.Title, "Slot2"
    
    Saves
    
    SaveToReg ("slot1")
    
    chas = CStr(Time)
    dat = CStr(Date)
    nazv = leve & "Захавана " & dat & " ў " & chas
    Label2.Caption = nazv
End Sub

Private Sub Label1_Click()
    'DeleteSetting App.Title, "Slot1"
    
    Saves
    
    SaveToReg ("slot2")
    
    chas = CStr(Time)
    dat = CStr(Date)
    nazv = leve & "Захавана " & dat & " ў " & chas
    Label1.Caption = nazv
End Sub

Private Sub Label3_Click()
    'DeleteSetting App.Title, "Slot3"
      
    Saves
    
    SaveToReg ("slot3")
    
    chas = CStr(Time)
    dat = CStr(Date)
    nazv = leve & "Захавана " & dat & " ў " & chas
    Label3.Caption = nazv
End Sub
Private Sub SaveToReg(slot As String)
    SaveSetting App.Title, slot, "fnam", fnam
    SaveSetting App.Title, slot, "Vx", Vx
    SaveSetting App.Title, slot, "Vy", Vy
    SaveSetting App.Title, slot, "sumk", osumk
    SaveSetting App.Title, slot, "scau", scau
    SaveSetting App.Title, slot, "hut", hut
    SaveSetting App.Title, slot, "guk", guk
    SaveSetting App.Title, slot, "muz", muz
    SaveSetting App.Title, slot, "klm", klm
    SaveSetting App.Title, slot, "klm2", klm2
    SaveSetting App.Title, slot, "list", olis
    SaveSetting App.Title, slot, "mol", omol
    SaveSetting App.Title, slot, "kash", okas
    SaveSetting App.Title, slot, "kluch", oklu
    SaveSetting App.Title, slot, "lamp", lamp
    SaveSetting App.Title, slot, "dver", dver
    SaveSetting App.Title, slot, "zdar", zdar
    SaveSetting App.Title, slot, "akn1", akn1
    SaveSetting App.Title, slot, "akn2", akn2
    SaveSetting App.Title, slot, "akn3", akn3
    SaveSetting App.Title, slot, "tm5", tm5
    SaveSetting App.Title, slot, "Ment5", Ment5
    SaveSetting App.Title, slot, "Mx", Mx
    SaveSetting App.Title, slot, "Grosh", grosh
    SaveSetting App.Title, slot, "Score", score
    SaveSetting App.Title, slot, "palka", opalka
    SaveSetting App.Title, slot, "kaubasa", okaubasa
    SaveSetting App.Title, slot, "asper", oasper
    SaveSetting App.Title, slot, "snatv", osnatv
    SaveSetting App.Title, slot, "baton", obaton
    SaveSetting App.Title, slot, "vitam", ovitam
    SaveSetting App.Title, slot, "cola", ocola
    SaveSetting App.Title, slot, "alov", oalov
    SaveSetting App.Title, slot, "vodka", ovodka
    SaveSetting App.Title, slot, "hleb", ohleb
    SaveSetting App.Title, slot, "malako", omalako
    
End Sub
Public Sub Saves()
    fnam = CStr(intro.fnam)
    score = CStr(intro.score)
    grosh = CStr(Sumk.grosh)
    Select Case intro.fnam
        Case 1
            Vx = CStr(Form1.Image3.Left)
            Vy = CStr(Form1.Image3.Top)
            leve = "Прыхожка. "
            If Form3.Picture1.Visible = True Then
                dver = "1"
            Else
                dver = "2"
            End If
            If Form2.Image2.Visible = True Then
                lamp = "1"
            Else
                lamp = "2"
            End If
            If Form1.Image2.Visible = False Then
                olis = "1"
            Else
                olis = "2"
            End If
            
            If Form2.Image1.Visible = False Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Form3.Image2.Visible = False Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form3.Image1.Visible = False Then
                oklu = "1"
            Else
                oklu = "2"
            End If
        Case 2
            Vx = CStr(Form2.Image3.Left)
            Vy = CStr(Form2.Image3.Top)
            leve = "Мой пакой. "
            If Form3.Picture1.Visible = True Then
                dver = "1"
            Else
                dver = "2"
            End If
            
            If Form2.Image2.Visible = True Then
                lamp = "1"
            Else
                lamp = "2"
            End If
            If Form1.Image2.Visible = False Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Form2.Image1.Visible = False Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Form3.Image2.Visible = False Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form3.Image1.Visible = False Then
                oklu = "1"
            Else
                oklu = "2"
            End If
        Case 3
            Vx = CStr(Form3.Image3.Left)
            Vy = CStr(Form3.Image3.Top)
            leve = "Зала. "
            If Form3.Picture1.Visible = True Then
                dver = "1"
            Else
                dver = "2"
            End If
            If Form2.Image2.Visible = True Then
                lamp = "1"
            Else
                lamp = "2"
            End If
            If Form1.Image2.Visible = False Then
                olis = "1"
            Else
                olis = "2"
            End If
            
            If Form2.Image1.Visible = False Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Form3.Image2.Visible = False Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form3.Image1.Visible = False Then
                oklu = "1"
            Else
                oklu = "2"
            End If
        Case 4
            Vx = CStr(Form4.Image3.Left)
            Vy = CStr(Form4.Image3.Top)
            leve = "Калідор. "
            If Form3.Picture1.Visible = True Then
                dver = "1"
            Else
                dver = "2"
            End If
            If Form2.Image2.Visible = True Then
                lamp = "1"
            Else
                lamp = "2"
            End If
            
            If Form1.Image2.Visible = False Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Form2.Image1.Visible = False Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Form3.Image2.Visible = False Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form3.Image1.Visible = False Then
                oklu = "1"
            Else
                oklu = "2"
            End If
        Case 5
            Vx = CStr(Form5.Image3.Left)
            Vy = CStr(Form5.Image3.Top)
            leve = "Вуліца. "
            If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form5.Image1.Visible = True Then
                akn1 = "1"
            Else
                akn1 = "2"
            End If
            If Form5.Image2.Visible = True Then
                akn2 = "1"
            Else
                akn2 = "2"
            End If
            If Form5.Image4.Visible = True Then
                akn3 = "1"
            Else
                akn3 = "2"
            End If
            If Form5.Timer4.Enabled = True Then
                tm5 = "1"
            Else
                tm5 = "2"
            End If
            If Form5.Timer5.Enabled = True Then
                Ment5 = "1"
                Mx = CStr(Form5.Image5.Left)
            Else
                Ment5 = "2"
            End If
            
            
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            
            If Form6.Image2.Visible = True Then
                vitr1 = "1"
            Else
                vitr1 = "2"
            End If
            If Form7.Image1.Visible = True Then
                vitr2 = "1"
            Else
                vitr2 = "2"
            End If
        Case 6
            Vx = CStr(Form6.Image3.Left)
            Vy = CStr(Form6.Image3.Top)
            leve = "Каля крамы. "
            If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
            
            
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            
            If Form5.Image1.Visible = True Then
                akn1 = "1"
            Else
                akn1 = "2"
            End If
            If Form5.Image2.Visible = True Then
                akn2 = "1"
            Else
                akn2 = "2"
            End If
            If Form5.Image4.Visible = True Then
                akn3 = "1"
            Else
                akn3 = "2"
            End If
            If Form6.Timer4.Enabled = True Then
                tm5 = "1"
            Else
                tm5 = "2"
            End If
            If Form6.Timer5.Enabled = True Then
                Ment5 = "1"
                Mx = CStr(Form6.Image5.Left)
            Else
                Ment5 = "2"
            End If
            If Form6.Image2.Visible = True Then
                vitr1 = "1"
            Else
                vitr1 = "2"
            End If
            If Form7.Image1.Visible = True Then
                vitr2 = "1"
            Else
                vitr2 = "2"
            End If
        Case 7
            Vx = CStr(Form7.Image3.Left)
            Vy = CStr(Form7.Image3.Top)
            leve = "Каля аптэкі. "
            If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form5.Image1.Visible = True Then
                akn1 = "1"
            Else
                akn1 = "2"
            End If
            If Form5.Image2.Visible = True Then
                akn2 = "1"
            Else
                akn2 = "2"
            End If
            If Form5.Image4.Visible = True Then
                akn3 = "1"
            Else
                akn3 = "2"
            End If
            If Form7.Timer4.Enabled = True Then
                tm5 = "1"
            Else
                tm5 = "2"
            End If
            If Form7.Timer5.Enabled = True Then
                Ment5 = "1"
                Mx = CStr(Form7.Image5.Left)
            Else
                Ment5 = "2"
            End If
            
            
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            If Form6.Image2.Visible = True Then
                vitr1 = "1"
            Else
                vitr1 = "2"
            End If
            If Form7.Image1.Visible = True Then
                vitr2 = "1"
            Else
                vitr2 = "2"
            End If
        Case 8
            Vx = CStr(Form8.Image3.Left)
            Vy = CStr(Form8.Image3.Top)
            leve = "У краме. "
            If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form5.Image1.Visible = True Then
                akn1 = "1"
            Else
                akn1 = "2"
            End If
            If Form5.Image2.Visible = True Then
                akn2 = "1"
            Else
                akn2 = "2"
            End If
            If Form5.Image4.Visible = True Then
                akn3 = "1"
            Else
                akn3 = "2"
            End If
            If Form8.Timer4.Enabled = True Then
                tm5 = "1"
            Else
                tm5 = "2"
            End If
            If Form8.Timer5.Enabled = True Then
                Ment5 = "1"
                Mx = CStr(Form7.Image5.Left)
            Else
                Ment5 = "2"
            End If
            
            
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            If Form6.Image2.Visible = True Then
                vitr1 = "1"
            Else
                vitr1 = "2"
            End If
            If Form7.Image1.Visible = True Then
                vitr2 = "1"
            Else
                vitr2 = "2"
            End If
        Case 9
            Vx = CStr(Form9.Image3.Left)
            Vy = CStr(Form9.Image3.Top)
            leve = "У аптэцы. "
            If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form5.Image1.Visible = True Then
                akn1 = "1"
            Else
                akn1 = "2"
            End If
            If Form5.Image2.Visible = True Then
                akn2 = "1"
            Else
                akn2 = "2"
            End If
            If Form5.Image4.Visible = True Then
                akn3 = "1"
            Else
                akn3 = "2"
            End If
            If Form9.Timer4.Enabled = True Then
                tm5 = "1"
            Else
                tm5 = "2"
            End If
            If Form9.Timer5.Enabled = True Then
                Ment5 = "1"
                Mx = CStr(Form7.Image5.Left)
            Else
                Ment5 = "2"
            End If
            
            
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            If Form6.Image2.Visible = True Then
                vitr1 = "1"
            Else
                vitr1 = "2"
            End If
            If Form7.Image1.Visible = True Then
                vitr2 = "1"
            Else
                vitr2 = "2"
            End If
        Case 10
            Vx = CStr(Form10.Image3.Left)
            Vy = CStr(Form10.Image3.Top)
            leve = "На прыпынку. "
            If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
            If Form5.Image1.Visible = True Then
                akn1 = "1"
            Else
                akn1 = "2"
            End If
            If Form5.Image2.Visible = True Then
                akn2 = "1"
            Else
                akn2 = "2"
            End If
            If Form5.Image4.Visible = True Then
                akn3 = "1"
            Else
                akn3 = "2"
            End If
            If Form10.Timer4.Enabled = True Then
                tm5 = "1"
            Else
                tm5 = "2"
            End If
            If Form10.Timer5.Enabled = True Then
                Ment5 = "1"
                Mx = CStr(Form7.Image5.Left)
            Else
                Ment5 = "2"
            End If
            
           
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            If Form6.Image2.Visible = True Then
                vitr1 = "1"
            Else
                vitr1 = "2"
            End If
            If Form7.Image1.Visible = True Then
                vitr2 = "1"
            Else
                vitr2 = "2"
            End If
        Case 11
            Vx = CStr(Form11.Image3.Left)
            Vy = CStr(Form11.Image3.Top)
            leve = "У вёсцы. "
            SaveCommon3
        Case 12
            Vx = CStr(Form12.Image3.Left)
            Vy = CStr(Form12.Image3.Top)
            leve = "Каля Бекішаў. "
            SaveCommon3
        Case 13
            Vx = CStr(Form13.Image3.Left)
            Vy = CStr(Form13.Image3.Top)
            leve = "У дзеда. "
            SaveCommon3
    End Select
    klm = CStr(intro.klm)
    klm2 = CStr(intro.klm2)
    
    score = CStr(intro.score)
    zdar = CStr(intro.zdar)
    osumk = CStr(intro.osumk)
    scau = CStr(intro.scau)
    hut = CStr(Opt.Slider1.Value)
    guk = CStr(Opt.Slider2.Value)
    muz = CStr(Opt.Check1.Value)
End Sub

Private Sub SaveCommon3()
    If Sumk.Image1.Visible = True Then
                olis = "1"
            Else
                olis = "2"
            End If
            If Sumk.Image2.Visible = True Then
                omol = "1"
            Else
                omol = "2"
            End If
            If Sumk.Image3.Visible = True Then
                okas = "1"
            Else
                okas = "2"
            End If
                       
           
            If Sumk.Image5.Visible = True Then
                ohleb = "1"
            Else
                ohleb = "2"
            End If
            If Sumk.Image9.Visible = True Then
                okaubasa = "1"
            Else
                okaubasa = "2"
            End If
            If Sumk.Image13.Visible = True Then
                osnatv = "1"
            Else
                osnatv = "2"
            End If
            If Sumk.Image7.Visible = True Then
                omalako = "1"
            Else
                omalako = "2"
            End If
            If Sumk.Image8.Visible = True Then
                ocola = "1"
            Else
                ocola = "2"
            End If
            If Sumk.Image6.Visible = True Then
                obaton = "1"
            Else
                obaton = "2"
            End If
            If Sumk.Image10.Visible = True Then
                ovodka = "1"
            Else
                ovodka = "2"
            End If
            If Sumk.Image11.Visible = True Then
                ovitam = "1"
            Else
                ovitam = "2"
            End If
            If Sumk.Image12.Visible = True Then
                oasper = "1"
            Else
                oasper = "2"
            End If
            
            If Sumk.Image15.Visible = True Then
                opalka = "1"
            Else
                opalka = "2"
            End If
            
End Sub

Sub autosave()
    
    SaveSetting App.Title, "Auto", "sumk", osumk
    SaveSetting App.Title, "Auto", "list", olis
    SaveSetting App.Title, "Auto", "mol", omol
    SaveSetting App.Title, "Auto", "kash", okas
    SaveSetting App.Title, "Auto", "kluch", oklu
    SaveSetting App.Title, "Auto", "Grosh", grosh
    SaveSetting App.Title, "Auto", "Score", score
    
End Sub


