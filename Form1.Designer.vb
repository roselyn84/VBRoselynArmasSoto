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
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.dgvProductos = New System.Windows.Forms.DataGridView()
        Me.btnGuardarProducto = New System.Windows.Forms.Button()
        Me.txtProdPrecio = New System.Windows.Forms.TextBox()
        Me.txtProdNombre = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtProdCodigo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btnFinalizarVenta = New System.Windows.Forms.Button()
        Me.lblTotalVenta = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dgvCarrito = New System.Windows.Forms.DataGridView()
        Me.btnAgregarCarrito = New System.Windows.Forms.Button()
        Me.numVentaCantidad = New System.Windows.Forms.NumericUpDown()
        Me.cmbVentaProductos = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.lblTotalReporte = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dgvReporte = New System.Windows.Forms.DataGridView()
        Me.btnConsultarVentas = New System.Windows.Forms.Button()
        Me.dtpFechaReporte = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgvCarrito, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numVentaCantidad, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage3.SuspendLayout()
        CType(Me.dgvReporte, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Location = New System.Drawing.Point(85, 42)
        Me.TabControl1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(776, 444)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.dgvProductos)
        Me.TabPage1.Controls.Add(Me.btnGuardarProducto)
        Me.TabPage1.Controls.Add(Me.txtProdPrecio)
        Me.TabPage1.Controls.Add(Me.txtProdNombre)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.txtProdCodigo)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabPage1.Size = New System.Drawing.Size(768, 415)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = " Registrar Productos"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'dgvProductos
        '
        Me.dgvProductos.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProductos.Location = New System.Drawing.Point(378, 38)
        Me.dgvProductos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvProductos.Name = "dgvProductos"
        Me.dgvProductos.Size = New System.Drawing.Size(358, 276)
        Me.dgvProductos.TabIndex = 7
        '
        'btnGuardarProducto
        '
        Me.btnGuardarProducto.BackColor = System.Drawing.Color.RosyBrown
        Me.btnGuardarProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardarProducto.Location = New System.Drawing.Point(516, 322)
        Me.btnGuardarProducto.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnGuardarProducto.Name = "btnGuardarProducto"
        Me.btnGuardarProducto.Size = New System.Drawing.Size(163, 28)
        Me.btnGuardarProducto.TabIndex = 6
        Me.btnGuardarProducto.Text = "Guardar Producto"
        Me.btnGuardarProducto.UseVisualStyleBackColor = False
        '
        'txtProdPrecio
        '
        Me.txtProdPrecio.Location = New System.Drawing.Point(212, 198)
        Me.txtProdPrecio.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtProdPrecio.Name = "txtProdPrecio"
        Me.txtProdPrecio.Size = New System.Drawing.Size(132, 22)
        Me.txtProdPrecio.TabIndex = 5
        '
        'txtProdNombre
        '
        Me.txtProdNombre.Location = New System.Drawing.Point(212, 116)
        Me.txtProdNombre.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtProdNombre.Name = "txtProdNombre"
        Me.txtProdNombre.Size = New System.Drawing.Size(132, 22)
        Me.txtProdNombre.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(55, 198)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(102, 16)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Precio Unitario"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(51, 116)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(141, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Nombre del Prodcuto"
        '
        'txtProdCodigo
        '
        Me.txtProdCodigo.Location = New System.Drawing.Point(212, 41)
        Me.txtProdCodigo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtProdCodigo.Name = "txtProdCodigo"
        Me.txtProdCodigo.Size = New System.Drawing.Size(132, 22)
        Me.txtProdCodigo.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(47, 41)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(133, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Codigo del Prodcuto"
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.btnFinalizarVenta)
        Me.TabPage2.Controls.Add(Me.lblTotalVenta)
        Me.TabPage2.Controls.Add(Me.Label6)
        Me.TabPage2.Controls.Add(Me.dgvCarrito)
        Me.TabPage2.Controls.Add(Me.btnAgregarCarrito)
        Me.TabPage2.Controls.Add(Me.numVentaCantidad)
        Me.TabPage2.Controls.Add(Me.cmbVentaProductos)
        Me.TabPage2.Controls.Add(Me.Label5)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabPage2.Size = New System.Drawing.Size(768, 415)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Realizar Ventas"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'btnFinalizarVenta
        '
        Me.btnFinalizarVenta.BackColor = System.Drawing.Color.RosyBrown
        Me.btnFinalizarVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFinalizarVenta.Location = New System.Drawing.Point(521, 335)
        Me.btnFinalizarVenta.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnFinalizarVenta.Name = "btnFinalizarVenta"
        Me.btnFinalizarVenta.Size = New System.Drawing.Size(152, 28)
        Me.btnFinalizarVenta.TabIndex = 9
        Me.btnFinalizarVenta.Text = "Finalizar Venta"
        Me.btnFinalizarVenta.UseVisualStyleBackColor = False
        '
        'lblTotalVenta
        '
        Me.lblTotalVenta.AutoSize = True
        Me.lblTotalVenta.Location = New System.Drawing.Point(337, 347)
        Me.lblTotalVenta.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotalVenta.Name = "lblTotalVenta"
        Me.lblTotalVenta.Size = New System.Drawing.Size(38, 16)
        Me.lblTotalVenta.TabIndex = 8
        Me.lblTotalVenta.Text = "0.00"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(112, 347)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(124, 16)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "TOTAL A PAGAR Q"
        '
        'dgvCarrito
        '
        Me.dgvCarrito.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dgvCarrito.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCarrito.Location = New System.Drawing.Point(67, 121)
        Me.dgvCarrito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvCarrito.Name = "dgvCarrito"
        Me.dgvCarrito.Size = New System.Drawing.Size(325, 207)
        Me.dgvCarrito.TabIndex = 6
        '
        'btnAgregarCarrito
        '
        Me.btnAgregarCarrito.BackColor = System.Drawing.Color.RosyBrown
        Me.btnAgregarCarrito.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAgregarCarrito.Location = New System.Drawing.Point(521, 84)
        Me.btnAgregarCarrito.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnAgregarCarrito.Name = "btnAgregarCarrito"
        Me.btnAgregarCarrito.Size = New System.Drawing.Size(152, 29)
        Me.btnAgregarCarrito.TabIndex = 5
        Me.btnAgregarCarrito.Text = "Agregar al Carrito"
        Me.btnAgregarCarrito.UseVisualStyleBackColor = False
        '
        'numVentaCantidad
        '
        Me.numVentaCantidad.Location = New System.Drawing.Point(251, 91)
        Me.numVentaCantidad.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.numVentaCantidad.Name = "numVentaCantidad"
        Me.numVentaCantidad.Size = New System.Drawing.Size(160, 22)
        Me.numVentaCantidad.TabIndex = 4
        '
        'cmbVentaProductos
        '
        Me.cmbVentaProductos.FormattingEnabled = True
        Me.cmbVentaProductos.Location = New System.Drawing.Point(251, 43)
        Me.cmbVentaProductos.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbVentaProductos.Name = "cmbVentaProductos"
        Me.cmbVentaProductos.Size = New System.Drawing.Size(160, 24)
        Me.cmbVentaProductos.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(69, 90)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 16)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Cantidad"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(64, 43)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(126, 16)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Seleccione Prducto"
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.lblTotalReporte)
        Me.TabPage3.Controls.Add(Me.Label8)
        Me.TabPage3.Controls.Add(Me.dgvReporte)
        Me.TabPage3.Controls.Add(Me.btnConsultarVentas)
        Me.TabPage3.Controls.Add(Me.dtpFechaReporte)
        Me.TabPage3.Controls.Add(Me.Label7)
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TabPage3.Size = New System.Drawing.Size(768, 415)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Reporte de Ventas"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'lblTotalReporte
        '
        Me.lblTotalReporte.AutoSize = True
        Me.lblTotalReporte.Location = New System.Drawing.Point(484, 346)
        Me.lblTotalReporte.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotalReporte.Name = "lblTotalReporte"
        Me.lblTotalReporte.Size = New System.Drawing.Size(41, 16)
        Me.lblTotalReporte.TabIndex = 5
        Me.lblTotalReporte.Text = " 0.00"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(222, 346)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(127, 16)
        Me.Label8.TabIndex = 4
        Me.Label8.Text = "Total Recaudado: Q"
        '
        'dgvReporte
        '
        Me.dgvReporte.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dgvReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReporte.Location = New System.Drawing.Point(201, 95)
        Me.dgvReporte.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvReporte.Name = "dgvReporte"
        Me.dgvReporte.Size = New System.Drawing.Size(371, 234)
        Me.dgvReporte.TabIndex = 3
        '
        'btnConsultarVentas
        '
        Me.btnConsultarVentas.BackColor = System.Drawing.Color.RosyBrown
        Me.btnConsultarVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConsultarVentas.Location = New System.Drawing.Point(591, 42)
        Me.btnConsultarVentas.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnConsultarVentas.Name = "btnConsultarVentas"
        Me.btnConsultarVentas.Size = New System.Drawing.Size(148, 41)
        Me.btnConsultarVentas.TabIndex = 2
        Me.btnConsultarVentas.Text = " Consultar ventas"
        Me.btnConsultarVentas.UseVisualStyleBackColor = False
        '
        'dtpFechaReporte
        '
        Me.dtpFechaReporte.Location = New System.Drawing.Point(279, 41)
        Me.dtpFechaReporte.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpFechaReporte.Name = "dtpFechaReporte"
        Me.dtpFechaReporte.Size = New System.Drawing.Size(265, 22)
        Me.dtpFechaReporte.TabIndex = 1
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(77, 41)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(139, 16)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Seleccione una Fecha"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(913, 554)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Georgia", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.dgvCarrito, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numVentaCantidad, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        CType(Me.dgvReporte, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents txtProdCodigo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvProductos As DataGridView
    Friend WithEvents btnGuardarProducto As Button
    Friend WithEvents txtProdPrecio As TextBox
    Friend WithEvents txtProdNombre As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnAgregarCarrito As Button
    Friend WithEvents numVentaCantidad As NumericUpDown
    Friend WithEvents cmbVentaProductos As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblTotalVenta As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dgvCarrito As DataGridView
    Friend WithEvents btnFinalizarVenta As Button
    Friend WithEvents dtpFechaReporte As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents btnConsultarVentas As Button
    Friend WithEvents lblTotalReporte As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents dgvReporte As DataGridView
End Class
