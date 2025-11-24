using System;

namespace Búsqueda_de_objetos_en_una_colección
{
    public class Estudiantes
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public Estudiantes() { }

        public Estudiantes(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }

        public override string ToString()
        {
            return $"Id={Id}, Nombre={Nombre}";
        }
    }
}
