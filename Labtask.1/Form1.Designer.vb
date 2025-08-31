<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCampusCafe
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NewOrderToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FormatToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.cmbDrink = New System.Windows.Forms.ComboBox()
        Me.rdoSandwich = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rdoSalad = New System.Windows.Forms.RadioButton()
        Me.lblDrinkCustomization = New System.Windows.Forms.GroupBox()
        Me.chkChocolateSyrup = New System.Windows.Forms.CheckBox()
        Me.chkWhippedCream = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnAddItem = New System.Windows.Forms.Button()
        Me.btnClearOrder = New System.Windows.Forms.Button()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.lblTotalPrice = New System.Windows.Forms.Label()
        Me.lstOrderSummary = New System.Windows.Forms.ListBox()
        Me.FontDialog1 = New System.Windows.Forms.FontDialog()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.lblDrinkCustomization.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.GripMargin = New System.Windows.Forms.Padding(2, 2, 0, 2)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.FormatToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 33)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NewOrderToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(54, 29)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'NewOrderToolStripMenuItem
        '
        Me.NewOrderToolStripMenuItem.Name = "NewOrderToolStripMenuItem"
        Me.NewOrderToolStripMenuItem.Size = New System.Drawing.Size(200, 34)
        Me.NewOrderToolStripMenuItem.Text = "New Order"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(200, 34)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'FormatToolStripMenuItem
        '
        Me.FormatToolStripMenuItem.Name = "FormatToolStripMenuItem"
        Me.FormatToolStripMenuItem.Size = New System.Drawing.Size(85, 29)
        Me.FormatToolStripMenuItem.Text = "Format"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(251, 43)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(280, 32)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Microsoft Campus Cafe"
        '
        'cmbDrink
        '
        Me.cmbDrink.FormattingEnabled = True
        Me.cmbDrink.Items.AddRange(New Object() {"Coffee"})
        Me.cmbDrink.Location = New System.Drawing.Point(28, 88)
        Me.cmbDrink.Name = "cmbDrink"
        Me.cmbDrink.Size = New System.Drawing.Size(280, 28)
        Me.cmbDrink.TabIndex = 2
        Me.cmbDrink.Text = "Coffee"
        '
        'rdoSandwich
        '
        Me.rdoSandwich.AutoSize = True
        Me.rdoSandwich.Checked = True
        Me.rdoSandwich.Location = New System.Drawing.Point(6, 34)
        Me.rdoSandwich.Name = "rdoSandwich"
        Me.rdoSandwich.Size = New System.Drawing.Size(103, 24)
        Me.rdoSandwich.TabIndex = 3
        Me.rdoSandwich.TabStop = True
        Me.rdoSandwich.Text = "Sandwich"
        Me.rdoSandwich.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdoSalad)
        Me.GroupBox1.Controls.Add(Me.rdoSandwich)
        Me.GroupBox1.Location = New System.Drawing.Point(28, 141)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(280, 112)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Food Options"
        '
        'rdoSalad
        '
        Me.rdoSalad.AutoSize = True
        Me.rdoSalad.Location = New System.Drawing.Point(6, 73)
        Me.rdoSalad.Name = "rdoSalad"
        Me.rdoSalad.Size = New System.Drawing.Size(75, 24)
        Me.rdoSalad.TabIndex = 4
        Me.rdoSalad.Text = "Salad"
        Me.rdoSalad.UseVisualStyleBackColor = True
        '
        'lblDrinkCustomization
        '
        Me.lblDrinkCustomization.Controls.Add(Me.chkChocolateSyrup)
        Me.lblDrinkCustomization.Controls.Add(Me.chkWhippedCream)
        Me.lblDrinkCustomization.Location = New System.Drawing.Point(28, 260)
        Me.lblDrinkCustomization.Name = "lblDrinkCustomization"
        Me.lblDrinkCustomization.Size = New System.Drawing.Size(280, 113)
        Me.lblDrinkCustomization.TabIndex = 5
        Me.lblDrinkCustomization.TabStop = False
        Me.lblDrinkCustomization.Text = "Drink customization"
        '
        'chkChocolateSyrup
        '
        Me.chkChocolateSyrup.AutoSize = True
        Me.chkChocolateSyrup.Location = New System.Drawing.Point(7, 66)
        Me.chkChocolateSyrup.Name = "chkChocolateSyrup"
        Me.chkChocolateSyrup.Size = New System.Drawing.Size(152, 24)
        Me.chkChocolateSyrup.TabIndex = 1
        Me.chkChocolateSyrup.Text = "Chocolate Syrup"
        Me.chkChocolateSyrup.UseVisualStyleBackColor = True
        '
        'chkWhippedCream
        '
        Me.chkWhippedCream.AutoSize = True
        Me.chkWhippedCream.Location = New System.Drawing.Point(6, 25)
        Me.chkWhippedCream.Name = "chkWhippedCream"
        Me.chkWhippedCream.Size = New System.Drawing.Size(149, 24)
        Me.chkWhippedCream.TabIndex = 0
        Me.chkWhippedCream.Text = "Whipped Cream"
        Me.chkWhippedCream.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstOrderSummary)
        Me.GroupBox2.Location = New System.Drawing.Point(324, 102)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(419, 271)
        Me.GroupBox2.TabIndex = 6
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Order Summary"
        '
        'btnAddItem
        '
        Me.btnAddItem.Location = New System.Drawing.Point(28, 395)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(124, 36)
        Me.btnAddItem.TabIndex = 7
        Me.btnAddItem.Text = "Add to Order"
        Me.btnAddItem.UseVisualStyleBackColor = True
        '
        'btnClearOrder
        '
        Me.btnClearOrder.Location = New System.Drawing.Point(176, 395)
        Me.btnClearOrder.Name = "btnClearOrder"
        Me.btnClearOrder.Size = New System.Drawing.Size(106, 36)
        Me.btnClearOrder.TabIndex = 8
        Me.btnClearOrder.Text = "Clear Order"
        Me.btnClearOrder.UseVisualStyleBackColor = True
        '
        'txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(409, 395)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(334, 26)
        Me.txtTotal.TabIndex = 9
        '
        'lblTotalPrice
        '
        Me.lblTotalPrice.AutoSize = True
        Me.lblTotalPrice.Location = New System.Drawing.Point(320, 401)
        Me.lblTotalPrice.Name = "lblTotalPrice"
        Me.lblTotalPrice.Size = New System.Drawing.Size(83, 20)
        Me.lblTotalPrice.TabIndex = 10
        Me.lblTotalPrice.Text = "Total Price"
        '
        'lstOrderSummary
        '
        Me.lstOrderSummary.FormattingEnabled = True
        Me.lstOrderSummary.ItemHeight = 20
        Me.lstOrderSummary.Location = New System.Drawing.Point(7, 39)
        Me.lstOrderSummary.Name = "lstOrderSummary"
        Me.lstOrderSummary.Size = New System.Drawing.Size(379, 224)
        Me.lstOrderSummary.TabIndex = 0
        '
        'FontDialog1
        '
        '
        'frmCampusCafe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblTotalPrice)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.btnClearOrder)
        Me.Controls.Add(Me.btnAddItem)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.lblDrinkCustomization)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmbDrink)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "frmCampusCafe"
        Me.Text = "Microsoft Campus Cafe"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.lblDrinkCustomization.ResumeLayout(False)
        Me.lblDrinkCustomization.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NewOrderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FormatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblTitle As Label
    Friend WithEvents cmbDrink As ComboBox
    Friend WithEvents rdoSandwich As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rdoSalad As RadioButton
    Friend WithEvents lblDrinkCustomization As GroupBox
    Friend WithEvents chkChocolateSyrup As CheckBox
    Friend WithEvents chkWhippedCream As CheckBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnAddItem As Button
    Friend WithEvents btnClearOrder As Button
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents lblTotalPrice As Label
    Friend WithEvents lstOrderSummary As ListBox
    Friend WithEvents FontDialog1 As FontDialog
End Class
