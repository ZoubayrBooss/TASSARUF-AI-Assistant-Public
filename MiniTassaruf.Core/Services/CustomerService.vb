Imports System.Collections.Generic
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Data
Imports Microsoft.Data.SqlClient
Namespace Services

    ''' <summary>
    ''' Handles all customer CRUD operations.
    ''' </summary>
    Public Class CustomerService

        Private ReadOnly _db As DatabaseService

        Public Sub New(databaseService As DatabaseService)
            _db = databaseService
        End Sub

        ''' <summary>
        ''' Returns all customers, ordered by code.
        ''' </summary>
        Public Function GetAll() As List(Of Customer)
            Dim customers As New List(Of Customer)()

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT Id, Code, Name, Phone, Email, Address, IsActive, CreatedAt FROM Customers WHERE IsActive = 1 ORDER BY Code"

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            customers.Add(MapCustomer(reader))
                        End While
                    End Using
                End Using
            End Using

            Return customers
        End Function

        ''' <summary>
        ''' Returns a single customer by Id, or Nothing if not found.
        ''' </summary>
        Public Function GetById(id As Integer) As Customer
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT Id, Code, Name, Phone, Email, Address, IsActive, CreatedAt FROM Customers WHERE Id = @Id"
                    cmd.Parameters.AddWithValue("@Id", id)

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return MapCustomer(reader)
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        ''' <summary>
        ''' Inserts a new customer. Returns the new Id.
        ''' </summary>
        Public Function Insert(customer As Customer) As Integer
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        INSERT INTO Customers (Code, Name, Phone, Email, Address, IsActive, CreatedAt)
                        VALUES (@Code, @Name, @Phone, @Email, @Address, @IsActive, GETDATE());
                        SELECT SCOPE_IDENTITY();
                    </sql>.Value

                    cmd.Parameters.AddWithValue("@Code", customer.Code)
                    cmd.Parameters.AddWithValue("@Name", customer.Name)
                    cmd.Parameters.AddWithValue("@Phone", If(customer.Phone, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Email", If(customer.Email, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Address", If(customer.Address, DBNull.Value))
                    cmd.Parameters.AddWithValue("@IsActive", customer.IsActive)

                    Return Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Updates an existing customer. Returns True if a row was affected.
        ''' </summary>
        Public Function Update(customer As Customer) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        UPDATE Customers
                        SET Code = @Code,
                            Name = @Name,
                            Phone = @Phone,
                            Email = @Email,
                            Address = @Address,
                            IsActive = @IsActive
                        WHERE Id = @Id
                    </sql>.Value

                    cmd.Parameters.AddWithValue("@Id", customer.Id)
                    cmd.Parameters.AddWithValue("@Code", customer.Code)
                    cmd.Parameters.AddWithValue("@Name", customer.Name)
                    cmd.Parameters.AddWithValue("@Phone", If(customer.Phone, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Email", If(customer.Email, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Address", If(customer.Address, DBNull.Value))
                    cmd.Parameters.AddWithValue("@IsActive", customer.IsActive)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Soft-deletes a customer (sets IsActive = False).
        ''' </summary>
        Public Function Delete(id As Integer) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "UPDATE Customers SET IsActive = 0 WHERE Id = @Id"
                    cmd.Parameters.AddWithValue("@Id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Checks if a customer code already exists (excluding a specific Id for updates).
        ''' </summary>
        Public Function CodeExists(code As String, excludeId As Integer?) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    If excludeId.HasValue Then
                        cmd.CommandText = "SELECT COUNT(*) FROM Customers WHERE Code = @Code AND Id <> @Id"
                        cmd.Parameters.AddWithValue("@Id", excludeId.Value)
                    Else
                        cmd.CommandText = "SELECT COUNT(*) FROM Customers WHERE Code = @Code"
                    End If
                    cmd.Parameters.AddWithValue("@Code", code)
                    Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Maps a SqlDataReader row to a Customer object.
        ''' </summary>
        Private Function MapCustomer(reader As Object) As Customer
            ' reader is actually SqlDataReader — we keep it as Object for simplicity
            Dim r = DirectCast(reader, Microsoft.Data.SqlClient.SqlDataReader)
            Return New Customer With {
                .Id = Convert.ToInt32(r("Id")),
                .Code = r("Code").ToString(),
                .Name = r("Name").ToString(),
                .Phone = If(IsDBNull(r("Phone")), Nothing, r("Phone").ToString()),
                .Email = If(IsDBNull(r("Email")), Nothing, r("Email").ToString()),
                .Address = If(IsDBNull(r("Address")), Nothing, r("Address").ToString()),
                .IsActive = Convert.ToBoolean(r("IsActive")),
                .CreatedAt = Convert.ToDateTime(r("CreatedAt"))
            }
        End Function

    End Class

End Namespace