using BooksProject.Models.Entities;

namespace BooksProject.Models.Ling;

/*
    Una clase que no se puede instanciar
    SOLO SE MANDA A LLAMAR
    console.log()
    console.writeLine()
    
    Para evitar:
        new where()
*/

public static class Where
{
    /*
        Definamos una clase Estudiante. Un estudiante tiene una colección de Calificaciones,
        que son números. Podemos calcular el promedio de calificaciones para cada estudiante,
        por ejemplo, si las calificaciones de un estudiante son 3,4,5, el promedio de este estudiante
        es 4.

        Implementa el método GetScholarshipCandidates, que encontrará a todos aquellos estudiantes
        cuyo promedio de calificaciones sea superior a 4.6.

        Por ejemplo, consideremos a los siguientes estudiantes:
            *Cathy tiene calificaciones 4,4,6 lo que da un promedio de 4.66
            *Martin tiene calificaciones 5,5,5,3 lo que da un promedio de 4.5
            *Bethy tiene calificaciones 6,5,5,3 lo que da un promedio de 4.75

        Para estos estudiantes, el método GetScholarshipCandidates deberá devolver
        la colección de Estudiantes que incluya a Cathy y Bethy.

        Si un estudiante no tiene ninguna calificación, asumimos que su promedio es 0.
    */
    public static List<Student> GetScholarshipCandidates(List<Student> students)
    {
        var studentsFiltered  = students
            .Where(s => s.Marks.Average() > 9.5 )
            .OrderByDescending(s => s.Marks.Average())
            .ToList();
        return studentsFiltered;
    }
}