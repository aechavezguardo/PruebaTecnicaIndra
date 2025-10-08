Imports System.Web.Mvc

Namespace Controllers

    Public Class CalificacionController
        Inherits Controller

        ' GET: Calificacion
        Function Index() As ActionResult
            Dim lista = Repository.ObtenerCalificaciones()
            For Each cal In lista
                cal.Estudiante = Repository.ObtenerEstudiantes().FirstOrDefault(Function(e) e.EstudianteId = cal.EstudianteId)
            Next
            Return View(lista)
        End Function

        ' GET: Calificacion/Details/5
        Function Details(id As Integer) As ActionResult
            Dim cal = Repository.ObtenerCalificaciones().FirstOrDefault(Function(c) c.CalificacionId = id)
            If cal Is Nothing Then
                Return HttpNotFound()
            End If
            Return View(cal)
        End Function

        ' GET: Calificacion/Create
        Function Create() As ActionResult
            Dim estudiantes = Repository.ObtenerEstudiantes()
            Dim estudiantesList = estudiantes.Select(Function(e) New With {Key .EstudianteId = e.EstudianteId, Key .NombreCompleto = e.Nombres & " " & e.Apellidos}).ToList()
            ViewBag.EstudianteList = New SelectList(estudiantesList, "EstudianteId", "NombreCompleto")
            Return View()
        End Function

        ' POST: Calificacion/Create
        <HttpPost>
        Function Create(cal As Calificacion) As ActionResult
            If ModelState.IsValid Then
                Try
                    Repository.InsertarCalificacion(cal)
                    TempData("Success") = "¡Calificación registrada con éxito!"
                    Return RedirectToAction("Index")
                Catch ex As ApplicationException
                    TempData("Error") = ex.Message
                Catch ex As Exception
                    TempData("Error") = "Ocurrió un error al guardar la calificación."
                End Try
            End If
            Dim estudiantes = Repository.ObtenerEstudiantes()
            Dim estudiantesList = estudiantes.Select(Function(e) New With {Key .EstudianteId = e.EstudianteId, Key .NombreCompleto = e.Nombres & " " & e.Apellidos}).ToList()
            ViewBag.EstudianteList = New SelectList(estudiantesList, "EstudianteId", "NombreCompleto")
            Return View(cal)
        End Function

        ' GET: Calificacion/Edit/5
        Function Edit(id As Integer) As ActionResult
            Dim cal = Repository.ObtenerCalificaciones().FirstOrDefault(Function(c) c.CalificacionId = id)
            If cal Is Nothing Then
                Return HttpNotFound()
            End If
            Dim estudiantes = Repository.ObtenerEstudiantes()
            Dim estudiantesList = estudiantes.Select(Function(e) New With {Key .EstudianteId = e.EstudianteId, Key .NombreCompleto = e.Nombres & " " & e.Apellidos}).ToList()
            ViewBag.EstudianteList = New SelectList(estudiantesList, "EstudianteId", "NombreCompleto", cal.EstudianteId)
            Return View(cal)
        End Function

        ' POST: Calificacion/Edit/5
        <HttpPost>
        Function Edit(cal As Calificacion) As ActionResult
            If ModelState.IsValid Then
                Try
                    Repository.ActualizarCalificacion(cal)
                    TempData("Success") = "¡Calificación registrada con éxito!"
                    Return RedirectToAction("Index")
                Catch ex As ApplicationException
                    TempData("Error") = ex.Message
                Catch ex As Exception
                    TempData("Error") = "Ocurrió un error al guardar la calificación."
                End Try
            End If
            Dim estudiantes = Repository.ObtenerEstudiantes()
            Dim estudiantesList = estudiantes.Select(Function(e) New With {Key .EstudianteId = e.EstudianteId, Key .NombreCompleto = e.Nombres & " " & e.Apellidos}).ToList()
            ViewBag.EstudianteList = New SelectList(estudiantesList, "EstudianteId", "NombreCompleto", cal.EstudianteId)
            Return View(cal)
        End Function

        ' POST: Calificacion/Delete/5
        <HttpPost, ActionName("Delete")>
        Function Delete(id As Integer) As ActionResult
            Repository.EliminarCalificacion(id)
            Return RedirectToAction("Index")
        End Function

    End Class

End Namespace