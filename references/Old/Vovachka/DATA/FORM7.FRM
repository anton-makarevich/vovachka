VERSION 5.00
Begin VB.Form Form7 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   LinkTopic       =   "Form7"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form7.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer6 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   1800
      Top             =   0
   End
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   200
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   5000
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Interval        =   200
      Left            =   720
      Top             =   0
   End
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Interval        =   200
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   0
      Top             =   0
   End
   Begin VB.Label Label9 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   6360
      TabIndex        =   8
      Top             =   600
      Width           =   375
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   4095
      Left            =   6720
      TabIndex        =   7
      Top             =   0
      Width           =   495
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   5655
      Left            =   7200
      TabIndex        =   6
      Top             =   0
      Width           =   1095
   End
   Begin VB.Image Image5 
      Height          =   2610
      Left            =   2880
      Picture         =   "Form7.frx":91C1
      Top             =   960
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   1695
      Left            =   0
      TabIndex        =   5
      Top             =   4080
      Width           =   375
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   120
      Picture         =   "Form7.frx":B0C1
      Top             =   3960
      Width           =   645
   End
   Begin VB.Image Image1 
      Height          =   2370
      Left            =   2460
      Picture         =   "Form7.frx":DD9A
      Top             =   750
      Visible         =   0   'False
      Width           =   3810
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   855
      Left            =   120
      TabIndex        =   4
      Top             =   1920
      Width           =   495
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   495
      Left            =   1800
      TabIndex        =   3
      Top             =   120
      Width           =   2535
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   2655
      Left            =   720
      TabIndex        =   2
      Top             =   1200
      Width           =   1575
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   2295
      Left            =   2520
      TabIndex        =   1
      Top             =   840
      Width           =   3735
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   1695
      Left            =   360
      TabIndex        =   0
      Top             =   4080
      Width           =   6735
   End
End
Attribute VB_Name = "Form7"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
Private MentX As Integer
Private numk As Byte
Private VovX As Integer
Private Sub Form_KeyPress(KeyAscii As Integer)
    Select Case KeyAscii
        Case 50
            Main.ruka
        Case 51
            Main.Naga
        Case 52
            Main.Prad
        Case 53
            Main.Sumka
        Case 49
            Main.Voka
        Case 54
            Main.optc
    End Select
End Sub

Private Sub Form_Load()
    Image3.ZOrder (0)
End Sub

Private Sub Form_Paint()
    intro.fnam = 7
End Sub

Private Sub Image1_Click()
    If intro.klm = 3 Then
        MsgBox "Мая работа !!!"
            Else
            If intro.klm = 2 Then
                MsgBox "Не думаю, што я гэта парамантую"
            End If
    End If
End Sub

Private Sub Image3_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Я схапіў сябе за ..."
        Case 3
            MsgBox "Гэта ж Я!"
        Case 4
            intro.dsbol.Play DSBPLAY_DEFAULT
            Select Case intro.zdar
                Case 0
                    MsgBox "А-а-я-я-яй!!! Я стаў інвалідам"
                    intro.zdar = 1
                Case 1
                    MsgBox "А-а-я-я-яй!!! Мне зусім дрэнна"
                    intro.zdar = 2
                Case 2
                    intro.InitDMusic
                    intro.PlayMidi "5.mid"
                    MsgBox prompt:="Вовачка здзейсніў суіцыд", Title:="Канец гульні"
                    Opt.Unall2
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
            End Select
        Case 10
            MsgBox "Я не п'ю усякую дрэнь!!!"
        Case 7
            Sumk.Image7.Visible = False
            MsgBox "Вада, а не малако. Дзедава шмат лепш"
            intro.klm2 = 0
            intro.klm = 2
            Form7.MouseIcon = Main.Command2.Picture
            Main.Command7.Picture = LoadPicture("")
        Case 8
            Sumk.Image8.Visible = False
            MsgBox "Амерыканская атрута, але піць можна"
            intro.klm2 = 0
            intro.klm = 2
            Form7.MouseIcon = Main.Command2.Picture
            Main.Command7.Picture = LoadPicture("")
    End Select
End Sub

Private Sub Image5_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Мент!!! Трэба уцікаць"
        Case 2
            MsgBox "Думаю, што ў рукапашную шанцы невялікія"
        Case 10
            intro.dsalarm.Stop
            Timer5.Enabled = False
            Timer2.Enabled = False
            Timer3.Enabled = False
            Main.Command7.Picture = LoadPicture("")
            Sumk.Image10.Visible = False
            Form7.MouseIcon = Main.Command1.Picture
            intro.klm = 1
            MsgBox prompt:="Вось дзякуй я якраз шукаў дзе б выпіць", Title:="Мент"
    End Select
End Sub

Private Sub Label1_Click()
    If intro.klm = 3 Then
        MsgBox "Тратуар"
            Else
            If intro.klm = 2 Then
                MsgBox "Не думаю, што я змагу дастаць гэту пліту"
            End If
    End If
End Sub

Private Sub Label1_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 300
        VovY = Y + 4080
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label2_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Асперыны, вітаміны і... снатворнае"
        Case 2
            MsgBox "Каб усё гэта купіць, трэба увайсці ўнутр"
        Case 4
            MsgBox "Я запусціў малатком у вітрыну"
            intro.dsakno.Play DSBPLAY_DEFAULT
            Timer4.Enabled = True
            intro.klm2 = 0
            intro.klm = 2
            Form7.MouseIcon = Main.Command2.Picture
            Main.Command7.Picture = LoadPicture("")
            Sumk.Image2.Visible = False
            Image1.Visible = True
            Form9.Image4.Visible = True
            Image5.Left = 50
            Label2.Enabled = False
    End Select
End Sub

Private Sub Label3_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Уваход у аптэку"
        Case 2
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 1500
                VovY = 4000
                Timer2.Enabled = True
                Timer6.Enabled = True
                intro.klm = 20
                Form7.MouseIcon = Opt.Image2.Picture
    End Select
End Sub

Private Sub Label4_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Аптэка"
        Case 2
            MsgBox "Няма часу займацца альпінізмам"
    End Select
End Sub

Private Sub Label5_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Працуюць да сямі"
        Case 2
            MsgBox "Мне не трэба гэта паперка"
    End Select
End Sub

Private Sub Label6_Click()
    If intro.klm = 3 Then
        MsgBox "Тратуар"
    Else
        If intro.klm = 2 Then
            MsgBox "Не думаю, што я змагу дастаць гэту пліту"
        Else
            If intro.klm = 1 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 300
                VovY = 5000
                Timer2.Enabled = True
                Timer1.Enabled = True
                intro.klm = 20
                Form7.MouseIcon = Opt.Image2.Picture
            End If
        End If
    End If
End Sub

Private Sub Label7_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Нейкі здаровы будынак"
        Case 2
            MsgBox "Гэту сценку я буду разбіраць год 40"
    End Select
End Sub

Private Sub Label8_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Нейкі здаровы будынак"
        Case 2
            MsgBox "Гэту сценку я буду разбіраць год 40"
    End Select
End Sub

Private Sub Label9_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Нейкі здаровы будынак"
        Case 2
            MsgBox "Гэту сценку я буду разбіраць год 40"
    End Select
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer1.Enabled = False
        intro.klm = 1
        Form7.MouseIcon = Main.Command1.Picture
        Form6.MouseIcon = Main.Command1.Picture
        Form6.Show
        Hide
    End If
End Sub

Private Sub Timer2_Timer()
    If Image3.Left + 0.5 * Image3.Width > VovX Then
        Image3.Left = Image3.Left - 100
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image1.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image2.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image3.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image4.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image5.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Image3.Left = Image3.Left + 100
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image6.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image7.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image8.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image9.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image10.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Image3.Left + 0.5 * Image3.Width - VovX < 101 And Image3.Left + 0.5 * Image3.Width - VovX > -101 Then
        Image3.Left = VovX - 0.5 * Image3.Width
        Timer2.Enabled = False
        Timer3.Enabled = True
    End If
End Sub

Private Sub Timer3_Timer()
    If Image3.Top + 0.9 * Image3.Height > VovY Then
        Image3.Top = Image3.Top - 60
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image11.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image12.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image13.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image14.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image15.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    Else
        Image3.Top = Image3.Top + 60
        If intro.cnum = 0 Then
            Image3.Picture = intro.Image16.Picture
            intro.cnum = intro.cnum + 1
        Else
            If intro.cnum = 1 Then
                Image3.Picture = intro.Image17.Picture
                intro.cnum = intro.cnum + 1
            Else
                If intro.cnum = 2 Then
                    Image3.Picture = intro.Image18.Picture
                    intro.cnum = intro.cnum + 1
                Else
                    If intro.cnum = 3 Then
                        intro.dskrok.Play DSBPLAY_DEFAULT
                        Image3.Picture = intro.Image19.Picture
                        intro.cnum = intro.cnum + 1
                    Else
                        If intro.cnum = 4 Then
                            Image3.Picture = intro.Image20.Picture
                            intro.cnum = 0
                        End If
                    End If
                End If
            End If
        End If
    End If
    If Image3.Top + 0.9 * Image3.Height - VovY < 75 And Image3.Top + 0.9 * Image3.Height - VovY > -75 Then
        Image3.Top = VovY - 0.9 * Image3.Height
        Image3.Picture = intro.Image21.Picture
        Timer3.Enabled = False
    End If
End Sub

Private Sub Timer4_Timer()
    'Image5.Left = 50
    Image5.Top = 2880
    Image5.Visible = True
    intro.dsalarm.Play DSBPLAY_LOOPING
    intro.dsment.Play DSBPLAY_DEFAULT
    Timer4.Enabled = False
    Timer5.Enabled = True
    Form6.Timer5.Enabled = False
    Form8.Image5.Visible = False
    Form9.Image5.Visible = False
    numk = 2
End Sub

Private Sub Timer5_Timer()
    Timer5.Interval = Opt.Slider1.Value
    MentX = Image3.Left
    Timer4.Enabled = False
    Select Case intro.fnam
        Case 7
            If Image5.Left > MentX Then
                Image5.Left = Image5.Left - 100
                Select Case numk
                    Case 1
                        Image5.Picture = intro.Image22.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 2
                        Image5.Picture = intro.Image23.Picture
                        numk = numk + 1
                    Case 3
                        Image5.Picture = intro.Image24.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 4
                        Image5.Picture = intro.Image25.Picture
                        numk = numk + 1
                    Case 5
                        Image5.Picture = intro.Image26.Picture
                        numk = 1
                End Select
            Else
                Image5.Left = Image5.Left + 100
                Select Case numk
                    Case 1
                        Image5.Picture = intro.Image22.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 2
                        Image5.Picture = intro.Image23.Picture
                        numk = numk + 1
                    Case 3
                        Image5.Picture = intro.Image24.Picture
                        intro.dsmkrok.Play DSBPLAY_DEFAULT
                        numk = numk + 1
                    Case 4
                        Image5.Picture = intro.Image25.Picture
                        numk = numk + 1
                    Case 5
                        Image5.Picture = intro.Image26.Picture
                        numk = 1
                End Select
            End If
            If Image5.Left - MentX < 101 And Image5.Left - MentX > -101 Then
                intro.dsalarm.Stop
                intro.InitDMusic
                intro.PlayMidi "5.mid"
                Timer2.Enabled = False
                Timer3.Enabled = False
                Timer5.Enabled = False
                Form5.Timer5.Enabled = False
                MsgBox prompt:="Наступныя 15 сутак Вовачка правядзе у пастарунку", Title:="Канец гульні"
                Opt.Unall2
                Unload Sumk
                Opt.Show
                Opt.Ispl = 0
            End If
        Case 6
            Form6.Timer4.Interval = 1000
            Form6.Timer4.Enabled = True
            Form6.Image5.Left = 7500
            Timer5.Enabled = False
        Case 9
            Form9.Timer4.Interval = 1500
            Form9.Timer4.Enabled = True
            Form9.Image5.Left = 7500
            Timer5.Enabled = False
        Case 8
            Form8.Timer4.Interval = 50
            Form8.Timer4.Enabled = True
            Form8.Image5.Left = 7500
            Timer5.Enabled = False
    End Select
End Sub

Private Sub Timer6_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsdver.Play DSBPLAY_DEFAULT
        Timer6.Enabled = False
        intro.klm = 2
        Form9.MouseIcon = Main.Command2.Picture
        Form7.MouseIcon = Main.Command2.Picture
        Form9.Show
        Hide
    End If
End Sub
