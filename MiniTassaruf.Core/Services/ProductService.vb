Imports System.Collections.Generic
Imports MiniTassaruf.Core.Models
Imports MiniTassaruf.Data
Imports Microsoft.Data.SqlClient
Namespace Services

    Public Class ProductService

        Private ReadOnly _db As DatabaseService

        Public Sub New(databaseService As DatabaseService)
            _db = databaseService
        End Sub

        Public Function GetAll() As List(Of Product)
            Dim products As New List(Of Product)()

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        SELECT p.Id, p.Code, p.Name, p.Description, p.CategoryId,
                               c.Name AS CategoryName, p.UnitPrice, p.StockQuantity,
                               p.IsActive, p.CreatedAt
                        FROM Products p
                        LEFT JOIN Categories c ON p.CategoryId = c.Id
                        WHERE p.IsActive = 1
                        ORDER BY p.Code
                    </sql>.Value

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            products.Add(MapProduct(reader))
                        End While
                    End Using
                End Using
            End Using

            Return products
        End Function

        Public Function GetById(id As Integer) As Product
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        SELECT p.Id, p.Code, p.Name, p.Description, p.CategoryId,
                               c.Name AS CategoryName, p.UnitPrice, p.StockQuantity,
                               p.IsActive, p.CreatedAt
                        FROM Products p
                        LEFT JOIN Categories c ON p.CategoryId = c.Id
                        WHERE p.Id = @Id
                    </sql>.Value
                    cmd.Parameters.AddWithValue("@Id", id)

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Return MapProduct(reader)
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        Public Function Insert(product As Product) As Integer
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        INSERT INTO Products (Code, Name, Description, CategoryId, UnitPrice, StockQuantity, IsActive, CreatedAt)
                        VALUES (@Code, @Name, @Description, @CategoryId, @UnitPrice, @StockQuantity, @IsActive, GETDATE());
                        SELECT SCOPE_IDENTITY();
                    </sql>.Value

                    cmd.Parameters.AddWithValue("@Code", product.Code)
                    cmd.Parameters.AddWithValue("@Name", product.Name)
                    cmd.Parameters.AddWithValue("@Description", If(product.Description, DBNull.Value))
                    cmd.Parameters.AddWithValue("@CategoryId", If(product.CategoryId.HasValue, product.CategoryId.Value, DBNull.Value))
                    cmd.Parameters.AddWithValue("@UnitPrice", product.UnitPrice)
                    cmd.Parameters.AddWithValue("@StockQuantity", product.StockQuantity)
                    cmd.Parameters.AddWithValue("@IsActive", product.IsActive)

                    Return Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        End Function

        Public Function Update(product As Product) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = <sql>
                        UPDATE Products
                        SET Code = @Code, Name = @Name, Description = @Description,
                            CategoryId = @CategoryId, UnitPrice = @UnitPrice,
                            StockQuantity = @StockQuantity, IsActive = @IsActive
                        WHERE Id = @Id
                    </sql>.Value

                    cmd.Parameters.AddWithValue("@Id", product.Id)
                    cmd.Parameters.AddWithValue("@Code", product.Code)
                    cmd.Parameters.AddWithValue("@Name", product.Name)
                    cmd.Parameters.AddWithValue("@Description", If(product.Description, DBNull.Value))
                    cmd.Parameters.AddWithValue("@CategoryId", If(product.CategoryId.HasValue, product.CategoryId.Value, DBNull.Value))
                    cmd.Parameters.AddWithValue("@UnitPrice", product.UnitPrice)
                    cmd.Parameters.AddWithValue("@StockQuantity", product.StockQuantity)
                    cmd.Parameters.AddWithValue("@IsActive", product.IsActive)

                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        End Function

        Public Function Delete(id As Integer) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "UPDATE Products SET IsActive = 0 WHERE Id = @Id"
                    cmd.Parameters.AddWithValue("@Id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        End Function

        Public Function CodeExists(code As String, excludeId As Integer?) As Boolean
            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    If excludeId.HasValue Then
                        cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE Code = @Code AND Id <> @Id"
                        cmd.Parameters.AddWithValue("@Id", excludeId.Value)
                    Else
                        cmd.CommandText = "SELECT COUNT(*) FROM Products WHERE Code = @Code"
                    End If
                    cmd.Parameters.AddWithValue("@Code", code)
                    Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                End Using
            End Using
        End Function

        Public Function GetCategories() As List(Of Category)
            Dim categories As New List(Of Category)()

            Using conn = _db.GetErpConnection()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT Id, Name FROM Categories ORDER BY Name"

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            categories.Add(New Category With {
                                .Id = Convert.ToInt32(reader("Id")),
                                .Name = reader("Name").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using

            Return categories
        End Function

        Private Function MapProduct(reader As Object) As Product
            Dim r = DirectCast(reader, Microsoft.Data.SqlClient.SqlDataReader)
            Return New Product With {
                .Id = Convert.ToInt32(r("Id")),
                .Code = r("Code").ToString(),
                .Name = r("Name").ToString(),
                .Description = If(IsDBNull(r("Description")), Nothing, r("Description").ToString()),
                .CategoryId = If(IsDBNull(r("CategoryId")), Nothing, Convert.ToInt32(r("CategoryId"))),
                .CategoryName = If(IsDBNull(r("CategoryName")), Nothing, r("CategoryName").ToString()),
                .UnitPrice = Convert.ToDecimal(r("UnitPrice")),
                .StockQuantity = Convert.ToDecimal(r("StockQuantity")),
                .IsActive = Convert.ToBoolean(r("IsActive")),
                .CreatedAt = Convert.ToDateTime(r("CreatedAt"))
            }
        End Function

    End Class

End Namespace