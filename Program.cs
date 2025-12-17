using System;
using System.Collections.Generic;

namespace AgendaTelefonica
{
    // Registro: Contacto
    class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Estructura de datos: Lista de contactos
            List<Contacto> agenda = new List<Contacto>();

            agenda.Add(new Contacto
            {
                Nombre = "Juan Pérez",
                Telefono = "0991234567",
                Correo = "juan@email.com"
            });

            agenda.Add(new Contacto
            {
                Nombre = "María López",
                Telefono = "0987654321",
                Correo = "maria@email.com"
            });

            Console.WriteLine("AGENDA TELEFÓNICA\n");

            foreach (Contacto c in agenda)
            {
                Console.WriteLine("Nombre: " + c.Nombre);
                Console.WriteLine("Teléfono: " + c.Telefono);
                Console.WriteLine("Correo: " + c.Correo);
                Console.WriteLine("--------------------------");
            }

            Console.ReadKey();
        }
    }
}
