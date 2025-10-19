Imports System.Collections.Generic

Public Class BancoDePalabras
    Private ReadOnly _palabras As List(Of String)
    Private ReadOnly _random As New Random()

    Public Sub New()
        ' Lista de palabras para el juego
        _palabras = New List(Of String) From {"PROGRAMACION", "OBJETOS", "EVENTOS", "VISUALBASIC", "AHORCADO", "COMPUTADORA", "ALGORITMO"}
    End Sub

    Public Function ObtenerPalabraAleatoria() As String
        Dim indice As Integer = _random.Next(0, _palabras.Count)
        Return _palabras(indice)
    End Function
End Class