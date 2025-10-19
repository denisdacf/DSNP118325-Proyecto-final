Imports System.Drawing
Imports System.Windows.Forms

Public Class HangmanPanel
    Inherits Panel

    Public Property FailedAttempts As Integer = 0

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        Dim pen As New Pen(Color.Black, 3)

        ' Horca (ajustada dinámicamente al tamaño del panel)
        g.DrawLine(pen, 50, Me.Height - 30, Me.Width - 50, Me.Height - 30) ' Base
        g.DrawLine(pen, 100, Me.Height - 30, 100, 30) ' Poste vertical
        g.DrawLine(pen, 100, 30, Me.Width - 100, 30) ' Barra horizontal
        g.DrawLine(pen, Me.Width - 100, 30, Me.Width - 100, 70) ' Cuerda

        Dim xCenter As Integer = Me.Width - 100
        Dim yStart As Integer = 70

        ' Muñeco (Dibujo progresivo)
        If FailedAttempts >= 1 Then
            g.DrawEllipse(pen, xCenter - 20, yStart, 40, 40) ' Cabeza
        End If

        If FailedAttempts >= 2 Then
            g.DrawLine(pen, xCenter, yStart + 40, xCenter, yStart + 100) ' Cuerpo
        End If

        If FailedAttempts >= 3 Then
            g.DrawLine(pen, xCenter, yStart + 50, xCenter - 40, yStart + 80) ' Brazo Izquierdo
        End If

        If FailedAttempts >= 4 Then
            g.DrawLine(pen, xCenter, yStart + 50, xCenter + 40, yStart + 80) ' Brazo Derecho
        End If

        If FailedAttempts >= 5 Then
            g.DrawLine(pen, xCenter, yStart + 100, xCenter - 40, yStart + 140) ' Pierna Izquierda
        End If

        If FailedAttempts >= 6 Then
            g.DrawLine(pen, xCenter, yStart + 100, xCenter + 40, yStart + 140) ' Pierna Derecha
        End If

        pen.Dispose()
    End Sub
End Class