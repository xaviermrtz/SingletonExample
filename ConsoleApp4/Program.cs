using EjemploSingleton;

Console.WriteLine("Iniciando el proceso de singleton");
// voy a llamar al metodo estatico
SingletonExample1 singleton1 = SingletonExample1.getinstance();
Console.WriteLine(singleton1.GetType());

SingletonExample1 singleton2 = SingletonExample1.getinstance();
Console.WriteLine(singleton2.GetType());
Console.WriteLine(singleton2.nombre);

Console.WriteLine("Finalizando el proceso de singleton");
