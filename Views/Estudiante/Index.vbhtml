@ModelType IEnumerable(Of PruebaTecnica.Estudiante)
@Code
    ViewData("Title") = "Index"
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code

<h2>Listado de Estudiantes</h2>

<br />

<p>
    <a href="@Url.Action("Create")" class="btn btn-primary btn-sm">
        <i class="bi bi-plus-sm me-1"></i> Agregar
    </a>
</p>

<table id="estudiantesTable" class="table table-striped table-hover">
    <thead class="table-dark">
        <tr>
            <th>Nombres</th>
            <th>Apellidos</th>
            <th>Edad</th>
            <th>Sexo</th>
            <th>Curso</th>
            <th>Acciones</th>
        </tr>
    </thead>
    <tbody>
        @For Each est In Model
            @<tr>
                <td>@est.Nombres</td>
                <td>@est.Apellidos</td>
                <td>@est.Edad</td>
                <td>@est.Sexo</td>
                <td>@est.Curso</td>
                <td>
                    <a href="@Url.Action("Edit", New With {.id = est.EstudianteId})" class="btn btn-sm btn-primary me-1">Editar</a>
                    <form action="@Url.Action("Delete", New With {.id = est.EstudianteId})"
                          method="post"
                          class="d-inline"
                          onsubmit="confirmDelete(this); return false;">
                        <button type="submit" class="btn btn-sm btn-danger">Eliminar</button>
                    </form>
                </td>
            </tr>
        Next
    </tbody>
</table>

<script>
    $(document).ready(function () {
        $('#estudiantesTable').DataTable({
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json'
            }
        });

        @If TempData("Error") IsNot Nothing Then
    @<text>
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: '@TempData("Error")',
            confirmButtonColor: '#a450e1'
        });
    </text>
End If

@If TempData("Success") IsNot Nothing Then
    @<text>
        Swal.fire({
            icon: 'success',
            title: 'Éxito',
            text: '@TempData("Success")',
            confirmButtonColor: '#28a745'
        });
    </text>
End If
    });

    function confirmDelete(formElement) {
        event.preventDefault();

        Swal.fire({
            title: '¿Estás seguro?',
            text: "Esta acción no se puede deshacer.",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#d33',
            cancelButtonColor: '#3085d6',
            confirmButtonText: 'Sí, eliminar',
            cancelButtonText: 'Cancelar'
        }).then((result) => {
            if (result.isConfirmed) {
                formElement.submit();
            }
        });
    }

</script>