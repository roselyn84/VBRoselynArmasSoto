Imports System.IO

Public Class Form1
    Structure Producto
        Dim Codigo As String
        Dim Nombre As String
        Dim Precio As Double
    End Structure

    Dim rutaProductos As String = "productos.txt"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarTablasEstructura()
        ActualizarTablaProductos()
        CargarProductosEnCombo()
    End Sub

    Private Sub ConfigurarTablasEstructura()
        dgvProductos.Columns.Clear()
        dgvProductos.Columns.Add("ColCodigo", "Código")
        dgvProductos.Columns.Add("ColNombre", "Nombre del Producto")
        dgvProductos.Columns.Add("ColPrecio", "Precio Unitario")
    End Sub

    Private Sub btnGuardarProducto_Click(sender As Object, e As EventArgs) Handles btnGuardarProducto.Click
        If txtProdCodigo.Text.Trim() = "" Or txtProdNombre.Text.Trim() = "" Or txtProdPrecio.Text.Trim() = "" Then
            MsgBox("Por favor, llena todos los campos.", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        If Not IsNumeric(txtProdPrecio.Text) Then
            MsgBox("El precio debe ser un número válido.", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        Dim prod As Producto
        prod.Codigo = txtProdCodigo.Text.Trim().Replace(",", "")
        prod.Nombre = txtProdNombre.Text.Trim().Replace(",", "")
        prod.Precio = Convert.ToDouble(txtProdPrecio.Text)

        Try
            Using escritor As New StreamWriter(rutaProductos, True)
                escritor.WriteLine(prod.Codigo & "," & prod.Nombre & "," & prod.Precio)
            End Using

            MsgBox("¡Producto registrado con éxito!", MsgBoxStyle.Information, "Éxito")

            txtProdCodigo.Clear()
            txtProdNombre.Clear()
            txtProdPrecio.Clear()
            txtProdCodigo.Focus()

            ActualizarTablaProductos()
            CargarProductosEnCombo()

        Catch ex As Exception
            MsgBox("Hubo un error al guardar: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ActualizarTablaProductos()
        dgvProductos.Rows.Clear()

        If File.Exists(rutaProductos) Then
            Using lector As New StreamReader(rutaProductos)
                While Not lector.EndOfStream
                    Dim linea As String = lector.ReadLine()
                    Dim datos As String() = linea.Split(",")

                    If datos.Length >= 3 Then
                        Dim n As Integer = dgvProductos.Rows.Add()
                        dgvProductos.Rows(n).Cells(0).Value = datos(0)
                        dgvProductos.Rows(n).Cells(1).Value = datos(1)
                        dgvProductos.Rows(n).Cells(2).Value = datos(2)
                    End If
                End While
            End Using
        End If
    End Sub


    Private Sub CargarProductosEnCombo()

        If cmbVentaProductos IsNot Nothing Then
            cmbVentaProductos.Items.Clear()

            If File.Exists(rutaProductos) Then
                Using lector As New StreamReader(rutaProductos)
                    While Not lector.EndOfStream
                        Dim linea As String = lector.ReadLine()
                        Dim datos As String() = linea.Split(",")
                        If datos.Length >= 2 Then

                            cmbVentaProductos.Items.Add(datos(0) & " - " & datos(1))
                        End If
                    End While
                End Using
            End If

            If cmbVentaProductos.Items.Count > 0 Then
                cmbVentaProductos.SelectedIndex = 0
            End If
        End If
    End Sub


    Dim rutaVentas As String = "ventas.txt"
    Dim totalVentaActual As Double = 0.0

    Private Sub btnAgregarCarrito_Click(sender As Object, e As EventArgs) Handles btnAgregarCarrito.Click
        If cmbVentaProductos.SelectedIndex = -1 Then
            MsgBox("Por favor, seleccione un producto.", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        If numVentaCantidad.Value <= 0 Then
            MsgBox("La cantidad debe ser mayor a 0.", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        If dgvCarrito.Columns.Count = 0 Then
            dgvCarrito.Columns.Clear()
            dgvCarrito.Columns.Add("ColProd", "Producto")
            dgvCarrito.Columns.Add("ColCant", "Cantidad")
            dgvCarrito.Columns.Add("ColSub", "Subtotal")
        End If

        Dim textoSeleccionado As String = cmbVentaProductos.SelectedItem.ToString()
        Dim codigoProd As String = ""
        Dim nombreProd As String = ""
        Dim precioProd As Double = 0.0

        If textoSeleccionado.Contains("-") Then
            Dim partes As String() = textoSeleccionado.Split("-"c)
            codigoProd = partes(0).Trim()
            nombreProd = partes(1).Trim()
        Else
            codigoProd = textoSeleccionado.Trim()
            nombreProd = textoSeleccionado.Trim()
        End If

        If File.Exists(rutaProductos) Then
            Using lector As New StreamReader(rutaProductos)
                While Not lector.EndOfStream
                    Dim linea As String = lector.ReadLine()
                    Dim datos As String() = linea.Split(",")
                    If datos.Length >= 3 AndAlso datos(0).Trim() = codigoProd Then
                        precioProd = Convert.ToDouble(datos(2))
                        nombreProd = datos(1).Trim()
                        Exit While
                    End If
                End While
            End Using
        End If


        Dim cantidad As Integer = Convert.ToInt32(numVentaCantidad.Value)
        Dim subtotal As Double = precioProd * cantidad

        Dim n As Integer = dgvCarrito.Rows.Add()
        dgvCarrito.Rows(n).Cells(0).Value = nombreProd
        dgvCarrito.Rows(n).Cells(1).Value = cantidad
        dgvCarrito.Rows(n).Cells(2).Value = subtotal.ToString("F2")


        totalVentaActual += subtotal
        lblTotalVenta.Text = totalVentaActual.ToString("F2")


        numVentaCantidad.Value = 1
    End Sub


    Private Sub btnFinalizarVenta_Click(sender As Object, e As EventArgs) Handles btnFinalizarVenta.Click

        If dgvCarrito.Rows.Count = 0 Then
            MsgBox("El carrito está vacío. Agregue productos antes de finalizar.", MsgBoxStyle.Critical, "Error")
            Exit Sub
        End If

        Try

            Dim fechaHoy As String = DateTime.Now.ToString("yyyy-MM-dd")

            Using escritor As New StreamWriter(rutaVentas, True)
                For Each fila As DataGridViewRow In dgvCarrito.Rows

                    If fila.Cells(0).Value IsNot Nothing Then
                        Dim producto As String = fila.Cells(0).Value.ToString()
                        Dim cantidad As String = fila.Cells(1).Value.ToString()
                        Dim subtotal As String = fila.Cells(2).Value.ToString()
                        escritor.WriteLine(fechaHoy & "," & producto & "," & cantidad & "," & subtotal)
                    End If
                Next
            End Using

            MsgBox("¡Venta guardada con éxito en el archivo!", MsgBoxStyle.Information, "Éxito")
            dgvCarrito.Rows.Clear()
            totalVentaActual = 0.0
            lblTotalVenta.Text = "0.00"

        Catch ex As Exception
            MsgBox("Hubo un error al guardar la venta: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub


    Private Sub btnConsultarVentas_Click(sender As Object, e As EventArgs) Handles btnConsultarVentas.Click

        dgvReporte.Rows.Clear()
        Dim totalRecaudado As Double = 0.0

        If dgvReporte.Columns.Count = 0 Then
            dgvReporte.Columns.Add("ColFecha", "Fecha")
            dgvReporte.Columns.Add("ColProd", "Producto")
            dgvReporte.Columns.Add("ColCant", "Cantidad")
            dgvReporte.Columns.Add("ColSub", "Subtotal")
        End If


        Dim fechaBuscar As String = dtpFechaReporte.Value.ToString("yyyy-MM-dd")


        If File.Exists(rutaVentas) Then
            Try
                Using lector As New StreamReader(rutaVentas)
                    While Not lector.EndOfStream
                        Dim linea As String = lector.ReadLine()
                        Dim datos As String() = linea.Split(",")


                        If datos.Length >= 4 AndAlso datos(0).Trim() = fechaBuscar Then
                            Dim n As Integer = dgvReporte.Rows.Add()
                            dgvReporte.Rows(n).Cells(0).Value = datos(0)
                            dgvReporte.Rows(n).Cells(1).Value = datos(1)
                            dgvReporte.Rows(n).Cells(2).Value = datos(2)
                            dgvReporte.Rows(n).Cells(3).Value = datos(3)

                            totalRecaudado += Convert.ToDouble(datos(3))
                        End If
                    End While
                End Using


                lblTotalReporte.Text = totalRecaudado.ToString("F2")

                If dgvReporte.Rows.Count = 0 Then
                    MsgBox("No se encontraron ventas en la fecha seleccionada.", MsgBoxStyle.Information, "Consulta")
                End If

            Catch ex As Exception
                MsgBox("Error al leer el reporte: " & ex.Message, MsgBoxStyle.Critical, "Error")
            End Try
        Else
            MsgBox("Aún no se ha registrado ninguna venta en el sistema.", MsgBoxStyle.Exclamation, "Atención")
        End If
    End Sub

End Class
