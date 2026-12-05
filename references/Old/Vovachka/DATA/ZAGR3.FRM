VERSION 5.00
Begin VB.Form zagr3 
   BorderStyle     =   0  'None
   Caption         =   "Form12"
   ClientHeight    =   4230
   ClientLeft      =   0
   ClientTop       =   0
   ClientWidth     =   6375
   LinkTopic       =   "Form12"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   Picture         =   "zagr3.frx":0000
   ScaleHeight     =   4230
   ScaleWidth      =   6375
   ShowInTaskbar   =   0   'False
   StartUpPosition =   2  'CenterScreen
   Begin VB.Timer Timer2 
      Interval        =   39
      Left            =   360
      Top             =   0
   End
   Begin VB.PictureBox Picture1 
      Height          =   255
      Left            =   1320
      ScaleHeight     =   195
      ScaleWidth      =   3915
      TabIndex        =   2
      Top             =   3840
      Width           =   3975
      Begin VB.Shape Shape1 
         BackColor       =   &H80000007&
         BackStyle       =   1  'Opaque
         FillStyle       =   2  'Horizontal Line
         Height          =   255
         Left            =   0
         Top             =   0
         Width           =   40
      End
   End
   Begin VB.Timer Timer1 
      Interval        =   4000
      Left            =   0
      Tag             =   "er"
      Top             =   0
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Caption         =   "—м€рцельна€ бiтва"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   18
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   -1  'True
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   1440
      TabIndex        =   1
      Top             =   3120
      Width           =   3735
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Caption         =   "јкт III"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   24
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   2640
      TabIndex        =   0
      Top             =   1920
      Width           =   1455
   End
End
Attribute VB_Name = "zagr3"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit

Private Sub Form_Load()
    Opt.Unall2
End Sub



Private Sub Timer1_Timer()
    Load Form11
    Load Form12
    Load Form13
    Main.Command4.Enabled = True
    Main.Command4.Picture = Opt.Image1.Picture
    Form11.Show
    Unload Me
End Sub

Private Sub Timer2_Timer()
    If Timer1.Enabled = True Then
        Shape1.Width = Shape1.Width + 55
    Else
        Timer2.Enabled = False
    End If
End Sub
