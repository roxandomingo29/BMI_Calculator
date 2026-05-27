<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtHeight = New TextBox()
        txtWeight = New TextBox()
        btnCalculate = New Button()
        lblResult = New Label()
        lblStatus = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(243, 126)
        Label1.Name = "Label1"
        Label1.Size = New Size(87, 20)
        Label1.TabIndex = 0
        Label1.Text = "Height(cm):"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(243, 198)
        Label2.Name = "Label2"
        Label2.Size = New Size(89, 20)
        Label2.TabIndex = 1
        Label2.Text = "Weight(kg): "
        ' 
        ' txtHeight
        ' 
        txtHeight.Location = New Point(243, 149)
        txtHeight.Name = "txtHeight"
        txtHeight.Size = New Size(283, 27)
        txtHeight.TabIndex = 2
        ' 
        ' txtWeight
        ' 
        txtWeight.Location = New Point(243, 221)
        txtWeight.Name = "txtWeight"
        txtWeight.Size = New Size(283, 27)
        txtWeight.TabIndex = 3
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(340, 280)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(94, 29)
        btnCalculate.TabIndex = 4
        btnCalculate.Text = "Calculate BMI"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Location = New Point(243, 331)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(71, 20)
        lblResult.TabIndex = 5
        lblResult.Text = "Results --"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(243, 369)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(68, 20)
        lblStatus.TabIndex = 6
        lblStatus.Text = "Status: --"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(253, 45)
        Label3.Name = "Label3"
        Label3.Size = New Size(273, 41)
        Label3.TabIndex = 7
        Label3.Text = "BMI CALCULATOR"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label3)
        Controls.Add(lblStatus)
        Controls.Add(lblResult)
        Controls.Add(btnCalculate)
        Controls.Add(txtWeight)
        Controls.Add(txtHeight)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtHeight As TextBox
    Friend WithEvents txtWeight As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblResult As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label3 As Label

End Class
