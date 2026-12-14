Imports System.Collections.Generic
Imports Microsoft.Data.SqlClient
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Data

Namespace Services

    Public Class InvoiceService

        Private ReadOnly _db As DatabaseService

        Public Sub New(databaseService As DatabaseService)
            _db = databaseService
        End Sub

        Public Function GetAll() As List(Of Invoice)
            Dim invoices As New List(Of Invoice)()

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        SELECT i.Id, i.InvoiceNumber, i.InvoiceDate, i.CustomerId, i.SupplierId,
                               i.InvoiceType, i.TotalAmount, i.Notes, i.CreatedBy, i.CreatedAt
                        FROM Invoices i
                        ORDER BY i.InvoiceDate DESC, i.InvoiceNumber DESC
                    </sql>.Value

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            invoices.Add(MapInvoice(reader))
                        End While
                    End Using
                End Using
            End Using

            Return invoices
        End Function

        Public Function GetById(id As Integer) As Invoice
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        SELECT i.Id, i.InvoiceNumber, i.InvoiceDate, i.CustomerId, i.SupplierId,
                               i.InvoiceType, i.TotalAmount, i.Notes, i.CreatedBy, i.CreatedAt
                        FROM Invoices i
                        WHERE i.Id = @Id
                    </sql>.Value
                    cmd.Parameters.AddWithValue("@Id", id)

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim invoice As Invoice = MapInvoice(reader)
                            invoice.Lines = GetLines(invoice.Id)
                            Return invoice
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        Public Function GetLines(invoiceId As Integer) As List(Of InvoiceLine)
            Dim lines As New List(Of InvoiceLine)()

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        SELECT il.Id, il.InvoiceId, il.LineNumber, il.ProductId,
                               p.Code AS ProductCode, p.Name AS ProductName,
                               il.Quantity, il.UnitPrice, il.LineTotal
                        FROM InvoiceLines il
                        INNER JOIN Products p ON il.ProductId = p.Id
                        WHERE il.InvoiceId = @InvoiceId
                        ORDER BY il.LineNumber
                    </sql>.Value
                    cmd.Parameters.AddWithValue("@InvoiceId", invoiceId)

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            lines.Add(MapInvoiceLine(reader))
                        End While
                    End Using
                End Using
            End Using

            Return lines
        End Function

        Public Function Insert(invoice As Invoice) As Integer
            Using conn = _db.GetErpConnection()
                Dim transaction As SqlTransaction = conn.BeginTransaction()

                Try
                    ' Insert header
                    Using cmd = conn.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = <sql>
                            INSERT INTO Invoices (InvoiceNumber, InvoiceDate, CustomerId, SupplierId,
                                                  InvoiceType, TotalAmount, Notes, CreatedBy, CreatedAt)
                            VALUES (@InvoiceNumber, @InvoiceDate, @CustomerId, @SupplierId,
                                    @InvoiceType, @TotalAmount, @Notes, @CreatedBy, GETDATE());
                            SELECT SCOPE_IDENTITY();
                        </sql>.Value

                        cmd.Parameters.AddWithValue("@InvoiceNumber", invoice.InvoiceNumber)
                        cmd.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate)
                        cmd.Parameters.AddWithValue("@CustomerId", If(invoice.CustomerId.HasValue, invoice.CustomerId.Value, DBNull.Value))
                        cmd.Parameters.AddWithValue("@SupplierId", If(invoice.SupplierId.HasValue, invoice.SupplierId.Value, DBNull.Value))
                        cmd.Parameters.AddWithValue("@InvoiceType", invoice.InvoiceType)
                        cmd.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount)
                        cmd.Parameters.AddWithValue("@Notes", If(invoice.Notes, DBNull.Value))
                        cmd.Parameters.AddWithValue("@CreatedBy", invoice.CreatedBy)

                        invoice.Id = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using

                    ' Insert lines
                    Dim lineNumber As Integer = 1
                    For Each line As InvoiceLine In invoice.Lines
                        Using cmd = conn.CreateCommand()
                            cmd.Transaction = transaction
                            cmd.CommandText = <sql>
                                INSERT INTO InvoiceLines (InvoiceId, LineNumber, ProductId, Quantity, UnitPrice)
                                VALUES (@InvoiceId, @LineNumber, @ProductId, @Quantity, @UnitPrice)
                            </sql>.Value

                            cmd.Parameters.AddWithValue("@InvoiceId", invoice.Id)
                            cmd.Parameters.AddWithValue("@LineNumber", lineNumber)
                            cmd.Parameters.AddWithValue("@ProductId", line.ProductId)
                            cmd.Parameters.AddWithValue("@Quantity", line.Quantity)
                            cmd.Parameters.AddWithValue("@UnitPrice", line.UnitPrice)

                            cmd.ExecuteNonQuery()
                        End Using
                        lineNumber += 1
                    Next

                    transaction.Commit()
                    Return invoice.Id
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Function

        Public Sub Update(invoice As Invoice)
            Using conn = _db.GetErpConnection()
                Dim transaction As SqlTransaction = conn.BeginTransaction()

                Try
                    ' Update header
                    Using cmd = conn.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = <sql>
                            UPDATE Invoices
                            SET InvoiceDate = @InvoiceDate, CustomerId = @CustomerId,
                                SupplierId = @SupplierId, TotalAmount = @TotalAmount,
                                Notes = @Notes
                            WHERE Id = @Id
                        </sql>.Value

                        cmd.Parameters.AddWithValue("@Id", invoice.Id)
                        cmd.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate)
                        cmd.Parameters.AddWithValue("@CustomerId", If(invoice.CustomerId.HasValue, invoice.CustomerId.Value, DBNull.Value))
                        cmd.Parameters.AddWithValue("@SupplierId", If(invoice.SupplierId.HasValue, invoice.SupplierId.Value, DBNull.Value))
                        cmd.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount)
                        cmd.Parameters.AddWithValue("@Notes", If(invoice.Notes, DBNull.Value))

                        cmd.ExecuteNonQuery()
                    End Using

                    ' Delete existing lines
                    Using cmd = conn.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = "DELETE FROM InvoiceLines WHERE InvoiceId = @InvoiceId"
                        cmd.Parameters.AddWithValue("@InvoiceId", invoice.Id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Re-insert lines
                    Dim lineNumber As Integer = 1
                    For Each line As InvoiceLine In invoice.Lines
                        Using cmd = conn.CreateCommand()
                            cmd.Transaction = transaction
                            cmd.CommandText = <sql>
                                INSERT INTO InvoiceLines (InvoiceId, LineNumber, ProductId, Quantity, UnitPrice)
                                VALUES (@InvoiceId, @LineNumber, @ProductId, @Quantity, @UnitPrice)
                            </sql>.Value

                            cmd.Parameters.AddWithValue("@InvoiceId", invoice.Id)
                            cmd.Parameters.AddWithValue("@LineNumber", lineNumber)
                            cmd.Parameters.AddWithValue("@ProductId", line.ProductId)
                            cmd.Parameters.AddWithValue("@Quantity", line.Quantity)
                            cmd.Parameters.AddWithValue("@UnitPrice", line.UnitPrice)

                            cmd.ExecuteNonQuery()
                        End Using
                        lineNumber += 1
                    Next

                    transaction.Commit()
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Sub

        Public Sub Delete(id As Integer)
            Using conn = _db.GetErpConnection()
                Dim transaction As SqlTransaction = conn.BeginTransaction()

                Try
                    Using cmd = conn.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = "DELETE FROM InvoiceLines WHERE InvoiceId = @InvoiceId"
                        cmd.Parameters.AddWithValue("@InvoiceId", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd = conn.CreateCommand()
                        cmd.Transaction = transaction
                        cmd.CommandText = "DELETE FROM Invoices WHERE Id = @Id"
                        cmd.Parameters.AddWithValue("@Id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    transaction.Commit()
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        End Sub

        Public Function GetNextInvoiceNumber(invoiceType As String) As String
            Dim prefix As String = If(invoiceType = "Sale", "SAL-", "PUR-")
            Dim year As String = DateTime.Now.ToString("yy")
            Dim pattern As String = prefix & year & "%"

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT ISNULL(MAX(InvoiceNumber), '') FROM Invoices WHERE InvoiceNumber LIKE @Pattern"
                    cmd.Parameters.AddWithValue("@Pattern", pattern)

                    Dim lastNumber As String = cmd.ExecuteScalar().ToString()

                    If String.IsNullOrEmpty(lastNumber) Then
                        Return prefix & year & "-0001"
                    Else
                        Dim parts As String() = lastNumber.Split("-"c)
                        Dim seq As Integer = Integer.Parse(parts(2)) + 1
                        Return prefix & year & "-" & seq.ToString("0000")
                    End If
                End Using
            End Using
        End Function

        ' ---- Mappers ----

        Private Function MapInvoice(reader As SqlDataReader) As Invoice
            Return New Invoice With {
                .Id = Convert.ToInt32(reader("Id")),
                .InvoiceNumber = reader("InvoiceNumber").ToString(),
                .InvoiceDate = Convert.ToDateTime(reader("InvoiceDate")),
                .CustomerId = If(IsDBNull(reader("CustomerId")), Nothing, Convert.ToInt32(reader("CustomerId"))),
                .SupplierId = If(IsDBNull(reader("SupplierId")), Nothing, Convert.ToInt32(reader("SupplierId"))),
                .InvoiceType = reader("InvoiceType").ToString(),
                .TotalAmount = Convert.ToDecimal(reader("TotalAmount")),
                .Notes = If(IsDBNull(reader("Notes")), Nothing, reader("Notes").ToString()),
                .CreatedBy = Convert.ToInt32(reader("CreatedBy")),
                .CreatedAt = Convert.ToDateTime(reader("CreatedAt"))
            }
        End Function

        Private Function MapInvoiceLine(reader As SqlDataReader) As InvoiceLine
            Return New InvoiceLine With {
                .Id = Convert.ToInt32(reader("Id")),
                .InvoiceId = Convert.ToInt32(reader("InvoiceId")),
                .LineNumber = Convert.ToInt32(reader("LineNumber")),
                .ProductId = Convert.ToInt32(reader("ProductId")),
                .ProductCode = reader("ProductCode").ToString(),
                .ProductName = reader("ProductName").ToString(),
                .Quantity = Convert.ToDecimal(reader("Quantity")),
                .UnitPrice = Convert.ToDecimal(reader("UnitPrice")),
                .LineTotal = Convert.ToDecimal(reader("LineTotal"))
            }
        End Function

    End Class

End Namespace