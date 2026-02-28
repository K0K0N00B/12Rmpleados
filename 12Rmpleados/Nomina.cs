using System;
using System.Collections.Generic;

namespace NominaApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿Cuantos empleados desea registrar?: ");
            int n = int.Parse(Console.ReadLine());
            Employee[] listaEmpleados = new Employee[n];

            float sumaSueldos = 0;
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n Registro del Empleado {i + 1}");
                Console.Write("nombre: ");
                string nombre = Console.ReadLine();
                Console.Write("Categoría: ");
                string categoria = Console.ReadLine();
                Console.Write("ID: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("sueldo: ");
                float sueldo = float.Parse(Console.ReadLine());
                
                listaEmpleados[i] = new Employee(nombre, categoria, id, sueldo);
                

                sumaSueldos += listaEmpleados[i].GetSalary();
            }
            
            float promedio = sumaSueldos / n;

            Console.WriteLine("\n========================================");
            Console.WriteLine($"El promedio de los sueldos es: ${promedio:F2}");
            Console.WriteLine("========================================");
            
            Console.Write("Los siguientes empleados ganan menos del promedio: ");
            
            List<string> debajodelPromedio = new List<string>();
            foreach (Employee emp in listaEmpleados)
            {
                if (emp.GetSalary() < promedio)
                {
                    debajodelPromedio.Add(emp.name);
                }
            }

            if (debajodelPromedio.Count > 0)
                
            {
                Console.WriteLine(string.Join(", ", debajodelPromedio) + ".");
            }
            else
            {
                Console.WriteLine("Ninguno.");
            }

            Console.WriteLine("\nPresione cualquier tecla para acabar...");
            Console.ReadKey();
        }
    }
}