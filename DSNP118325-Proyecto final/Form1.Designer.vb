<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.FlowPanelTablero = New System.Windows.Forms.FlowLayoutPanel()
        Me.grpDatos = New System.Windows.Forms.GroupBox()
        Me.lblIntentos = New System.Windows.Forms.Label()
        Me.lblUsadas = New System.Windows.Forms.Label()
        Me.lblPuntaje = New System.Windows.Forms.Label()
        Me.grpInteraccion = New System.Windows.Forms.GroupBox()
        Me.txtLetra = New System.Windows.Forms.TextBox()
        Me.btnVerificar = New System.Windows.Forms.Button()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.btnReiniciar = New System.Windows.Forms.Button()
        Me.btnMenu = New System.Windows.Forms.Button()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.HangmanPanel1 = New System.Windows.Forms.Panel()
        Me.grpDatos.SuspendLayout()
        Me.grpInteraccion.SuspendLayout()
        Me.SuspendLayout()
        '
        'FlowPanelTablero
        '
        Me.FlowPanelTablero.Location = New System.Drawing.Point(248, 220)
        Me.FlowPanelTablero.Name = "FlowPanelTablero"
        Me.FlowPanelTablero.Size = New System.Drawing.Size(200, 100)
        Me.FlowPanelTablero.TabIndex = 1
        '
        'grpDatos
        '
        Me.grpDatos.Controls.Add(Me.lblIntentos)
        Me.grpDatos.Controls.Add(Me.lblUsadas)
        Me.grpDatos.Controls.Add(Me.lblPuntaje)
        Me.grpDatos.Location = New System.Drawing.Point(504, 93)
        Me.grpDatos.Name = "grpDatos"
        Me.grpDatos.Size = New System.Drawing.Size(200, 227)
        Me.grpDatos.TabIndex = 2
        Me.grpDatos.TabStop = False
        Me.grpDatos.Text = "Informacion del juego"
        '
        'lblIntentos
        '
        Me.lblIntentos.AutoSize = True
        Me.lblIntentos.Location = New System.Drawing.Point(6, 70)
        Me.lblIntentos.Name = "lblIntentos"
        Me.lblIntentos.Size = New System.Drawing.Size(109, 13)
        Me.lblIntentos.TabIndex = 3
        Me.lblIntentos.Text = "Intentos fallidos: 0 / 6"
        '
        'lblUsadas
        '
        Me.lblUsadas.AutoSize = True
        Me.lblUsadas.Location = New System.Drawing.Point(6, 127)
        Me.lblUsadas.Name = "lblUsadas"
        Me.lblUsadas.Size = New System.Drawing.Size(76, 13)
        Me.lblUsadas.TabIndex = 4
        Me.lblUsadas.Text = "Letras usadas:"
        '
        'lblPuntaje
        '
        Me.lblPuntaje.AutoSize = True
        Me.lblPuntaje.Location = New System.Drawing.Point(6, 188)
        Me.lblPuntaje.Name = "lblPuntaje"
        Me.lblPuntaje.Size = New System.Drawing.Size(67, 13)
        Me.lblPuntaje.TabIndex = 5
        Me.lblPuntaje.Text = "Puntaje: 100"
        '
        'grpInteraccion
        '
        Me.grpInteraccion.Controls.Add(Me.txtLetra)
        Me.grpInteraccion.Controls.Add(Me.btnVerificar)
        Me.grpInteraccion.Location = New System.Drawing.Point(42, 127)
        Me.grpInteraccion.Name = "grpInteraccion"
        Me.grpInteraccion.Size = New System.Drawing.Size(200, 193)
        Me.grpInteraccion.TabIndex = 6
        Me.grpInteraccion.TabStop = False
        Me.grpInteraccion.Text = "Ingresar Letra"
        '
        'txtLetra
        '
        Me.txtLetra.Location = New System.Drawing.Point(0, 46)
        Me.txtLetra.Name = "txtLetra"
        Me.txtLetra.Size = New System.Drawing.Size(100, 20)
        Me.txtLetra.TabIndex = 8
        '
        'btnVerificar
        '
        Me.btnVerificar.Location = New System.Drawing.Point(6, 120)
        Me.btnVerificar.Name = "btnVerificar"
        Me.btnVerificar.Size = New System.Drawing.Size(75, 23)
        Me.btnVerificar.TabIndex = 9
        Me.btnVerificar.Text = "Verificar"
        Me.btnVerificar.UseVisualStyleBackColor = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'btnReiniciar
        '
        Me.btnReiniciar.Location = New System.Drawing.Point(67, 370)
        Me.btnReiniciar.Name = "btnReiniciar"
        Me.btnReiniciar.Size = New System.Drawing.Size(75, 23)
        Me.btnReiniciar.TabIndex = 10
        Me.btnReiniciar.Text = "Reiniciar Juego"
        Me.btnReiniciar.UseVisualStyleBackColor = True
        '
        'btnMenu
        '
        Me.btnMenu.Location = New System.Drawing.Point(233, 379)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(75, 23)
        Me.btnMenu.TabIndex = 11
        Me.btnMenu.Text = "Menú"
        Me.btnMenu.UseVisualStyleBackColor = True
        '
        'btnSalir
        '
        Me.btnSalir.Location = New System.Drawing.Point(386, 379)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(75, 23)
        Me.btnSalir.TabIndex = 12
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'HangmanPanel1
        '
        Me.HangmanPanel1.Location = New System.Drawing.Point(248, 93)
        Me.HangmanPanel1.Name = "HangmanPanel1"
        Me.HangmanPanel1.Size = New System.Drawing.Size(200, 100)
        Me.HangmanPanel1.TabIndex = 13
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(703, 466)
        Me.Controls.Add(Me.HangmanPanel1)
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.btnMenu)
        Me.Controls.Add(Me.FlowPanelTablero)
        Me.Controls.Add(Me.btnReiniciar)
        Me.Controls.Add(Me.grpInteraccion)
        Me.Controls.Add(Me.grpDatos)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.grpDatos.ResumeLayout(False)
        Me.grpDatos.PerformLayout()
        Me.grpInteraccion.ResumeLayout(False)
        Me.grpInteraccion.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents FlowPanelTablero As FlowLayoutPanel
    Friend WithEvents grpDatos As GroupBox
    Friend WithEvents lblIntentos As Label
    Friend WithEvents lblUsadas As Label
    Friend WithEvents lblPuntaje As Label
    Friend WithEvents grpInteraccion As GroupBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents txtLetra As TextBox
    Friend WithEvents btnVerificar As Button
    Friend WithEvents btnReiniciar As Button
    Friend WithEvents btnMenu As Button
    Friend WithEvents btnSalir As Button
    Friend WithEvents HangmanPanel1 As Panel
End Class
