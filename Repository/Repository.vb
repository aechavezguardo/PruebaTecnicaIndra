Imports System.Data.SqlClient

Public Class Repository

    Private Shared ReadOnly connectionString As String = System.Configuration.ConfigurationManager.ConnectionStrings("PruebaTecnica").ConnectionString
    Public Shared transaction As SqlTransaction

#Region "Estudiantes"
    Public Shared Function ObtenerEstudiantes() As List(Of Estudiante)
        Dim lista As New List(Of Estudiante)
        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("sp_SelectEstudiantes", con)
                cmd.CommandType = CommandType.StoredProcedure
                con.Open()
                Using dr = cmd.ExecuteReader()
                    While dr.Read()
                        lista.Add(New Estudiante With {
                                .EstudianteId = Convert.ToInt32(dr("EstudianteId")),
                                .Nombres = dr("Nombres").ToString(),
                                .Apellidos = dr("Apellidos").ToString(),
                                .Edad = If(dr("Edad") Is DBNull.Value, Nothing, Convert.ToInt32(dr("Edad"))),
                                .Sexo = If(dr("Sexo") Is DBNull.Value, Nothing, Convert.ToChar(dr("Sexo"))),
                                .Curso = dr("Curso").ToString()
                            })
                    End While
                End Using
            End Using
        End Using
        Return lista
    End Function

    Public Shared Sub InsertarEstudiante(est As Estudiante)
        Using con As New SqlConnection(connectionString)
            con.Open()
            transaction = con.BeginTransaction()
            Try
                Using cmd As New SqlCommand("sp_InsertEstudiante", con, transaction)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Nombres", est.Nombres)
                    cmd.Parameters.AddWithValue("@Apellidos", est.Apellidos)
                    cmd.Parameters.AddWithValue("@Edad", If(est.Edad.HasValue, est.Edad.Value, CType(DBNull.Value, Object)))
                    cmd.Parameters.AddWithValue("@Sexo", If(est.Sexo.HasValue, est.Sexo.Value, CType(DBNull.Value, Object)))
                    cmd.Parameters.AddWithValue("@Curso", If(est.Curso IsNot Nothing, est.Curso, CType(DBNull.Value, Object)))
                    cmd.ExecuteNonQuery()
                End Using
                transaction.Commit()
            Catch ex As Exception
                transaction.Rollback()
                Throw
            End Try
            con.Close()
        End Using
    End Sub

    Public Shared Sub ActualizarEstudiante(est As Estudiante)
        Using con As New SqlConnection(connectionString)
            con.Open()
            transaction = con.BeginTransaction()
            Try
                Using cmd As New SqlCommand("sp_UpdateEstudiante", con, transaction)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@EstudianteId", est.EstudianteId)
                    cmd.Parameters.AddWithValue("@Nombres", est.Nombres)
                    cmd.Parameters.AddWithValue("@Apellidos", est.Apellidos)
                    cmd.Parameters.AddWithValue("@Edad", If(est.Edad.HasValue, est.Edad.Value, CType(DBNull.Value, Object)))
                    cmd.Parameters.AddWithValue("@Sexo", If(est.Sexo.HasValue, est.Sexo.Value, CType(DBNull.Value, Object)))
                    cmd.Parameters.AddWithValue("@Curso", If(est.Curso IsNot Nothing, est.Curso, CType(DBNull.Value, Object)))
                    cmd.ExecuteNonQuery()
                End Using
                transaction.Commit()
            Catch ex As Exception
                transaction.Rollback()
            End Try
            con.Close()
        End Using
    End Sub

    Public Shared Sub EliminarEstudiante(id As Integer)
        Using con As New SqlConnection(connectionString)
            con.Open()
            transaction = con.BeginTransaction()
            Try
                Using cmd As New SqlCommand("sp_DeleteEstudiante", con, transaction)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@EstudianteId", id)
                    cmd.ExecuteNonQuery()
                End Using
                transaction.Commit()
            Catch ex As Exception
                transaction.Rollback()
            End Try
            con.Close()
        End Using
    End Sub

#End Region

#Region "Calificaciones"

    Public Shared Function ObtenerCalificaciones() As List(Of Calificacion)
        Dim lista As New List(Of Calificacion)
        Using con As New SqlConnection(connectionString)
            Using cmd As New SqlCommand("sp_SelectCalificaciones", con)
                cmd.CommandType = CommandType.StoredProcedure
                con.Open()
                Using dr = cmd.ExecuteReader()
                    While dr.Read()
                        lista.Add(New Calificacion With {
                                .CalificacionId = Convert.ToInt32(dr("CalificacionId")),
                                .EstudianteId = Convert.ToInt32(dr("EstudianteId")),
                                .Materia = dr("Materia").ToString(),
                                .Periodo = dr("Periodo").ToString(),
                                .Nota = Convert.ToDecimal(dr("Nota"))
                            })
                    End While
                End Using
            End Using
        End Using
        Return lista
    End Function

    Public Shared Sub InsertarCalificacion(cal As Calificacion)
        Using con As New SqlConnection(connectionString)
            con.Open()
            transaction = con.BeginTransaction()
            Try
                Using cmd As New SqlCommand("sp_InsertCalificacion", con, transaction)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@EstudianteId", cal.EstudianteId)
                    cmd.Parameters.AddWithValue("@Materia", cal.Materia)
                    cmd.Parameters.AddWithValue("@Periodo", cal.Periodo)
                    cmd.Parameters.AddWithValue("@Nota", cal.Nota)
                    cmd.ExecuteNonQuery()
                End Using
                transaction.Commit()
            Catch sqlEx As SqlException
                transaction.Rollback()
                If sqlEx.Number = 2627 Then
                    Throw New ApplicationException("Ya existe una calificación registrada para este estudiante, materia y período.")
                Else
                    Throw
                End If
            Catch ex As Exception
                transaction.Rollback()
                Throw
            End Try
            con.Close()
        End Using
    End Sub

    Public Shared Sub ActualizarCalificacion(cal As Calificacion)
        Using con As New SqlConnection(connectionString)
            con.Open()
            transaction = con.BeginTransaction()
            Try
                Using cmd As New SqlCommand("sp_UpdateCalificacion", con, transaction)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CalificacionId", cal.CalificacionId)
                    cmd.Parameters.AddWithValue("@EstudianteId", cal.EstudianteId)
                    cmd.Parameters.AddWithValue("@Materia", cal.Materia)
                    cmd.Parameters.AddWithValue("@Periodo", cal.Periodo)
                    cmd.Parameters.AddWithValue("@Nota", cal.Nota)
                    cmd.ExecuteNonQuery()
                End Using
                transaction.Commit()
            Catch ex As Exception
                transaction.Rollback()
                Throw
            End Try
            con.Close()
        End Using
    End Sub

    Public Shared Sub EliminarCalificacion(id As Integer)
        Using con As New SqlConnection(connectionString)
            con.Open()
            transaction = con.BeginTransaction()
            Try
                Using cmd As New SqlCommand("sp_DeleteCalificacion", con, transaction)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CalificacionId", id)
                    cmd.ExecuteNonQuery()
                End Using
                transaction.Commit()
            Catch ex As Exception
                transaction.Rollback()
                Throw
            End Try
            con.Close()
        End Using
    End Sub

#End Region

End Class
