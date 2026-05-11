using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Evaluacion_1.Back
{
    public class Generica<T> where T : IPersona
    {
        private void Genericaguardar(T item);

        GenericaGuardar.add(item);
        

        public T _Guardar(T item)
        {
            return item;
        }

        public Generica()
        {
            List<T> list = new List<T>();



        }


        private void GenericaGuarda(string[] T)
        {
            list.Add(item);
        }










        //    //list<t> list = new list<t>(); list.add(item);

        //    T newItem = Activator.CreateInstance<T>();



        //}



        public void MostrarInformacion() 
        {
            
            Console.WriteLine($"ID: {Id}, DNI: {DNI}, Nombre: {Nombre}");
        }
    }
}
