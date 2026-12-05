VERSION 5.00
Begin VB.Form intro 
   BorderStyle     =   0  'None
   Caption         =   "AntekSoft's Vovachka V 0.01"
   ClientHeight    =   6630
   ClientLeft      =   0
   ClientTop       =   0
   ClientWidth     =   8535
   ControlBox      =   0   'False
   LinkTopic       =   "Form2"
   Moveable        =   0   'False
   Picture         =   "intro.frx":0000
   ScaleHeight     =   6630
   ScaleWidth      =   8535
   ShowInTaskbar   =   0   'False
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer2 
      Enabled         =   0   'False
      Interval        =   100
      Left            =   360
      Top             =   0
   End
   Begin VB.Timer Timer1 
      Interval        =   2000
      Left            =   0
      Top             =   0
   End
   Begin VB.Image Image34 
      Height          =   795
      Left            =   6120
      Picture         =   "intro.frx":437D
      Top             =   0
      Visible         =   0   'False
      Width           =   495
   End
   Begin VB.Image Image33 
      Height          =   690
      Left            =   6960
      Picture         =   "intro.frx":637E
      Top             =   1680
      Visible         =   0   'False
      Width           =   1635
   End
   Begin VB.Image Image32 
      Height          =   690
      Left            =   6960
      Picture         =   "intro.frx":8CC7
      Top             =   1080
      Visible         =   0   'False
      Width           =   1635
   End
   Begin VB.Image Image31 
      Height          =   690
      Left            =   6960
      Picture         =   "intro.frx":B643
      Top             =   600
      Visible         =   0   'False
      Width           =   1635
   End
   Begin VB.Image Image30 
      Height          =   795
      Left            =   7080
      Picture         =   "intro.frx":DEB9
      Top             =   0
      Visible         =   0   'False
      Width           =   495
   End
   Begin VB.Image Image29 
      Height          =   795
      Left            =   6600
      Picture         =   "intro.frx":FDE7
      Top             =   0
      Visible         =   0   'False
      Width           =   495
   End
   Begin VB.Image Image28 
      Height          =   795
      Left            =   7560
      Picture         =   "intro.frx":11DBA
      Top             =   0
      Visible         =   0   'False
      Width           =   495
   End
   Begin VB.Image Image27 
      Height          =   795
      Left            =   8040
      Picture         =   "intro.frx":13D92
      Top             =   0
      Visible         =   0   'False
      Width           =   495
   End
   Begin VB.Image Image26 
      Height          =   2610
      Left            =   2520
      Picture         =   "intro.frx":16155
      Top             =   0
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image25 
      Height          =   2610
      Left            =   1920
      Picture         =   "intro.frx":17BA3
      Top             =   0
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image24 
      Height          =   2610
      Left            =   1320
      Picture         =   "intro.frx":1980A
      Top             =   0
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image23 
      Height          =   2610
      Left            =   600
      Picture         =   "intro.frx":1B60F
      Top             =   0
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image22 
      Height          =   2610
      Left            =   0
      Picture         =   "intro.frx":1D512
      Top             =   0
      Visible         =   0   'False
      Width           =   1050
   End
   Begin VB.Image Image21 
      Height          =   1245
      Left            =   3960
      Picture         =   "intro.frx":1F412
      Top             =   2760
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image20 
      Height          =   1275
      Left            =   3960
      Picture         =   "intro.frx":220EB
      Top             =   5400
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image19 
      Height          =   1275
      Left            =   4920
      Picture         =   "intro.frx":236D2
      Top             =   5160
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image18 
      Height          =   1275
      Left            =   4920
      Picture         =   "intro.frx":24D1D
      Top             =   3960
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image17 
      Height          =   1275
      Left            =   3000
      Picture         =   "intro.frx":26411
      Top             =   5160
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image16 
      Height          =   1275
      Left            =   3000
      Picture         =   "intro.frx":27B88
      Top             =   3960
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image15 
      Height          =   1275
      Left            =   3960
      Picture         =   "intro.frx":29314
      Top             =   0
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image14 
      Height          =   1275
      Left            =   4560
      Picture         =   "intro.frx":2A938
      Top             =   360
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image13 
      Height          =   1275
      Left            =   4560
      Picture         =   "intro.frx":2BF10
      Top             =   1560
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image12 
      Height          =   1275
      Left            =   3360
      Picture         =   "intro.frx":2D583
      Top             =   360
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image11 
      Height          =   1275
      Left            =   3360
      Picture         =   "intro.frx":2EC63
      Top             =   1560
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image10 
      Height          =   1275
      Left            =   7920
      Picture         =   "intro.frx":3040E
      Top             =   2760
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image9 
      Height          =   1275
      Left            =   7320
      Picture         =   "intro.frx":31C0E
      Top             =   2760
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image8 
      Height          =   1275
      Left            =   6720
      Picture         =   "intro.frx":33426
      Top             =   2760
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image7 
      Height          =   1275
      Left            =   6120
      Picture         =   "intro.frx":34C49
      Top             =   2760
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image6 
      Height          =   1275
      Left            =   5520
      Picture         =   "intro.frx":36491
      Top             =   2760
      Visible         =   0   'False
      Width           =   645
   End
   Begin VB.Image Image5 
      Height          =   1275
      Left            =   0
      Picture         =   "intro.frx":37CF0
      Top             =   2760
      Visible         =   0   'False
      Width           =   630
   End
   Begin VB.Image Image4 
      Height          =   1275
      Left            =   600
      Picture         =   "intro.frx":39404
      Top             =   2760
      Visible         =   0   'False
      Width           =   630
   End
   Begin VB.Image Image3 
      Height          =   1275
      Left            =   1200
      Picture         =   "intro.frx":3AB17
      Top             =   2760
      Visible         =   0   'False
      Width           =   630
   End
   Begin VB.Image Image2 
      Height          =   1275
      Left            =   1800
      Picture         =   "intro.frx":3C192
      Top             =   2760
      Visible         =   0   'False
      Width           =   630
   End
   Begin VB.Image Image1 
      Height          =   1275
      Left            =   2400
      Picture         =   "intro.frx":3D8FA
      Top             =   2760
      Visible         =   0   'False
      Width           =   630
   End
End
Attribute VB_Name = "intro"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit
Public zdar As Byte
Public score As Integer

Public perf As DirectMusicPerformance
Public seg As DirectMusicSegment
Public segstate As DirectMusicSegmentState
Public loader As DirectMusicLoader
Public dx As New DirectX7
Public Offset As Long

Public dsPrimaryBuffer As DirectSoundBuffer
Public DS As DirectSound
Public dsdver As DirectSoundBuffer
Public dskrok As DirectSoundBuffer
Public dstual As DirectSoundBuffer
Public dsbol As DirectSoundBuffer
Public dsitem As DirectSoundBuffer
Public dsment As DirectSoundBuffer
Public dsakno As DirectSoundBuffer
Public dsmkrok As DirectSoundBuffer
Public dsalarm As DirectSoundBuffer
Public dsaede As DirectSoundBuffer
Public dsastop As DirectSoundBuffer
Public dssuka As DirectSoundBuffer
Public dssukaa As DirectSoundBuffer
Public dssukaz As DirectSoundBuffer
Public dssukar As DirectSoundBuffer

Public scau As Byte
Public cnum As Integer
Public klm2 As Byte
Public osumk As Byte
Public fnam As Integer
'Public fnam As String
Public klm As Byte
Public Sub InitializeDS()
    
    Dim dsBDesc As DSBUFFERDESC                                     'variable to hold the direct sound buffer description
    Dim bdesc As DSBUFFERDESC                                       'variable to hold another direct sound buffer description
    Dim intCount As Integer                                         'standard count variable
    
    Set DS = dx.DirectSoundCreate("")                               'create the direct sound object using the default sound device
    DS.SetCooperativeLevel intro.hWnd, DSSCL_NORMAL       'set the cooperative level to the space shooter form, and use normal mode
    With bdesc
        .lFlags = DSBCAPS_PRIMARYBUFFER Or DSBCAPS_CTRLPAN          'this will be the primary buffer, and have panning capabilities
    End With
    
    Dim s As WAVEFORMATEX, w As WAVEFORMATEX                        'Dim two waveformatex structures
    Set dsPrimaryBuffer = DS.CreateSoundBuffer(bdesc, s)            'create a primary sound buffer using the buffer desc and wave format structure
    
    With dsBDesc
        .lFlags = DSBCAPS_CTRLPAN Or DSBCAPS_CTRLFREQUENCY          'allow for pan and frequency changes
    End With
    
    Set dsbol = DS.CreateSoundBufferFromFile(App.Path & "\guki\bol.wav", dsBDesc, w)
    Set dsdver = DS.CreateSoundBufferFromFile(App.Path & "\guki\dver.wav", dsBDesc, w)
    Set dskrok = DS.CreateSoundBufferFromFile(App.Path & "\guki\krok.wav", dsBDesc, w)
    Set dsitem = DS.CreateSoundBufferFromFile(App.Path & "\guki\item.wav", dsBDesc, w)
    Set dstual = DS.CreateSoundBufferFromFile(App.Path & "\guki\tual.wav", dsBDesc, w)
    Set dsment = DS.CreateSoundBufferFromFile(App.Path & "\guki\ment.wav", dsBDesc, w)
    Set dsakno = DS.CreateSoundBufferFromFile(App.Path & "\guki\akno.wav", dsBDesc, w)
    Set dsmkrok = DS.CreateSoundBufferFromFile(App.Path & "\guki\mkrok.wav", dsBDesc, w)
    Set dsalarm = DS.CreateSoundBufferFromFile(App.Path & "\guki\alarm.wav", dsBDesc, w)
    Set dsaede = DS.CreateSoundBufferFromFile(App.Path & "\guki\aede.wav", dsBDesc, w)
    Set dsastop = DS.CreateSoundBufferFromFile(App.Path & "\guki\astop.wav", dsBDesc, w)
    Set dssuka = DS.CreateSoundBufferFromFile(App.Path & "\guki\suka.wav", dsBDesc, w)
    Set dssukaa = DS.CreateSoundBufferFromFile(App.Path & "\guki\sukaa.wav", dsBDesc, w)
    Set dssukaz = DS.CreateSoundBufferFromFile(App.Path & "\guki\sukaz.wav", dsBDesc, w)
    Set dssukar = DS.CreateSoundBufferFromFile(App.Path & "\guki\sukar.wav", dsBDesc, w)
    
End Sub
Public Sub InitDMusic()
    Set loader = dx.DirectMusicLoaderCreate()
    Set perf = dx.DirectMusicPerformanceCreate()
    Call perf.Init(Nothing, 0)
    perf.SetPort -1, 16
    Call perf.SetMasterAutoDownload(True)
    Call perf.SetMasterVolume(Opt.Slider2.Value)
    Exit Sub
End Sub
Public Sub PlayMidi(MidiString As String)
    Dim length As Long, length2 As Long
    Set seg = loader.LoadSegment(MidiString)
    Set segstate = perf.PlaySegment(seg, 0, 0)
    Exit Sub
End Sub

Private Sub Form_Load()
    Call InitializeDS
    'Call InitDMusic
End Sub


Private Sub Timer1_Timer()
    Load Opt
    Opt.Show
    intro.Timer1.Enabled = False
    Hide
End Sub

Private Sub Timer2_Timer()
    If Opt.Check1.Value = 1 Then
        Call perf.SetMasterVolume(Opt.Slider2.Value)
        If Not (seg Is Nothing) And Not (segstate Is Nothing) Then
            If perf.IsPlaying(seg, segstate) = True Then
                Exit Sub
            Else
                Set segstate = perf.PlaySegment(seg, 0, 0)
            End If
        End If
    Else
        Call perf.Stop(seg, segstate, 0, 0)
    End If
End Sub
