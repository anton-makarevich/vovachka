VERSION 5.00
Begin VB.Form Zagr2 
   BorderStyle     =   0  'None
   ClientHeight    =   4230
   ClientLeft      =   0
   ClientTop       =   0
   ClientWidth     =   6375
   ControlBox      =   0   'False
   LinkTopic       =   "Form6"
   MaxButton       =   0   'False
   MinButton       =   0   'False
   Moveable        =   0   'False
   Picture         =   "Zagr2.frx":0000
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
      Top             =   0
   End
   Begin VB.Label Label1 
      BackStyle       =   0  'Transparent
      Caption         =   "Акт ІІ"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   24
         Charset         =   204
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   615
      Left            =   2640
      TabIndex        =   1
      Top             =   1920
      Width           =   1335
   End
   Begin VB.Label Label2 
      BackStyle       =   0  'Transparent
      Caption         =   "Апошнія прыгатаванні"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   18
         Charset         =   204
         Weight          =   400
         Underline       =   0   'False
         Italic          =   -1  'True
         Strikethrough   =   0   'False
      EndProperty
      Height          =   735
      Left            =   1300
      TabIndex        =   0
      Top             =   3120
      Width           =   4215
   End
End
Attribute VB_Name = "Zagr2"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Option Explicit

Private Sub Form_Load()
    Opt.Unall
End Sub

Private Sub Timer1_Timer()
    Load Form5
    Load Form6
    Load Form7
    Load Form8
    Load Form9
    Load Form10
    Load Main
    Load Krama
    Load Aptek
    Load Pryp
    Main.Command4.Enabled = True
    Main.Command4.Picture = Opt.Image1.Picture
    Sumk.Image4.Visible = False
    Form5.Show
    Main.Show
    Unload Me
End Sub

Private Sub Timer2_Timer()
    If Timer1.Enabled = True Then
        Shape1.Width = Shape1.Width + 55
    Else
        Timer2.Enabled = False
    End If
End Sub
