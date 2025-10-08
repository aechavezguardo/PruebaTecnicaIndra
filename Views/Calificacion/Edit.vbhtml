@ModelType PruebaTecnica.Calificacion
@Code
    ViewData("Title") = "Edit"
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code

<h2>Edit</h2>

@Using (Html.BeginForm())
    @Html.AntiForgeryToken()

    @<div class="container px-4 py-4 border rounded shadow-sm bg-light">
        <h4 class="mb-3 text-center">Registrar Calificación</h4>

        <br />

        @Html.ValidationSummary(True, "", New With {.class = "alert alert-danger"})

     <div class="row g-3">

         @Html.HiddenFor(Function(model) model.CalificacionId)

         <div class="col-12 col-md-6">
             @Html.LabelFor(Function(model) model.EstudianteId, htmlAttributes:=New With {.class = "form-label"})
             @Html.DropDownList("EstudianteId", CType(ViewBag.EstudianteList, SelectList), "Seleccione un Estudiante", New With {.class = "form-select"})
             @Html.ValidationMessageFor(Function(model) model.EstudianteId, "", New With {.class = "text-danger"})
         </div>

         <div class="col-12 col-md-6">
             @Html.LabelFor(Function(model) model.Materia, htmlAttributes:=New With {.class = "form-label"})
             @Html.EditorFor(Function(model) model.Materia, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Ingrese materia"}})
             @Html.ValidationMessageFor(Function(model) model.Materia, "", New With {.class = "text-danger"})
         </div>

         <div class="col-12 col-md-6">
             @Html.LabelFor(Function(model) model.Periodo, htmlAttributes:=New With {.class = "form-label"})
             @Html.EditorFor(Function(model) model.Periodo, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Ingrese periodo"}})
             @Html.ValidationMessageFor(Function(model) model.Periodo, "", New With {.class = "text-danger"})
         </div>

         <div class="col-12 col-md-6">
             @Html.LabelFor(Function(model) model.Nota, htmlAttributes:=New With {.class = "form-label"})
             @Html.EditorFor(Function(model) model.Nota, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Ingrese nota"}})
             @Html.ValidationMessageFor(Function(model) model.Nota, "", New With {.class = "text-danger"})
         </div>

     </div>

        <div class="row mt-4 justify-content-center gx-3">
            <div class="col-6 col-md-3">
                @Html.ActionLink("← Regresar", "Index", Nothing, New With {.class = "btn btn-danger w-50"})
            </div>
            <div class="col-6 col-md-3">
                <button type="submit" class="btn btn-success w-50">
                    <i class="bi bi-check2-circle me-2"></i> Guardar
                </button>
            </div>
        </div>

    </div>
End Using

@Section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section
