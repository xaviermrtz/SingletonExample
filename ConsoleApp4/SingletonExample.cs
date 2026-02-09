using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploSingleton
{
    public class SingletonExample1
    {
        //  los metodos estaticos son los que no es necesario 
        // crear una instancia de las clases para que puedan ser utilizados
        public static SingletonExample1 instancia;
        public string nombre = "Carla Maria";
        // crear un constructor
        // el constructor debe ser privado para evitar
        // que se instancie desde afuera de la clase
        private SingletonExample1()
        {
            // que se ejecute a logica  de activacion
        }

        // se crea un metodo con el cual se va a verificar
        // si ya existe una instancia de la clase

        public static SingletonExample1 getinstance()
        {

            if (instancia == null)
            {
                instancia = new SingletonExample1();
            }
            return instancia;

        }


    }
}
