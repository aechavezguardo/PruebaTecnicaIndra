@ModelType PruebaTecnica.Estudiante
@Code
    ViewData("Title") = "Edit"
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code

@Using (Html.BeginForm())
    @Html.AntiForgeryToken()

    @<div class="container px-4 py-4 border rounded shadow-sm bg-light">
        <h4 class="mb-3 text-center">Datos del Estudiante</h4>

        @Html.ValidationSummary(True, "", New With {.class = "alert alert-danger"})

        @Html.HiddenFor(Function(model) model.EstudianteId)

        <div class="row g-3">

            @Html.HiddenFor(Function(model) model.EstudianteId)

            <div class="col-12 col-md-6">
                @Html.LabelFor(Function(model) model.Nombres, htmlAttributes:=New With {.class = "form-label"})
                @Html.EditorFor(Function(model) model.Nombres, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Ingrese nombres"}})
                @Html.ValidationMessageFor(Function(model) model.Nombres, "", New With {.class = "text-danger"})
            </div>

            <div class="col-12 col-md-6">
                @Html.LabelFor(Function(model) model.Apellidos, htmlAttributes:=New With {.class = "form-label"})
                @Html.EditorFor(Function(model) model.Apellidos, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Ingrese apellidos"}})
                @Html.ValidationMessageFor(Function(model) model.Apellidos, "", New With {.class = "text-danger"})
            </div>

            <div class="col-12 col-md-6">
                @Html.LabelFor(Function(model) model.Edad, htmlAttributes:=New With {.class = "form-label"})
                @Html.EditorFor(Function(model) model.Edad, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Edad del estudiante"}})
                @Html.ValidationMessageFor(Function(model) model.Edad, "", New With {.class = "text-danger"})
            </div>

            <div class="col-12 col-md-6">
                @Html.LabelFor(Function(model) model.Sexo, htmlAttributes:=New With {.class = "form-label"})
                @Html.EditorFor(Function(model) model.Sexo, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "M / F"}})
                @Html.ValidationMessageFor(Function(model) model.Sexo, "", New With {.class = "text-danger"})
            </div>

            <div class="col-12 col-md-6">
                @Html.LabelFor(Function(model) model.Curso, htmlAttributes:=New With {.class = "form-label"})
                @Html.EditorFor(Function(model) model.Curso, New With {.htmlAttributes = New With {.class = "form-control", .placeholder = "Curso actual"}})
                @Html.ValidationMessageFor(Function(model) model.Curso, "", New With {.class = "text-danger"})
            </div>

        </div>

        <div class="row mt-4 justify-content-center gx-3">
            <div class="col-6 col-md-3">
                @Html.ActionLink("← Regresar", "Index", Nothing, New With {.class = "btn btn-danger w-100"})
            </div>
            <div class="col-6 col-md-3">
                <button type="submit" class="btn btn-success w-100">
                    <i class="bi bi-check2-circle me-2"></i> Guardar
                </button>
            </div>
        </div>
    </div>
End Using

<br />

@Section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section
