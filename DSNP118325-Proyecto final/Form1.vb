Imports System.Collections.Generic
Imports System.Drawing

Public Class Form1
    Private banco As New BancoDePalabras()
    Private controlador As New ControladorJuego(6)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddHandler controlador.PalabraCambiada, AddressOf Controlador_PalabraCambiada
        AddHandler controlador.EstadoCambiado, AddressOf Controlador_EstadoCambiado
        AddHandler controlador.JuegoTermiando, AddressOf Controlador_JuegoTerminado
        IniciarNuevoJuego()
    End Sub

    Private Sub IniciarNuevoJuego()
        Dim secreta = banco.ObtenerPalabraAleatoria()
        controlador.IniciarNuevoJuego(secreta)
        CrearEtiquetasPalabra(secreta)
        txtLetra.Enabled = True
        txtLetra.Text = ""
        txtLetra.Focus()
    End Sub

    Private Sub CrearEtiquetasPalabra(secreta As String)
        FlowPanelTablero.Controls.Clear()
        For Each c As Char In secreta
            Dim lbl As New Label()
            lbl.Text = If(c = " "c, " ", "_")
            lbl.Font = New Font("Consolas", 18, FontStyle.Bold)
            lbl.AutoSize = False
            ' ESTA LÍNEA ESTÁ CORREGIDA: lbl.TextAlign
            lbl.TextAlign = ContentAlignment.MiddleCenter
            lbl.Size = New Size(28, 36)
            lbl.Margin = New Padding(4)
            FlowPanelTablero.Controls.Add(lbl)
        Next
    End Sub

    Private Sub Controlador_PalabraCambiada(palabraSecreta As String)
        CrearEtiquetasPalabra(palabraSecreta)
    End Sub

    Private Sub Controlador_EstadoCambiado()
        ' Actualiza el tablero con la palabra revelada
        Dim revelada = controlador.PalabraRevelada
        For i As Integer = 0 To FlowPanelTablero.Controls.Count - 1
            Dim lbl As Label = DirectCast(FlowPanelTablero.Controls(i), Label)
            lbl.Text = revelada.Chars(i).ToString()
        Next

        ' Actualiza contadores y el dibujo
        lblUsadas.Text = "Letras usadas: " & String.Join(", ", controlador.LetrasUsadas)
        lblIntentos.Text = $"Intentos fallidos: {controlador.IntentosFallidos} / {controlador.IntentosMaximos}"

        HangmanPanel1.FailedAttempts = controlador.IntentosFallidos
        HangmanPanel1.Refresh()

        ' Cálculo del puntaje parcial para la interfaz
        Dim base As Integer = 100
        Dim restantes As Integer = Math.Max(0, controlador.IntentosMaximos - controlador.IntentosFallidos)
        Dim bono As Integer = restantes * 10
        Dim penalizacion As Integer = controlador.IntentosFallidos * 5
        lblPuntaje.Text = $"Puntaje: {Math.Max(base + bono - penalizacion, 0)}"
    End Sub

    Private Sub Controlador_JuegoTerminado(gano As Boolean, puntaje As Integer)
        If gano Then
            MessageBox.Show($"Ganaste! La palabra era: {controlador.RevelarPalabraCompleta()}" & vbCrLf & $"Puntaje final: {puntaje}", "Victoria")
        Else
            MessageBox.Show($"Perdiste. La palabra era: {controlador.RevelarPalabraCompleta()}" & vbCrLf & $"Puntaje final: {puntaje}", "Derrota")
        End If
        txtLetra.Enabled = False
    End Sub

    Private Sub btnVerificar_Click(sender As Object, e As EventArgs) Handles btnVerificar.Click
        Dim t = txtLetra.Text.Trim().ToUpper()
        If t = "" OrElse Not Char.IsLetter(t(0)) Then
            MessageBox.Show("Ingresa solo una letra válida (A-Z).")
            Return
        End If

        controlador.VerificarLetra(t(0))
        txtLetra.Text = ""
        If txtLetra.Enabled Then txtLetra.Focus()
    End Sub

    Private Sub btnReiniciar_Click(sender As Object, e As EventArgs) Handles btnReiniciar.Click
        IniciarNuevoJuego()
    End Sub

    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu.Click
        MessageBox.Show("Aqui puedes agregar nuevas palabras o ver estadisticas.", "Menú")
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub HangmanPanel1_Paint(sender As Object, e As PaintEventArgs) Handles HangmanPanel1.Paint

    End Sub
End Class
