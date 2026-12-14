Imports System.Collections.Generic
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Data
Imports Microsoft.Data.SqlClient
Namespace Services

    Public Class SupplierService

        Private ReadOnly _db As DatabaseService

        Public Sub New(databaseService As DatabaseService)
            _db = databaseService
        End Sub

        Public Function GetAll() As List(Of Supplier)
            Dim suppliers As New List(Of Supplier)()

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT Id, Code, Name, ContactPerson, Phone, Email, Address, IsActive, CreatedAt FROM Suppliers WHERE IsActive = 1 ORDER BY Code"

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            suppliers.Add(MapSupplier(reader))
                        End While
                    End Using
                End Using
            End Using

            Return suppliers
        End Function

        Public Function GetById(id As Integer) As Supplier
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT Id, Code, Name, ContactPerson, Phone, Email, Address, IsActive, CreatedAt FROM Suppliers WHERE Id = @Id"
                    cmd.Parameters.AddWithValue("@Id", id)

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return MapSupplier(reader)
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        Public Function Insert(supplier As Supplier) As Integer
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        INSERT INTO Suppliers (Code, Name, ContactPerson, Phone, Email, Address, IsActive, CreatedAt)
                        VALUES (@Code, @Name, @ContactPerson, @Phone, @Email, @Address, @IsActive, GETDATE());
                        SELECT SCOPE_IDENTITY();
                    </sql>.Value

                    cmd.Parameters.AddWithValue("@Code", supplier.Code)
                    cmd.Parameters.AddWithValue("@Name", supplier.Name)
                    cmd.Parameters.AddWithValue("@ContactPerson", If(supplier.ContactPerson, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Phone", If(supplier.Phone, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Email", If(supplier.Email, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Address", If(supplier.Address, DBNull.Value))
                    cmd.Parameters.AddWithValue("@IsActive", supplier.IsActive)

                    Return Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        End Function

        Public Function Update(supplier As Supplier) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        UPDATE Suppliers
                        SET Code = @Code, Name = @Name, ContactPerson = @ContactPerson,
                            Phone = @Phone, Email = @Email, Address = @Address, IsActive = @IsActive
                        WHERE Id = @Id
                    </sql>.Value

                    cmd.Parameters.AddWithValue("@Id", supplier.Id)
                    cmd.Parameters.AddWithValue("@Code", supplier.Code)
                    cmd.Parameters.AddWithValue("@Name", supplier.Name)
                    cmd.Parameters.AddWithValue("@ContactPerson", If(supplier.ContactPerson, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Phone", If(supplier.Phone, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Email", If(supplier.Email, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Address", If(supplier.Address, DBNull.Value))
                    cmd.Parameters.AddWithValue("@IsActive", supplier.IsActive)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        End Function

        Public Function Delete(id As Integer) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "UPDATE Suppliers SET IsActive = 0 WHERE Id = @Id"
                    cmd.Parameters.AddWithValue("@Id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        End Function

        Public Function CodeExists(code As String, excludeId As Integer?) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    If excludeId.HasValue Then
                        cmd.CommandText = "SELECT COUNT(*) FROM Suppliers WHERE Code = @Code AND Id <> @Id"
                        cmd.Parameters.AddWithValue("@Id", excludeId.Value)
                    Else
                        cmd.CommandText = "SELECT COUNT(*) FROM Suppliers WHERE Code = @Code"
                    End If
                    cmd.Parameters.AddWithValue("@Code", code)
                    Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                End Using
            End Using
        End Function

        Private Function MapSupplier(reader As Object) As Supplier
            Dim r = DirectCast(reader, Microsoft.Data.SqlClient.SqlDataReader)
            Return New Supplier With {
                .Id = Convert.ToInt32(r("Id")),
                .Code = r("Code").ToString(),
                .Name = r("Name").ToString(),
                .ContactPerson = If(IsDBNull(r("ContactPerson")), Nothing, r("ContactPerson").ToString()),
                .Phone = If(IsDBNull(r("Phone")), Nothing, r("Phone").ToString()),
                .Email = If(IsDBNull(r("Email")), Nothing, r("Email").ToString()),
                .Address = If(IsDBNull(r("Address")), Nothing, r("Address").ToString()),
                .IsActive = Convert.ToBoolean(r("IsActive")),
                .CreatedAt = Convert.ToDateTime(r("CreatedAt"))
            }
        End Function

    End Class

End Namespace