@ModelType IEnumerable(Of PruebaTecnica.Calificacion)
@Code
    ViewData("Title") = "Index"
    Layout = "~/Views/Shared/_Layout.vbhtml"
End Code

<h2>Calificaciones</h2>

<br />

<p>
    <a href="@Url.Action("Create")" class="btn btn-primary btn-sm">
        <i class="bi bi-plus-sm me-1"></i> Agregar
    </a>
</p>

<table id="calificacionesTable" class="table table-striped table-hover">
    <thead class="table-dark">
        <tr>
            <th>Estudiante</th>
            <th>Materia</th>
            <th>Periodo</th>
            <th>Nota</th>
            <th>Acciones</th>
        </tr>
    </thead>
    @For Each item In Model
        @<tr>
            <td>@item.Estudiante.Nombres @item.Estudiante.Apellidos</td>
            <td>@item.Materia</td>
            <td>@item.Periodo</td>
            <td>@item.Nota</td>
            <td>
                <a href="@Url.Action("Edit", New With {.id = item.CalificacionId})" class="btn btn-sm btn-primary me-1">Editar</a>
                <form action="@Url.Action("Delete", New With {.id = item.CalificacionId})"
                      method="post"
                      class="d-inline"
                      onsubmit="confirmDelete(this); return false;">
                    <button type="submit" class="btn btn-sm btn-danger">Eliminar</button>
                </form>
            </td>
        </tr>
    Next
</table>

<script>
        $(document).ready(function () {
            $('#calificacionesTable').DataTable({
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