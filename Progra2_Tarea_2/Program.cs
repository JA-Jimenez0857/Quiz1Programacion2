// Programacion II Tarea 2 Jose Andres Jimenez Aburto 

int Cedula = 0;
string Nombre_Empleado = "";
int Tipo_Empleado;
float Cantidad_Horas_Laboradas;
float Salario_por_hora;
float Salario_Ordinario;
float Salario_Bruto;
float Deducciones;
float Salario_Neto;
float Deducciones_CCSS = 0.0917f;
float Aumento = 0.0f;
string continuar = "";

int Numero_Empleados_Operarios = 0;
int Numero_Empleados_Tecnicos = 0;
int Numero_Empleados_Profesionales = 0;

float Acumulado_Neto_Operarios = 0.0f;
float Acumulado_Neto_Tecnicos = 0.0f;
float Acumulado_Neto_Profesionales = 0.0f;

float Promedio_Neto_Operarios = 0.0f;
float Promedio_Neto_Tecnicos = 0.0f;
float Promedio_Neto_Profesionales = 0.0f;

void Ced()
{
    Console.Write("Digite la cédula: ");
    Cedula = int.Parse(Console.ReadLine());
}
void Name()
{
    Console.Write("Nombre: ");
    Nombre_Empleado = Console.ReadLine();
}
void Type()
{
    Console.Write("Tipo (1-Operario, 2-Técnico, 3-Profesional): ");
    Tipo_Empleado = int.Parse(Console.ReadLine());
}
void Hours()
{
    Console.Write("Horas laboradas: ");
    Cantidad_Horas_Laboradas = float.Parse(Console.ReadLine());
}
void PPH()
{
    Console.Write("Pago por hora: ");
    Salario_por_hora = float.Parse(Console.ReadLine());
}
void OrdinarySal()
{
    Salario_Ordinario = Cantidad_Horas_Laboradas * Salario_por_hora;
}
void GrossSal()
{
    Salario_Bruto = Salario_Ordinario + Aumento;
}
void Deductions()
{
    Deducciones = Salario_Bruto * Deducciones_CCSS;
}
void NetSal()
{
    Salario_Neto = Salario_Bruto - Deducciones;
}

void AcuNeOp()
{
    Acumulado_Neto_Operarios += Salario_Neto;
}

void AcuNeTe()
{
    Acumulado_Neto_Tecnicos += Salario_Neto;
}
void AcuNePr()
{
    Acumulado_Neto_Profesionales += Salario_Neto;
}
void Proneop()
{
    if (Numero_Empleados_Operarios > 0)
        Promedio_Neto_Operarios = Acumulado_Neto_Operarios / Numero_Empleados_Operarios;
}
void Pronete()
{
    if (Numero_Empleados_Tecnicos > 0)
        Promedio_Neto_Tecnicos = Acumulado_Neto_Tecnicos / Numero_Empleados_Tecnicos;
}
void Pronepro()
{
    if (Numero_Empleados_Profesionales > 0)
        Promedio_Neto_Profesionales = Acumulado_Neto_Profesionales / Numero_Empleados_Profesionales;
}
while (true)
{
    Ced();
    Name();
    Type();
    Hours();
    PPH();
    OrdinarySal();

    Aumento = 0.0f;

    if (Tipo_Empleado == 1)
    {
        Aumento = Salario_Ordinario * 0.15f;
        Numero_Empleados_Operarios++;
        GrossSal(); Deductions(); NetSal(); AcuNeOp();
    }
    else if (Tipo_Empleado == 2)
    {
        Aumento = Salario_Ordinario * 0.10f;
        Numero_Empleados_Tecnicos++;
        GrossSal(); Deductions(); NetSal(); AcuNeTe();
    }
    else if (Tipo_Empleado == 3)
    {
        Aumento = Salario_Ordinario * 0.05f;
        Numero_Empleados_Profesionales++;
        GrossSal(); Deductions(); NetSal(); AcuNePr();
    }

    Console.WriteLine($"Empleado: {Nombre_Empleado}");
    Console.WriteLine($"Cedula: {Cedula}");
    Console.WriteLine($"Tipo Empleado: {Tipo_Empleado}");
    Console.WriteLine($"Salario por Hora: {Salario_por_hora:}");
    Console.WriteLine($"Horas Laboradas: {Cantidad_Horas_Laboradas}");
    Console.WriteLine($"Salario Ordinario: {Salario_Ordinario:}");
    Console.WriteLine($"Aumento: {Aumento}");
    Console.WriteLine($"Salario Bruto: {Salario_Bruto}");
    Console.WriteLine($"Deducción CCSS: {Deducciones}");
    Console.WriteLine($"Salario Neto: {Salario_Neto}");

    Console.Write("\nDesea ingresar la informacion de otro empleado? (1. Si / 2. No): ");
    continuar = Console.ReadLine();
    if (continuar == "2")
        break;
}

Proneop();
Pronete();
Pronepro();

Console.WriteLine($"\nCantidad de empleados Operarios: {Numero_Empleados_Operarios}");
Console.WriteLine($"Acumulado Salario Neto Operarios: {Acumulado_Neto_Operarios}");
Console.WriteLine($"Promedio Salario Neto Operarios: {Promedio_Neto_Operarios}");

Console.WriteLine($"\nCantidad de empleados Técnicos: {Numero_Empleados_Tecnicos}");
Console.WriteLine($"Acumulado Salario Neto Técnicos: {Acumulado_Neto_Tecnicos}");
Console.WriteLine($"Promedio Salario Neto Técnicos: {Promedio_Neto_Tecnicos}");

Console.WriteLine($"\nCantidad de empleados Profesionales: {Numero_Empleados_Profesionales}");
Console.WriteLine($"Acumulado Salario Neto Profesionales: {Acumulado_Neto_Profesionales}");
Console.WriteLine($"Promedio Salario Neto Profesionales: {Promedio_Neto_Profesionales}");