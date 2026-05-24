Imports System.Data.SqlClient

Public Class DBConnection

    Public con As New SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=WasteManagementDB;Integrated Security=True")

End Class