Imports System.Web.Mvc
Imports WebGrease.Css

Namespace Controllers
    Public Class EstudianteController
        Inherits Controller

        ' GET: Estudiante
        Function Index() As ActionResult
            Dim lista = Repository.ObtenerEstudiantes()
            Return View(lista)
        End Function

        ' GET: Estudiante/Details/5
        Function Details(ByVal id As Integer) As ActionResult
            Return View()
        End Function

        ' GET: Estudiante/Create
        Function Create() As ActionResult
            Return View()
        End Function

        ' POST: Estudiante/Create
        <HttpPost()>
        Function Create(est As Estudiante) As ActionResult
            Try
                If ModelState.IsValid Then
                    Repository.InsertarEstudiante(est)
                    TempData("Success") = "¡Estudiante registrado con éxito!"
                    Return RedirectToAction("Index")
                End If
            Catch ex As ApplicationException
                TempData("Error") = ex.Message
            Catch ex As Exception
                TempData("Error") = "Ocurrió un error al guardar el estudiante."
            End Try
            Return View(est)
        End Function

        ' GET: Estudiante/Edit/5
        Function Edit(id As Integer) As ActionResult
            Dim est = Repository.ObtenerEstudiantes().FirstOrDefault(Function(e) e.EstudianteId = id)
            If est Is Nothing Then
                Return HttpNotFound()
            End If
            Return View(est)
        End Function

        ' POST: Estudiante/Edit/5
        <HttpPost>
        Function Edit(est As Estudiante) As ActionResult
            If ModelState.IsValid Then
                Try
                    Repository.ActualizarEstudiante(est)
                    TempData("Success") = "¡Estudiante actualizado con éxito!"
                    Return RedirectToAction("Index")
                Catch ex As ApplicationException
                    TempData("Error") = ex.Message
                Catch ex As Exception
                    TempData("Error") = "Ocurrió un error al guardar el estudiante."
                End Try
            End If
            Return View(est)
        End Function

        ' POST: Estudiante/Delete/5
        <HttpPost, ActionName("Delete")>
        Function Delete(id As Integer) As ActionResult
            Repository.EliminarEstudiante(id)
            Return RedirectToAction("Index")
        End Function
    End Class
End Namespace