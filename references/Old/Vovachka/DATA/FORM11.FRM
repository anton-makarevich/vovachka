VERSION 5.00
Begin VB.Form Form11 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   LinkTopic       =   "Form11"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form11.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer14 
      Enabled         =   0   'False
      Interval        =   10000
      Left            =   4680
      Top             =   0
   End
   Begin VB.Timer Timer13 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   4320
      Top             =   0
   End
   Begin VB.Timer Timer12 
      Enabled         =   0   'False
      Interval        =   50
      Left            =   3960
      Top             =   0
   End
   Begin VB.Timer Timer11 
      Enabled         =   0   'False
      Interval        =   40
      Left            =   3600
      Top             =   0
   End
   Begin VB.Timer Timer10 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   3240
      Top             =   0
   End
   Begin VB.Timer Timer9 
      Enabled         =   0   'False
      Interval        =   40
      Left            =   2880
      Top             =   0
   End
   Begin VB.Timer Timer8 
      Enabled         =   0   'False
      Interval        =   40
      Left            =   2520
      Top             =   0
   End
   Begin VB.Timer Timer7 
      Interval        =   5000
      Left            =   2160
      Top             =   0
   End
   Begin VB.Timer Timer6 
      Interval        =   1500
      Left            =   1800
      Top             =   0
   End
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   720
      Top             =   0
   End
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Interval        =   500
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Interval        =   500
      Left            =   0
      Top             =   0
   End
   Begin VB.Image Image4 
      Height          =   690
      Left            =   7920
      Picture         =   "Form11.frx":BE0A
      Top             =   4680
      Visible         =   0   'False
      Width           =   1635
   End
   Begin VB.Label Label14 
      BackStyle       =   0  'Transparent
      Height          =   1335
      Left            =   1560
      TabIndex        =   13
      Top             =   2400
      Width           =   495
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   4200
      Picture         =   "Form11.frx":E786
      Top             =   4320
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image2 
      Height          =   165
      Left            =   1560
      Picture         =   "Form11.frx":1145F
      Top             =   3960
      Width           =   1455
   End
   Begin VB.Image Image1 
      Height          =   3465
      Left            =   5400
      Picture         =   "Form11.frx":12B9C
      Top             =   5880
      Visible         =   0   'False
      Width           =   7425
   End
   Begin VB.Label Label13 
      BackStyle       =   0  'Transparent
      Height          =   1815
      Left            =   7680
      TabIndex        =   12
      Top             =   360
      Width           =   615
   End
   Begin VB.Label Label12 
      BackStyle       =   0  'Transparent
      Height          =   495
      Left            =   2640
      TabIndex        =   11
      Top             =   1320
      Width           =   5055
   End
   Begin VB.Label Label11 
      BackStyle       =   0  'Transparent
      Height          =   495
      Left            =   0
      TabIndex        =   10
      Top             =   840
      Width           =   495
   End
   Begin VB.Label Label10 
      BackStyle       =   0  'Transparent
      Height          =   735
      Left            =   0
      TabIndex        =   9
      Top             =   1320
      Width           =   1815
   End
   Begin VB.Label Label9 
      BackStyle       =   0  'Transparent
      Height          =   375
      Left            =   0
      TabIndex        =   8
      Top             =   2040
      Width           =   1815
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   615
      Left            =   1800
      TabIndex        =   7
      Top             =   1800
      Width           =   6015
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Caption         =   "Дзед"
      Height          =   255
      Left            =   180
      TabIndex        =   6
      Top             =   2520
      Width           =   495
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Caption         =   "Бекiш"
      Height          =   255
      Left            =   7630
      TabIndex        =   5
      Top             =   2520
      Width           =   615
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Caption         =   "Варонi"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   24
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   495
      Left            =   3360
      TabIndex        =   4
      Top             =   2460
      Width           =   1575
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   0
      TabIndex        =   3
      Top             =   2400
      Width           =   8295
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   2175
      Left            =   0
      TabIndex        =   2
      Top             =   3840
      Width           =   375
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   2175
      Left            =   7920
      MousePointer    =   99  'Custom
      TabIndex        =   1
      Top             =   3840
      Width           =   375
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   2175
      Left            =   360
      TabIndex        =   0
      Top             =   3840
      Width           =   7575
   End
End
Attribute VB_Name = "Form11"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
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
    Image1.Left = 9000
    Image1.Top = 2640
    intro.InitDMusic
    intro.PlayMidi "3.mid"
    intro.klm = 20
    Form11.MouseIcon = Opt.Image2.Picture
End Sub

Private Sub Form_Paint()
    intro.fnam = 11
    Image1.ZOrder (0)
End Sub

Private Sub Image2_Click()
    Select Case intro.klm
        Case 2
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = 1500
                    VovY = 4320
                    Timer2.Enabled = True
                    Timer8.Enabled = True
                    intro.klm = 20
                    Form11.MouseIcon = Opt.Image2.Picture
            
        Case 3
            MsgBox "Выламаная палка"
    End Select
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
                    Opt.Unall3
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
                
            End Select
          Case 15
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
                    Opt.Unall3
                    Unload Sumk
                    Opt.Show
                    Opt.Ispl = 0
                
            End Select
    End Select
End Sub

Private Sub Image4_Click()
    Select Case intro.klm
            Case 2
                MsgBox "Адкусiць з локцем"
            Case 3
                MsgBox "Яна бяжыць на МЯНЕ"
            Case 4
                MsgBox "Сука увярнулася ад майго малатка"
                Form11.MouseIcon = Main.Command2.Picture
                Main.Command7.Picture = LoadPicture("")
                Sumk.Image2.Visible = False
            Case 15
                If Timer14.Enabled = False Then
                    MsgBox "Я не патраплю - яна бяжаць так хутка"
                Else
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = Image2.Left
                    VovY = Image2.Top + 150
                    Timer2.Enabled = True
                    Timer13.Enabled = True
                    intro.klm = 20
                    Form11.MouseIcon = Opt.Image2.Picture
                End If
            Case 1
                MsgBox "Не думаю, што заб'ю яе, нагой, хутчэй застануся без @#$"
            Case 9
                If Sumk.son = 1 Then
                    Form12.Timer5.Enabled = False
                    Timer12.Enabled = False
                    MsgBox "Зхоршы палку ""усыпляючай"" калбасы сука заснула на месцы, але, магчыма, не надоуга"
                    Timer14.Enabled = True
                Else
                    MsgBox "Зжорла палку калбасы, а яшчэ i мяне зжарэ"
                End If
        End Select
End Sub

Private Sub Label1_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
            Else
            If intro.klm = 2 Then
                MsgBox "Па карощему гащну руками ляп..."
            End If
    End If
End Sub

Private Sub Label1_MouseDown(Button As Integer, Shift As Integer, X As Single, Y As Single)
    If intro.klm = 1 Then
        Timer2.Interval = Opt.Slider1.Value
        Timer3.Interval = Opt.Slider1.Value
        Timer3.Enabled = False
        VovX = X + 300
        VovY = Y + 3980
        Timer2.Enabled = True
    End If
End Sub

Private Sub Label10_Click()
    Select Case intro.klm
        Case 1
            MsgBox "У кустах сядзiць Антон са стрэльбай и страляе усiх..."
        Case 3
            MsgBox "Антэк-Гура!!!"
    End Select
End Sub

Private Sub Label11_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Калi звалюся - "
        Case 3
            MsgBox "Чорная вежа Антэк-Гурская"
    End Select
End Sub

Private Sub Label12_Click()
    Select Case intro.klm
        Case 1
            MsgBox "Суку я можа i заб'ю, а вось ваука..."
        Case 3
            MsgBox "Там могуць быць не толькi сукi, але i ваучыцы"
    End Select
End Sub

Private Sub Label13_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Я - ВОВАЧКА, а не малпа"
        Case 3
            MsgBox "Бекiшава Груша"
    End Select
End Sub

Private Sub Label14_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Не палезу я на поле"
        Case 3
            MsgBox "Вандалы вырвалi штанкет"
    End Select
End Sub

Private Sub Label2_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
    Else
        If intro.klm = 2 Then
            MsgBox "Мне не трэба пясок"
        Else
            If intro.klm = 1 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 8000
                VovY = 5000
                Timer2.Enabled = True
                Timer9.Enabled = True
                intro.klm = 20
                Form11.MouseIcon = Opt.Image2.Picture
            End If
        End If
    End If
End Sub

Private Sub Label3_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
    Else
        If intro.klm = 2 Then
            MsgBox "Мне не трэба пясок"
        Else
            If intro.klm = 1 Then
                Timer2.Interval = Opt.Slider1.Value
                Timer3.Interval = Opt.Slider1.Value
                VovX = 230
                VovY = 5000
                Timer2.Enabled = True
                Timer11.Enabled = True
                intro.klm = 20
                Form11.MouseIcon = Opt.Image2.Picture
            End If
        End If
    End If
End Sub

Private Sub Label4_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Не думаю, што адарву гэту штанкецiну"
        Case 3
            MsgBox "Вясковы плот"
    End Select
End Sub

Private Sub Label5_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Ну вось я i прыехау. Прытым САМ!!!"
    End Select
End Sub

Private Sub Label6_Click()
    Select Case intro.klm
        Case 3
            MsgBox "Дарога да Бекiша"
    End Select
End Sub

Private Sub Label7_Click()
    Select Case intro.klm
        
        Case 3
            MsgBox "Дарога да дзеда"
    End Select
End Sub

Private Sub Label8_Click()
    Select Case intro.klm
        Case 1
            MsgBox "Не пайду гуляць на поле"
        Case 3
            MsgBox "Палi, палi..."
    End Select
End Sub

Private Sub Label9_Click()
    Select Case intro.klm
        Case 1
            MsgBox "Не пайду гуляць на поле"
        Case 3
            MsgBox "Палi, палi..."
    End Select
End Sub

Private Sub Timer1_Timer()
    Timer1.Interval = Opt.Slider1.Value
        
        Image1.Visible = True
            If Image1.Left > 500 Then
                intro.dsaede.Play DSBPLAY_LOOPING
                Image1.Left = Image1.Left - 100
            Else
                Timer4.Interval = 5000
                intro.dsaede.Stop
                intro.dsastop.Play DSBPLAY_LOOPING
                Timer4.Enabled = True
                Timer1.Enabled = False
            End If
End Sub

Private Sub Timer10_Timer()
    Timer10.Enabled = False
    Form12.Image2.Picture = intro.Image34.Picture
End Sub

Private Sub Timer11_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer11.Enabled = False
        intro.klm = 1
        Form11.MouseIcon = Main.Command1.Picture
        Form13.MouseIcon = Main.Command1.Picture
        Form13.Show
        Hide
    End If
End Sub

Private Sub Timer12_Timer()
    Timer12.Interval = Opt.Slider1.Value + 30
    
        If Image4.Left > Image3.Left - 150 Then
            Image4.Left = Image4.Left - 400
            Select Case numk
                Case 1
                    Image4.Picture = intro.Image31.Picture
                    numk = numk + 1
                    intro.dssukaa.Play DSBPLAY_DEFAULT
                Case 2
                    Image4.Picture = intro.Image32.Picture
                    numk = numk + 1
                Case 3
                    Image4.Picture = intro.Image33.Picture
                    numk = 1
                    intro.dssukar.Play DSBPLAY_DEFAULT
            End Select
        Else
            MsgBox "gatou"
            Opt.Unall3
            Unload Me
            zagr3.Show
        End If
End Sub

Private Sub Timer13_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dssukaz.Play DSBPLAY_DEFAULT
        Form12.Timer5.Enabled = False
        Timer12.Enabled = False
        Form12.Timer7.Enabled = False
        Timer13.Enabled = False
        Form12.Timer8.Enabled = False
        Timer14.Enabled = False
        Timer6.Enabled = False
        Form12.zdoh = 1
        intro.klm = 1
        Form11.MouseIcon = Main.Command1.Picture
        MsgBox "Сучыны мазгi размазаны па пяску, а я магу iсцi да дзеда з бабай, яны будуць задаволены"
    End If
End Sub

Private Sub Timer14_Timer()
    MsgBox "Cука нечвкана праснулася - цяпер мне поуны п@#$%ц"
    Form12.Timer8.Enabled = False
    Timer14.Enabled = False
    Form12.Timer5.Enabled = True
    Timer12.Enabled = True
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
    Timer5.Enabled = True
    Image3.Visible = True
    Timer4.Enabled = False
End Sub

Private Sub Timer5_Timer()
    Timer5.Interval = Opt.Slider1.Value
            If Image1.Left > -8000 Then
                intro.dsastop.Stop
                intro.dsaede.Play DSBPLAY_LOOPING
                Image1.Left = Image1.Left - 100
            Else
                Timer5.Enabled = False
                intro.dsaede.Stop
                Main.Show
                Main.Visible = True
                Image1.Visible = False
                intro.klm = 2
                Form11.MouseIcon = Main.Command2.Picture
            End If
End Sub

Private Sub Timer6_Timer()
    intro.dssuka.Play DSBPLAY_DEFAULT
    Timer10.Enabled = True
    Form12.Image2.Picture = intro.Image27.Picture
End Sub

Private Sub Timer7_Timer()
    intro.dssukar.Play DSBPLAY_DEFAULT
End Sub

Private Sub Timer8_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dsitem.Play DSBPLAY_DEFAULT
        Timer8.Enabled = False
        intro.klm = 2
        Form11.MouseIcon = Main.Command2.Picture
        Sumk.Image15.Visible = True
        Form11.Image2.Visible = False
    End If
End Sub

Private Sub Timer9_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer9.Enabled = False
        intro.klm = 1
        Form11.MouseIcon = Main.Command1.Picture
        Form12.MouseIcon = Main.Command1.Picture
        Form12.Show
        Hide
    End If
End Sub
