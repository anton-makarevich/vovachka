VERSION 5.00
Begin VB.Form Form12 
   BorderStyle     =   1  'Fixed Single
   Caption         =   "Вовачка"
   ClientHeight    =   6000
   ClientLeft      =   45
   ClientTop       =   330
   ClientWidth     =   8265
   ControlBox      =   0   'False
   LinkTopic       =   "Form12"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   MousePointer    =   99  'Custom
   Moveable        =   0   'False
   Picture         =   "Form12.frx":0000
   ScaleHeight     =   6000
   ScaleWidth      =   8265
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer8 
      Enabled         =   0   'False
      Interval        =   20000
      Left            =   2520
      Top             =   0
   End
   Begin VB.Timer Timer7 
      Enabled         =   0   'False
      Interval        =   40
      Left            =   2160
      Top             =   0
   End
   Begin VB.Timer Timer6 
      Enabled         =   0   'False
      Interval        =   10000
      Left            =   1800
      Top             =   0
   End
   Begin VB.Timer Timer5 
      Enabled         =   0   'False
      Interval        =   45
      Left            =   1440
      Top             =   0
   End
   Begin VB.Timer Timer4 
      Interval        =   250
      Left            =   1080
      Top             =   0
   End
   Begin VB.Timer Timer3 
      Enabled         =   0   'False
      Interval        =   400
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
      Enabled         =   0   'False
      Interval        =   40
      Left            =   0
      Top             =   0
   End
   Begin VB.Label Label10 
      BackStyle       =   0  'Transparent
      Caption         =   "Бекiш"
      Height          =   255
      Left            =   120
      TabIndex        =   9
      Top             =   2560
      Width           =   615
   End
   Begin VB.Image Image6 
      Height          =   570
      Left            =   6240
      Picture         =   "Form12.frx":24880
      Top             =   0
      Visible         =   0   'False
      Width           =   660
   End
   Begin VB.Image Image5 
      Height          =   570
      Left            =   6840
      Picture         =   "Form12.frx":265B8
      Top             =   0
      Visible         =   0   'False
      Width           =   660
   End
   Begin VB.Image Image4 
      Height          =   570
      Left            =   7560
      Picture         =   "Form12.frx":2828B
      Top             =   0
      Visible         =   0   'False
      Width           =   660
   End
   Begin VB.Image Image2 
      Height          =   795
      Left            =   6960
      Picture         =   "Form12.frx":29E13
      Top             =   2880
      Width           =   495
   End
   Begin VB.Image Image1 
      Height          =   570
      Left            =   3940
      Picture         =   "Form12.frx":2BE14
      Top             =   170
      Visible         =   0   'False
      Width           =   660
   End
   Begin VB.Image Image3 
      Height          =   1245
      Left            =   0
      Picture         =   "Form12.frx":2D99C
      Top             =   4080
      Width           =   645
   End
   Begin VB.Label Label9 
      BackStyle       =   0  'Transparent
      Height          =   2055
      Left            =   0
      TabIndex        =   8
      Top             =   3960
      Width           =   375
   End
   Begin VB.Label Label8 
      BackStyle       =   0  'Transparent
      Height          =   1575
      Left            =   5880
      TabIndex        =   7
      Top             =   600
      Width           =   2415
   End
   Begin VB.Label Label7 
      BackStyle       =   0  'Transparent
      Height          =   375
      Left            =   6720
      TabIndex        =   6
      Top             =   2160
      Width           =   1575
   End
   Begin VB.Label Label6 
      BackStyle       =   0  'Transparent
      Height          =   1095
      Left            =   3600
      TabIndex        =   5
      Top             =   720
      Width           =   975
   End
   Begin VB.Label Label5 
      BackStyle       =   0  'Transparent
      Height          =   2175
      Left            =   120
      TabIndex        =   4
      Top             =   120
      Width           =   2175
   End
   Begin VB.Label Label4 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   0
      TabIndex        =   3
      Top             =   2400
      Width           =   1815
   End
   Begin VB.Label Label3 
      BackStyle       =   0  'Transparent
      Height          =   1935
      Left            =   1680
      TabIndex        =   2
      Top             =   2160
      Width           =   4815
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Height          =   1455
      Left            =   6600
      TabIndex        =   1
      Top             =   2520
      Width           =   975
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Height          =   2055
      Left            =   360
      TabIndex        =   0
      Top             =   3960
      Width           =   7695
   End
End
Attribute VB_Name = "Form12"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Private VovY As Integer
Private Dym As Byte
Public zdoh As Byte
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
    Dym = 0
    numk = 1
End Sub

Private Sub Form_Paint()
    intro.fnam = 12
    If Image3.Left > 2000 And zdoh = 0 Then
        Timer6.Enabled = True
    End If
End Sub
    
Private Sub Image1_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Злавiць дымок? Няма праблемаў (калi звар'яцею)"
        Case 3
            MsgBox "Галя смажыць Яся"
    End Select
End Sub

Private Sub Image2_Click()
    If Timer5.Enabled = False And Timer8.Enabled = False Then
        Select Case intro.klm
            Case 2
                MsgBox "Адкусiць з локцем"
            Case 3
                MsgBox "Вось i cука, галодная i злая"
            Case 4
                MsgBox "За надта далека..."
            Case 15
                MsgBox "За надта далека..."
            Case 1
                MsgBox "Не думаю, што заб'ю яе, нагой, хутчэй застануся без @#$"
        End Select
    Else
        Select Case intro.klm
            Case 2
                MsgBox "Адкусiць з локцем"
            Case 3
                MsgBox "Яна бяжыць на МЯНЕ"
            Case 4
                MsgBox "Сука увярнулася ад майго малатка"
                Form12.MouseIcon = Main.Command2.Picture
                Main.Command7.Picture = LoadPicture("")
                Sumk.Image2.Visible = False
            Case 15
                If Timer8.Enabled = False Then
                    MsgBox "Я не патраплю - яна бяжаць так хутка"
                Else
                    Timer2.Interval = Opt.Slider1.Value
                    Timer3.Interval = Opt.Slider1.Value
                    VovX = Image2.Left
                    VovY = Image2.Top + 150
                    Timer2.Enabled = True
                    Timer7.Enabled = True
                    intro.klm = 20
                    Form12.MouseIcon = Opt.Image2.Picture
                End If
            Case 1
                MsgBox "Не думаю, што заб'ю яе, нагой, хутчэй застануся без пiпеткi"
            Case 9
                If Sumk.son = 1 Then
                    Timer5.Enabled = False
                    MsgBox "Зжоршы палку ""усыпляючай"" калбасы сука заснула на месцы, але, магчыма, не надоуга"
                    Main.Command7.Picture = LoadPicture("")
                    Sumk.Image9.Visible = False
                    Timer8.Enabled = True
                Else
                    MsgBox "Зжорла палку калбасы, а яшчэ i мяне зжарэ"
                End If
        End Select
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

Private Sub Label1_Click()
    If intro.klm = 3 Then
        MsgBox "Дарожка"
            Else
            If intro.klm = 2 Then
                MsgBox "Мне не трэба пясок"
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

Private Sub Label2_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Не туды я не пайду"
        Case 3
            MsgBox "Брамка адчынена"
    End Select
End Sub

Private Sub Label3_Click()
    Select Case intro.klm
        Case 2
            MsgBox "У iх там пуста"
        Case 3
            MsgBox "Бекiшау склеп"
    End Select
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
        Case 2
            MsgBox "Я - ВОВАЧКА, а не малпа"
        Case 3
            MsgBox "Бекiшава Груша"
    End Select
End Sub

Private Sub Label6_Click()
    Select Case intro.klm
        Case 1
            MsgBox "Да ну гэтага Яся, нават не налье"
        Case 3
            MsgBox "Ясева хата"
    End Select
End Sub

Private Sub Label7_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Набiу бы я iм морду за iх суку, ды як бы мне не набiлi"
        Case 3
            MsgBox "Бекiшава хата"
    End Select
End Sub

Private Sub Label8_Click()
    Select Case intro.klm
        Case 2
            MsgBox "Набiу бы я iм морду за iх суку, ды як бы мне не набiлi"
        Case 3
            MsgBox "Бекiшава хата"
    End Select
End Sub

Private Sub Label9_Click()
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
                Timer1.Enabled = True
                intro.klm = 20
                Form12.MouseIcon = Opt.Image2.Picture
            End If
        End If
    End If
End Sub

Private Sub Timer1_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        Timer1.Enabled = False
        intro.klm = 1
        Form11.MouseIcon = Main.Command1.Picture
        Form12.MouseIcon = Main.Command1.Picture
        Form11.Show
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
    Select Case Dym
        Case 0
            Image1.Visible = False
            Dym = Dym + 1
        Case 1
            Image1.Visible = True
            Image1.Picture = Image4.Picture
            Dym = Dym + 1
        Case 2
            Image1.Picture = Image5.Picture
            Dym = Dym + 1
        Case 3
            Image1.Picture = Image6.Picture
            Dym = 0
    End Select
End Sub

Private Sub Timer5_Timer()
    Timer5.Interval = Opt.Slider1.Value + 30
    If Image2.Top < 4400 Then
        Image2.Top = Image2.Top + 200
        Select Case numk
            Case 1
                Image2.Picture = intro.Image28.Picture
                numk = numk + 1
                intro.dssukaa.Play DSBPLAY_DEFAULT
            Case 2
                Image2.Picture = intro.Image30.Picture
                numk = numk + 1
            Case 3
                Image2.Picture = intro.Image29.Picture
                numk = 1
                intro.dssukar.Play DSBPLAY_DEFAULT
        End Select
    Else
        If Image2.Left > Image3.Left - 150 Then
            Image2.Left = Image2.Left - 400
            Select Case numk
                Case 1
                    Image2.Picture = intro.Image31.Picture
                    numk = numk + 1
                    intro.dssukaa.Play DSBPLAY_DEFAULT
                Case 2
                    Image2.Picture = intro.Image32.Picture
                    numk = numk + 1
                Case 3
                    Image2.Picture = intro.Image33.Picture
                    numk = 1
                    intro.dssukar.Play DSBPLAY_DEFAULT
            End Select
        Else
            If intro.fnam = 12 Then
                MsgBox "gatou"
                Opt.Unall3
                Unload Me
                zagr3.Show
            Else
                Form11.Image4.Visible = True
                Form11.Timer12.Enabled = True
                Timer5.Enabled = False
            End If
        End If
    End If
End Sub

Private Sub Timer6_Timer()
    Timer5.Enabled = True
    Timer6.Enabled = False
    Form11.Timer6.Enabled = False
    Form11.Timer7.Enabled = False
End Sub

Private Sub Timer7_Timer()
    If Timer2.Enabled = False And Timer3.Enabled = False Then
        intro.dssukaz.Play DSBPLAY_DEFAULT
        Timer5.Enabled = False
        Timer7.Enabled = False
        Timer8.Enabled = False
        Timer6.Enabled = False
        zdoh = 1
        intro.klm = 1
        Form12.MouseIcon = Main.Command1.Picture
        MsgBox "Сучыны мазгi размазаны па пяску, а я магу iсцi да дзеда з бабай, яны будуць задаволены"
        
        
    End If
End Sub

Private Sub Timer8_Timer()
    MsgBox "Cука нечвкана праснулася - цяпер мне поуны п@#$%ц"
    Timer8.Enabled = False
    Timer5.Enabled = True
End Sub
