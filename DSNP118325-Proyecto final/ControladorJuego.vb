Imports System.Collections.Generic

Public Class ControladorJuego

    ' Eventos para notificar al formulario (Form1)
    Public Event PalabraCambiada(ByVal palabraSecreta As String)
    Public Event EstadoCambiado()
    Public Event JuegoTermiando(ByVal gano As Boolean, ByVal puntaje As Integer)

    ' Propiedades de estado
    Public ReadOnly Property IntentosMaximos As Integer
    Private Property PalabraSecretaInterna As String
    Private Property LetrasAdivinadas As Boolean()
    Public Property IntentosFallidos As Integer
    Public Property LetrasUsadas As New List(Of Char)

    ' Propiedades públicas de solo lectura
    Public ReadOnly Property PalabraRevelada As String
        Get
            Dim revelada As String = ""
            For i As Integer = 0 To PalabraSecretaInterna.Length - 1
                If LetrasAdivinadas(i) Then
                    revelada &= PalabraSecretaInterna.Chars(i)
                Else
                    revelada &= "_"
                End If
            Next
            Return revelada
        End Get
    End Property

    Public ReadOnly Property JuegoTerminado As Boolean
        Get
            Return IntentosFallidos >= IntentosMaximos OrElse Not PalabraRevelada.Contains("_")
        End Get
    End Property

    Public ReadOnly Property Ganado As Boolean
        Get
            Return Not PalabraRevelada.Contains("_")
        End Get
    End Property

    Public Sub New(ByVal intentosMax As Integer)
        IntentosMaximos = intentosMax
    End Sub

    Public Sub IniciarNuevoJuego(ByVal nuevaPalabra As String)
        PalabraSecretaInterna = nuevaPalabra.ToUpper()
        LetrasAdivinadas = New Boolean(PalabraSecretaInterna.Length - 1) {}
        IntentosFallidos = 0
        LetrasUsadas.Clear()

        RaiseEvent PalabraCambiada(PalabraSecretaInterna)
        RaiseEvent EstadoCambiado()
    End Sub

    Public Sub VerificarLetra(ByVal ch As Char)
        If JuegoTerminado OrElse LetrasUsadas.Contains(ch) Then Return

        LetrasUsadas.Add(ch)

        Dim acierto As Boolean = False
        For i As Integer = 0 To PalabraSecretaInterna.Length - 1
            If PalabraSecretaInterna.Chars(i) = ch Then
                LetrasAdivinadas(i) = True
                acierto = True
            End If
        Next

        If Not acierto Then
            IntentosFallidos += 1
        End If

        RaiseEvent EstadoCambiado()

        If JuegoTerminado Then
            Dim puntajeFinal As Integer = CalcularPuntaje()
            RaiseEvent JuegoTermiando(Ganado, puntajeFinal)
        End If
    End Sub

    Private Function CalcularPuntaje() As Integer
        Dim base As Integer = 100
        Dim restantes As Integer = Math.Max(0, IntentosMaximos - IntentosFallidos)
        Dim bono As Integer = restantes * 10
        Dim penalizacion As Integer = IntentosFallidos * 5
        Return Math.Max(base + bono - penalizacion, 0)
    End Function

    Public Function RevelarPalabraCompleta() As String
        Return PalabraSecretaInterna
    End Function
End Class