using System;

namespace BancoTechCajero
{
    class Program
    {
        static string cuentaCorrecta = "100200300";
        static string nombreUsuario = "Juan Pérez";
        static string pinCorrecto = "2580";
        static double saldoDisponible = 2750.50;
        static double limiteDiarioRetiro = 1200.00;
        static double montoRetiradoHoy = 350.00;

        static void Main(string[] args)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("              BANCO TECH                ");
            Console.WriteLine("=========================================");

            Console.Write("Ingrese su número de cuenta: ");
            string cuentaIngresada = Console.ReadLine();

            if (cuentaIngresada != cuentaCorrecta)
            {
                Console.WriteLine("Cuenta no encontrada.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese su PIN: ");
            string pinIngresado = Console.ReadLine();

            if (pinIngresado != pinCorrecto)
            {
                Console.WriteLine("PIN incorrecto.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("=========================================");
            Console.WriteLine("              BANCO TECH                ");
            Console.WriteLine("=========================================");
            Console.WriteLine("Bienvenido: " + nombreUsuario);
            Console.WriteLine();

            MostrarMenu();
        }

        // Este método solo despliega el menú y vuelve a llamarse a sí mismo
        // (se usa en vez de un ciclo, ya que el reto no permite while/for)
        static void MostrarMenu()
        {
            Console.WriteLine("Seleccione una opción");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Retirar dinero");
            Console.WriteLine("3. Depositar dinero");
            Console.WriteLine("4. Transferir dinero");
            Console.WriteLine("5. Cambiar PIN");
            Console.WriteLine("6. Simular préstamo");
            Console.WriteLine("7. Resumen de cuenta");
            Console.WriteLine("8. Salir");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    double limiteRestante1 = limiteDiarioRetiro - montoRetiradoHoy;
                    Console.WriteLine();
                    Console.WriteLine("--- CONSULTA DE SALDO ---");
                    Console.WriteLine("Saldo disponible: $" + saldoDisponible.ToString("F2"));
                    Console.WriteLine("Límite restante hoy: $" + limiteRestante1.ToString("F2"));
                    break;

                case "2":
                    Console.WriteLine();
                    Console.WriteLine("--- RETIRAR DINERO ---");
                    Console.Write("Monto a retirar: ");
                    double montoRetiro;
                    bool esNumeroRetiro = double.TryParse(Console.ReadLine(), out montoRetiro);
                    double limiteRestante2 = limiteDiarioRetiro - montoRetiradoHoy;

                    if (esNumeroRetiro == false || montoRetiro <= 0)
                        Console.WriteLine("Error: Debes ingresar un número mayor a cero.");
                    else if (montoRetiro > saldoDisponible)
                        Console.WriteLine("Error: No tienes suficiente saldo.");
                    else if (montoRetiro > limiteRestante2)
                        Console.WriteLine("Error: Solo puedes retirar hasta $" + limiteRestante2.ToString("F2") + " hoy.");
                    else if (montoRetiro > 500)
                        Console.WriteLine("Error: No puedes retirar más de $500 en una sola operación.");
                    else if (montoRetiro % 10 != 0)
                        Console.WriteLine("Error: Solo se permiten montos en múltiplos de 10.");
                    else
                    {
                        saldoDisponible = saldoDisponible - montoRetiro;
                        montoRetiradoHoy = montoRetiradoHoy + montoRetiro;
                        Console.WriteLine("Retiro realizado exitosamente.");
                        Console.WriteLine("Tu nuevo saldo es: $" + saldoDisponible.ToString("F2"));
                    }
                    break;

                case "3":
                    Console.WriteLine();
                    Console.WriteLine("--- DEPOSITAR DINERO ---");
                    Console.Write("Monto a depositar: ");
                    double montoDeposito;
                    bool esNumeroDeposito = double.TryParse(Console.ReadLine(), out montoDeposito);

                    if (esNumeroDeposito == false || montoDeposito <= 0)
                        Console.WriteLine("Error: Ingresa un monto mayor a cero.");
                    else if (montoDeposito > 5000)
                        Console.WriteLine("Error: No puedes depositar más de $5000.");
                    else
                    {
                        saldoDisponible = saldoDisponible + montoDeposito;
                        Console.WriteLine("Depósito realizado. Nuevo saldo: $" + saldoDisponible.ToString("F2"));

                        if (montoDeposito > 2500)
                            Console.WriteLine("Depósito sujeto a revisión bancaria.");
                    }
                    break;

                case "4":
                    Console.WriteLine();
                    Console.WriteLine("--- TRANSFERIR DINERO ---");
                    Console.Write("Cuenta destino (9 dígitos): ");
                    string cuentaDestino = Console.ReadLine();

                    if (cuentaDestino == cuentaCorrecta)
                    {
                        Console.WriteLine("Error: No puedes transferir a tu propia cuenta.");
                    }
                    else if (cuentaDestino.Length != 9)
                    {
                        Console.WriteLine("Error: La cuenta debe tener exactamente 9 dígitos.");
                    }
                    else
                    {
                        Console.Write("Monto a transferir: ");
                        double montoTransferencia;
                        bool esNumeroTransferencia = double.TryParse(Console.ReadLine(), out montoTransferencia);

                        if (esNumeroTransferencia == false || montoTransferencia <= 0)
                        {
                            Console.WriteLine("Error: Ingresa un monto válido.");
                        }
                        else
                        {
                            double comision;

                            if (montoTransferencia <= 500)
                                comision = 2;
                            else if (montoTransferencia <= 1000)
                                comision = 5;
                            else
                                comision = 8;

                            if (montoTransferencia + comision > saldoDisponible)
                            {
                                Console.WriteLine("Error: No tienes suficiente saldo para esta transferencia.");
                            }
                            else
                            {
                                saldoDisponible = saldoDisponible - (montoTransferencia + comision);
                                Console.WriteLine();
                                Console.WriteLine("Transferencia realizada con éxito.");
                                Console.WriteLine("Cuenta destino: " + cuentaDestino);
                                Console.WriteLine("Monto enviado: $" + montoTransferencia.ToString("F2"));
                                Console.WriteLine("Comisión: $" + comision.ToString("F2"));
                                Console.WriteLine("Saldo restante: $" + saldoDisponible.ToString("F2"));
                            }
                        }
                    }
                    break;

                case "5":
                    Console.WriteLine();
                    Console.WriteLine("--- CAMBIAR PIN ---");
                    Console.Write("PIN actual: ");
                    string pinActual = Console.ReadLine();

                    if (pinActual != pinCorrecto)
                    {
                        Console.WriteLine("Error: PIN actual incorrecto.");
                    }
                    else
                    {
                        Console.Write("Nuevo PIN (4 dígitos): ");
                        string nuevoPin = Console.ReadLine();

                        if (nuevoPin.Length != 4)
                        {
                            Console.WriteLine("Error: El PIN debe tener 4 dígitos.");
                        }
                        else if (nuevoPin[0] == '0')
                        {
                            Console.WriteLine("Error: El PIN no puede iniciar con cero.");
                        }
                        else if (nuevoPin == pinCorrecto)
                        {
                            Console.WriteLine("Error: El nuevo PIN debe ser diferente al actual.");
                        }
                        else
                        {
                            Console.Write("Confirma el nuevo PIN: ");
                            string confirmacion = Console.ReadLine();

                            if (nuevoPin != confirmacion)
                            {
                                Console.WriteLine("Error: Los PIN no coinciden.");
                            }
                            else
                            {
                                pinCorrecto = nuevoPin;
                                Console.WriteLine("PIN actualizado correctamente.");
                            }
                        }
                    }
                    break;

                case "6":
                    Console.WriteLine();
                    Console.WriteLine("--- SIMULAR PRÉSTAMO ---");
                    Console.Write("Monto solicitado: ");
                    double montoPrestamo;
                    bool esNumeroPrestamo = double.TryParse(Console.ReadLine(), out montoPrestamo);

                    if (esNumeroPrestamo == false || montoPrestamo <= 0)
                    {
                        Console.WriteLine("Error: Ingresa un monto válido.");
                    }
                    else
                    {
                        Console.Write("Plazo en meses (12, 24 o 36): ");
                        int plazo;
                        bool esNumeroPlazo = int.TryParse(Console.ReadLine(), out plazo);

                        if (esNumeroPlazo == false || (plazo != 12 && plazo != 24 && plazo != 36))
                        {
                            Console.WriteLine("Error: Solo puedes elegir 12, 24 o 36 meses.");
                        }
                        else
                        {
                            double tasa;

                            if (plazo == 12)
                                tasa = 0.08;
                            else if (plazo == 24)
                                tasa = 0.12;
                            else
                                tasa = 0.18;

                            double interes = montoPrestamo * tasa;
                            double total = montoPrestamo + interes;
                            double cuota = total / plazo;

                            Console.WriteLine();
                            Console.WriteLine("Interés total: $" + interes.ToString("F2"));
                            Console.WriteLine("Total a pagar: $" + total.ToString("F2"));
                            Console.WriteLine("Cuota mensual: $" + cuota.ToString("F2"));

                            if (montoPrestamo > 15000)
                                Console.WriteLine("Requiere aprobación del gerente.");
                        }
                    }
                    break;

                case "7":
                    double limiteRestante7 = limiteDiarioRetiro - montoRetiradoHoy;
                    string estadoCuenta;
                    string mensajeFinanzas;

                    if (saldoDisponible > 2000)
                        estadoCuenta = "Cliente Oro";
                    else if (saldoDisponible >= 1000)
                        estadoCuenta = "Cliente Plata";
                    else
                        estadoCuenta = "Cliente Bronce";

                    if (saldoDisponible > 5000)
                        mensajeFinanzas = "Excelente capacidad financiera.";
                    else if (saldoDisponible >= 2000)
                        mensajeFinanzas = "Finanzas saludables.";
                    else if (saldoDisponible >= 1000)
                        mensajeFinanzas = "Controle sus gastos.";
                    else
                        mensajeFinanzas = "Nivel de saldo bajo.";

                    Console.WriteLine();
                    Console.WriteLine("--- RESUMEN DE CUENTA ---");
                    Console.WriteLine("Cliente: " + nombreUsuario);
                    Console.WriteLine("Cuenta: " + cuentaCorrecta);
                    Console.WriteLine("Saldo actual: $" + saldoDisponible.ToString("F2"));
                    Console.WriteLine("Retirado hoy: $" + montoRetiradoHoy.ToString("F2"));
                    Console.WriteLine("Límite restante: $" + limiteRestante7.ToString("F2"));
                    Console.WriteLine("Estado: " + estadoCuenta);
                    Console.WriteLine(mensajeFinanzas);
                    break;

                case "8":
                    Console.WriteLine();
                    Console.WriteLine("Gracias por utilizar BancoTech.");
                    return;

                default:
                    Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();

            // Se llama otra vez a MostrarMenu en lugar de usar un ciclo
            MostrarMenu();
        }
    }
}