Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class Calificacion

    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property CalificacionId As Integer

    <Required(ErrorMessage:="El estudiante es obligatorio")>
    <Display(Name:="Estudiante")>
    Public Property EstudianteId As Integer

    <Required(ErrorMessage:="La materia es obligatoria")>
    <StringLength(100, ErrorMessage:="La materia no puede tener más de 100 caracteres")>
    Public Property Materia As String

    <Required(ErrorMessage:="El período es obligatoria")>
    <Range(1, 4, ErrorMessage:="El período debe estar entre 1 y 4")>
    <RegularExpression("^\d+$", ErrorMessage:="El campo debe contener solo números")>
    Public Property Periodo As Integer

    <Range(1.0, 10.0, ErrorMessage:="La nota debe estar entre 1 y 10")>
    <RegularExpression("^\d+(\.\d{1,2})?$", ErrorMessage:="Solo se permiten números decimales con hasta 2 decimales")>
    Public Property Nota As Decimal

    Public Property Estudiante As Estudiante

End Class
