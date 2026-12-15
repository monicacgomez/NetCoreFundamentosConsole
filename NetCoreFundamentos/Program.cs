using NetCoreFundamentos;
using TextCopy;
using LibreriasNetCore;

Console.WriteLine("Hello, World!");

Console.WriteLine("----------------------------------------");
Console.WriteLine("TEMPERATURAS DEL AÑO");
DateTime fecha = new DateTime(2026, 1, 1);
Console.WriteLine("Mes: " + fecha.ToString("MMMM"));
fecha = fecha.AddMonths(1);
Console.WriteLine("Mes: " + fecha.ToString("MMMM"));
Random random = new Random();
List<Temperaturas> meses = new List<Temperaturas>();
for (int i = 1; i <= 12; i++)
{
    Temperaturas mes = new Temperaturas();
    mes.Nombre = fecha.ToString("MMMM");
    mes.TemperaturaMaxima = random.Next(20, 40);
    mes.TemperaturaMinima = random.Next(-10, 20);
    meses.Add(mes);
    fecha = fecha.AddMonths(1);
}
foreach (Temperaturas mes in meses)
{
    Console.WriteLine("Mes: " + mes.Nombre + "Temperatura máxima: " + mes.TemperaturaMaxima
         + ", Temperatura mínima: " + mes.TemperaturaMinima 
         + ", Temperatura media: " + mes.GetTemperaturaMedia());
}

Console.WriteLine("Fin de programa");

//Empleado empleado = new Empleado();
//empleado.Nombre = "Juan";
//empleado.Apellidos = "Pérez";

//Director dire = new Director();
//dire.Nombre = "Pedro";
//dire.Apellidos = "García";

//Console.WriteLine(empleado.GetNombreCompleto());
//Console.WriteLine("Salario empleado: " + empleado.GetSalarioMinimo());
//Console.WriteLine("--------------------------------------------");
//Console.WriteLine(dire.GetNombreCompleto());
//Console.WriteLine("Salario director: " + dire.GetSalarioMinimo());

//Console.WriteLine("Vacaciones empleado: " + empleado.GetDiasVacaciones());
//Console.WriteLine("--------------------------------------------");
//Console.WriteLine(dire.GetNombreCompleto());
//Console.WriteLine("Vacaciones director: " + dire.GetDiasVacaciones());

//Console.WriteLine("--------------------------------------------");
//List<Empleado> empleados = new List<Empleado>();
//empleados.Add(new Empleado() { Nombre = "Alba", Apellidos = "Martínez" });
//empleados.Add(new Empleado() { Nombre = "Jose", Apellidos = "González" });
//empleados.Add(new Empleado() { Nombre = "Carmen", Apellidos = "Gómez" });
//empleados.Add(new Director() { Nombre = "Paco", Apellidos = "Bautista" });

//foreach (Empleado emp in empleados)
//{
    //Console.WriteLine(emp.GetNombreCompleto());
//}

//empleado.Nombre = "Juan";

//Persona persona = new Persona();
//persona[0] = "Valor 1";
//persona[1] = "Valor 2";
//persona.Nombre = "Juan";
//persona.Apellidos = "Pérez";
//persona.Edad = 30;
//persona.Genero = TipoGenero.Femenino;
//persona.Pais = Paises.España;
//persona.Genero = (TipoGenero)1;

//Console.WriteLine("Nombre: " + persona.Nombre);
//Console.WriteLine("Apellidos: " + persona.Apellidos);
//Console.WriteLine("Edad: " + persona.Edad);
//Console.WriteLine("Género: " + persona.Genero);
//Console.WriteLine("País: " + persona.Pais);

// Debemos crear primero el domicilio
//persona.Domicilio = new Direccion();

//persona.Domicilio.Calle = "Calle Falsa 123";
//persona.Domicilio.Ciudad = "Madrid";
//persona.Domicilio.CodigoPostal = "28080";
//Console.WriteLine("Domicilio: " + persona.Domicilio.Calle
//    + ", " + persona.Domicilio.Ciudad + ", " + persona.Domicilio.CodigoPostal);

//Class05Colecciones.GenerarColeccionNumeros();
//Console.ReadLine();
//string texto = Console.ReadLine();
//string texto = ClipboardService.GetText();
//string resultado = Class04ReverseString.ReverseString(texto);
// Console.WriteLine(resultado);
//string resultado = Class04ReverseString.ReverseStringBuilder(texto);
//Console.WriteLine(resultado);

// TENEMOS TIPOS DE DATOS Y TODO SON CLASES
// UNA CLASE ESTA COMPUESTA POR PROPIEDADES Y MÉTODOS
// TENEMOS POO
// TIPOS DE DATO
//Class03ClasesNetCore.ExecClaseDateTime();
//Class03ClasesNetCore.ExecClassChar();
//Class03ClasesNetCore.ExecClassString();

//Console.WriteLine("Inicio de programa");
//Console.WriteLine("Introduzca un día: ");
//Console.WriteLine("Introduzca un mes: ");
//Console.WriteLine("Introduzca un año: ");
//Class01Prueba.MensajePrueba();
//Console.WriteLine("Dame tu nombre:");
//string nombre = Console.ReadLine();
// podemos llamar a nuestro método en la clase Class01Prueba y pasarle un parámetro
// string respuesta = Class01Prueba.MensajeBienvenida(nombre);
//Console.WriteLine(respuesta);
//Console.WriteLine("Dame número 1: ");
//int num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("Dame número 2: ");
//int num2 = int.Parse(Console.ReadLine());
//int suma = Class01Prueba.SumarNumeros(num1, num2);
//Console.WriteLine("La suma de los números es: " + suma);


//int numero = 0;
//string texto = "Hola miércoles";
// las conversiones son obligatorias
//numero = Convert.ToInt32(texto); // esto va a fallar porque no se puede convertir "Hola miércoles" a num
//texto = numero.ToString(); // esto si funciona porque estamos convirtiendo un número a texto
//float numeroDecimal = 4.5f;
//numero = (int)numeroDecimal;
//if (numero >= 0)
//{
//Console.WriteLine("Positivo");
//} else if (numero <=0)
//{
//Console.WriteLine("Negativo");
//}
//else
//{
//Console.WriteLine("Cero");
//}
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine("Valor de i: " + i);
//}
//Console.WriteLine("Fin de programa");