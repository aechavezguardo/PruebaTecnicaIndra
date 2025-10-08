Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class Estudiante

    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property EstudianteId As Integer

    <Required(ErrorMessage:="Los nombres son obligatorios")>
    <StringLength(100, ErrorMessage:="Los nombres no puede tener más de 100 caracteres")>
    Public Property Nombres As String

    <Required(ErrorMessage:="Los apellidos son obligatorios")>
    <StringLength(100, ErrorMessage:="Los apellidos no puede tener más de 100 caracteres")>
    Public Property Apellidos As String

    <Required(ErrorMessage:="La edad es obligatoria")>
    <Range(1, 100, ErrorMessage:="La edad debe estar entre 1 y 100")>
    <RegularExpression("^\d+$", ErrorMessage:="El campo debe contener solo números")>
    Public Property Edad As Integer?

    <Required(ErrorMessage:="El sexo es obligatorio")>
    Public Property Sexo As Char?

    <Required(ErrorMessage:="El curso es obligatorio")>
    Public Property Curso As String

End Class