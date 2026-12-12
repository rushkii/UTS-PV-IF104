Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Module Tema
    Public ReadOnly Aksen As Color = Color.FromArgb(0, 103, 192)
    Public ReadOnly GarisTepi As Color = Color.FromArgb(208, 208, 208)
    Public ReadOnly LulusLatar As Color = Color.FromArgb(223, 243, 223)
    Public ReadOnly LulusTeks As Color = Color.FromArgb(11, 106, 11)
    Public ReadOnly GagalLatar As Color = Color.FromArgb(253, 231, 233)
    Public ReadOnly GagalTeks As Color = Color.FromArgb(164, 38, 44)

    Public Function BuatLogo(ukuran As Integer, latar As Color, centang As Color) As Bitmap
        Dim gambar As New Bitmap(ukuran, ukuran)
        Using g As Graphics = Graphics.FromImage(gambar)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using jalur As GraphicsPath = JalurMembulat(New RectangleF(0, 0, ukuran, ukuran), ukuran * 0.22F)
                Using kuas As New SolidBrush(latar)
                    g.FillPath(kuas, jalur)
                End Using
            End Using
            Dim k As Single = ukuran / 24.0F
            Using pena As New Pen(centang, 2.8F * k)
                pena.StartCap = LineCap.Round
                pena.EndCap = LineCap.Round
                pena.LineJoin = LineJoin.Round
                g.DrawLines(pena, New PointF() {
                    New PointF(6.5F * k, 12.6F * k),
                    New PointF(10.4F * k, 16.5F * k),
                    New PointF(17.6F * k, 8.1F * k)
                })
            End Using
        End Using
        Return gambar
    End Function

    Public Function JalurMembulat(area As RectangleF, radius As Single) As GraphicsPath
        Dim d As Single = Math.Min(radius * 2.0F, Math.Min(area.Width, area.Height))
        Dim jalur As New GraphicsPath()
        jalur.AddArc(area.X, area.Y, d, d, 180, 90)
        jalur.AddArc(area.Right - d, area.Y, d, d, 270, 90)
        jalur.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90)
        jalur.AddArc(area.X, area.Bottom - d, d, d, 90, 90)
        jalur.CloseFigure()
        Return jalur
    End Function
End Module

''' <summary>ProgressBar bertema Windows selalu hijau dan mengabaikan ForeColor, jadi digambar sendiri.</summary>
Public Class BarProgress
    Inherits ProgressBar

    Public Property WarnaBar As Color = Tema.Aksen
    Public Property WarnaTrack As Color = Color.FromArgb(224, 224, 224)

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer, True)
    End Sub

    ''' <summary>Value bawaan tidak memicu gambar ulang saat UserPaint aktif.</summary>
    Public Shadows Property Value As Integer
        Get
            Return MyBase.Value
        End Get
        Set(nilai As Integer)
            MyBase.Value = nilai
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, SystemColors.Control))
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim radius As Single = Height / 2.0F
        Using kuasTrack As New SolidBrush(WarnaTrack)
            Using jalur As GraphicsPath = JalurMembulat(New RectangleF(0, 0, Width, Height), radius)
                g.FillPath(kuasTrack, jalur)
            End Using
        End Using
        Dim rentang As Integer = Maximum - Minimum
        If rentang > 0 AndAlso Value > Minimum Then
            Dim lebar As Single = Math.Max(CSng(Width) * (Value - Minimum) / rentang, Height)
            Using kuasBar As New SolidBrush(WarnaBar)
                Using jalur As GraphicsPath = JalurMembulat(New RectangleF(0, 0, lebar, Height), radius)
                    g.FillPath(kuasBar, jalur)
                End Using
            End Using
        End If
    End Sub
End Class

Public Class KartuPanel
    Inherits Panel

    Private _warnaDasar As Color = Color.FromArgb(246, 246, 246)
    Private _terpilih As Boolean

    Public Property WarnaDasar As Color
        Get
            Return _warnaDasar
        End Get
        Set(nilai As Color)
            _warnaDasar = nilai
            Segarkan()
        End Set
    End Property

    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(nilai As Boolean)
            _terpilih = nilai
            Segarkan()
        End Set
    End Property

    Public Sub New()
        DoubleBuffered = True
        ResizeRedraw = True
        Segarkan()
    End Sub

    Private Sub Segarkan()
        BackColor = If(_terpilih, Color.FromArgb(234, 243, 252), _warnaDasar)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using pena As New Pen(If(_terpilih, Tema.Aksen, Tema.GarisTepi))
            Using jalur As GraphicsPath = JalurMembulat(New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F), 3)
                e.Graphics.DrawPath(pena, jalur)
            End Using
        End Using
    End Sub
End Class
