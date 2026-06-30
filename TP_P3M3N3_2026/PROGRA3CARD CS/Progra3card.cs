using System;
using System.Globalization;
using MySql.Data.MySqlClient; 
using MySqlConnection = MySql.Data.MySqlClient.MySqlConnection;
using MySqlCommand = MySql.Data.MySqlClient.MySqlCommand;
using MySqlDataReader = MySql.Data.MySqlClient.MySqlDataReader;
using System.ComponentModel.DataAnnotations;

namespace Progra3Card.Administrativo
{
    class Program
    {
        private static string connectionString = "Server=localhost;Database=mi_banco_db;Uid=admingas;Pwd=RiverPlate91218!;";
        
        

        static void Main(string[] args)
        {
        
        	
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    SISTEMA ADMINISTRATIVO PROGRA3CARD   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Emitir Nueva Tarjeta (Alta de Cliente)");
                Console.WriteLine("2. Listar Tarjetas");
                Console.WriteLine("3. Ver Detalle de una Tarjeta / Cliente");
                Console.WriteLine("4. Eliminar Tarjeta (Baja de Sistema)");
                Console.WriteLine("5. Emitir Nueva Liquidación Mensual");
                Console.WriteLine("6. Salir");
                Console.WriteLine("========================================");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1": MenuEmitirTarjeta(); break;
                    case "2": MenuListarTarjetas(); break;
                    case "3": MenuVerDetalleTarjeta(); break;
                    case "4": MenuEliminarTarjeta(); break;
                    case "5": MenuEmitirLiquidacion(); break;
                    case "6": salir = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Funciones a completar:

        static void MenuEmitirTarjeta()
        {
            Console.WriteLine("--- EMISIÓN DE NUEVA TARJETA Y USUARIO ---");

            string doc;

            while (true)
            {
                Console.Write("Documento de identidad: ");
                doc = Console.ReadLine();

                if(long.TryParse(doc, out _))
                {
                    break;
                }

                Console.WriteLine("Error: El documento debe contener solo números. Intente de nuevo.");
            }


            Console.Write("Tipo de documento (DNI / PASAPORTE): ");
            string tipoDoc = Console.ReadLine().ToUpper();
            while (tipoDoc != "DNI" && tipoDoc != "PASAPORTE")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: El tipo de documento debe ser DNI o PASAPORTE.");
                Console.ResetColor();

                Console.Write("Intente nuevamente (DNI / PASAPORTE): ");
                tipoDoc = Console.ReadLine().ToUpper();
            }

            Console.Write("Nombre: ");
            string nom = Console.ReadLine();

            Console.Write("Apellido: ");
            string ape = Console.ReadLine();


            string fechaNac;

            while (true)
            {
                Console.Write("Fecha de nacimiento (AAAA-MM-DD): ");
                fechaNac = Console.ReadLine();
                if (DateTime.TryParseExact(fechaNac, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    break;
                }
                Console.WriteLine("❌ Formato incorrecto. Use el formato AAAA-MM-DD (ej. 29-05-1990).");
            }



            var validador = new EmailAddressAttribute();
            string email;

            while (true) {
                Console.Write("Email: ");
                email = Console.ReadLine();
                
                if (validador.IsValid(email))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("El correo electrónico NO es válido.");
                }
            }

            Console.Write("Número de tarjeta: ");
            string tarjeta = Console.ReadLine();

            Console.WriteLine("Seleccione su banco emisor de la siguiente lista:");
            Console.WriteLine("1. Banco Nación");
            Console.WriteLine("2. Banco Provincia");
            Console.WriteLine("3. Banco Galicia");
            Console.WriteLine("4. Banco Santander");
            Console.WriteLine("5. Banco BBVA");
            Console.WriteLine("6. Banco Macro");
            Console.WriteLine();

            string banco = "";
            bool esValido = false;

            while (!esValido)
            {
                Console.Write("Ingrese el número de la opción deseada: ");
                string entrada = Console.ReadLine();

                switch (entrada)
                {
                    case "1":
                        banco = "Banco Nación";
                        esValido = true;
                        break;
                    case "2":
                        banco = "Banco Provincia";
                        esValido = true;
                        break;
                    case "3":
                        banco = "Banco Galicia";
                        esValido = true;
                        break;
                    case "4":
                        banco = "Banco Santander";
                        esValido = true;
                        break;
                    case "5":
                        banco = "Banco BBVA";
                        esValido = true;
                        break;
                    case "6":
                        banco = "Banco Macro";
                        esValido = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }
            }

            bool exito = RegistrarTarjeta(doc, tipoDoc, nom, ape, fechaNac, email, tarjeta, banco);

            if (exito)
            {
                Console.WriteLine("✅ ¡Usuario y Tarjeta emitidos con éxito!");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("❌ No se pudo completar la emisión. Verifique los datos.");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
        }

        static void MenuEmitirLiquidacion()
        {
            
            Console.WriteLine("--- EMISIÓN DE NUEVA LIQUIDACIÓN ---");

            int cuenta;
            while (true)
            {
                Console.Write("Número de cuenta (entero): ");
                if (int.TryParse(Console.ReadLine(), out cuenta))
                {
                    if (CuentaExiste(cuenta))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("❌ Error: El nro de cuenta ingresado no existe en la BD.");
                    }
                }
                else
                {
                    Console.WriteLine("❌ Entrada inválida. Ingrese un número entero válido.");
                }
                
            }

            string periodo;
            while(true) {
                
                Console.Write("Período (ej. 2026-06): ");
                periodo = Console.ReadLine();
                
                if (DateTime.TryParseExact(periodo, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    break;
                }
                Console.WriteLine("❌ Formato incorrecto. Use estrictamente el formato AAAA-MM (ej. 2026-07).");
                
            }

            string vencimiento;
            while (true)
            {
                Console.Write("Fecha de vencimiento (AAAA-MM-DD): ");
                vencimiento = Console.ReadLine();
                if (DateTime.TryParseExact(vencimiento, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    break;
                }
                Console.WriteLine("❌ Formato incorrecto. Use estrictamente el formato AAAA-MM-DD (ej. 2026-07-10).");
            }

            decimal total;
            while (true)
            {
                Console.Write("Monto total a pagar (use coma para decimales): ");
                if (decimal.TryParse(Console.ReadLine(), out total))
                {
                    break;
                } 
                Console.WriteLine("❌ Entrada inválida. Ingrese un valor decimal válido.");
            }

            decimal minimo;
            while (true)
            {
                Console.Write("Monto de pago mínimo (use coma para decimales): ");
                if (decimal.TryParse(Console.ReadLine(), out minimo))
                {
                    break;
                }
                Console.WriteLine("❌ Entrada inválida. Ingrese un valor decimal válido.");
            }

            bool exito = RegistrarLiquidacion(cuenta, periodo, vencimiento, total, minimo);

            if (exito)
            {
                Console.WriteLine("✅ ¡Liquidación emitida e insertada correctamente!");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("❌ Error al emitir la liquidación. Intente nuevamente.");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
        }


        static void MenuListarTarjetas()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO GENERAL DE TARJETAS ---");
            Console.WriteLine("{0,-12} {1,-18} {2,-20} {3,-15}", "Nro Cuenta", "Nro Tarjeta", "Banco Emisor", "DNI Titular");
            Console.WriteLine("----------------------------------------------------------------------");

            // === A realizar ===
            // Aquí deben implementar un SELECT sobre la tabla 'tarjetas'
            // para recorrer las filas e imprimirlas en la consola.
            
            ObtenerYMostrarTarjetas();

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void MenuVerDetalleTarjeta()
        {
            Console.Clear();
            Console.WriteLine("--- DETALLE DE TARJETA Y CLIENTE ---");
            Console.Write("Ingrese el Número de Cuenta a consultar: ");
            int numCuenta = Convert.ToInt32(Console.ReadLine());

            // === A realizar ===
            // Aquí deben realizar un SELECT con un JOIN entre 'tarjetas' y 'usuarios' 
            // filtrando por el numCuenta para traer todos los campos (Nombre, Apellido, Email, Saldo, etc.)
            
            MostrarDetalleCompleto(numCuenta);

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void MenuEliminarTarjeta()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR TARJETA DEL SISTEMA ---");
            Console.Write("Ingrese el Número de Cuenta de la tarjeta a dar de baja: ");
            int numCuenta = Convert.ToInt32(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n⚠️ ADVERTENCIA: Se eliminará la tarjeta, sus liquidaciones y los datos de acceso web vinculados.");
            Console.ResetColor();
            Console.Write("¿Está seguro de continuar? (S/N): ");
            
            if (Console.ReadLine().ToUpper() == "S")
            {
                // === A realizar ===
                // Aquí deben ejecutar un DELETE sobre la tabla 'tarjetas' donde num_cuenta = numCuenta.
                // Como definimos ON DELETE CASCADE en la base de datos, las liquidaciones se borrarán solas.
                // Opcional: Evaluar si también eliminan al usuario de la tabla 'usuarios' o si lo mantienen.
                
                bool exito = DarDeBajaTarjeta(numCuenta);

                if (exito)
                    Console.WriteLine("\nTarjeta eliminada correctamente del sistema.");
                else
                    Console.WriteLine("\nError al intentar eliminar la tarjeta. Verifique el número de cuenta.");
            }
            else
            {
                Console.WriteLine("\nOperación cancelada.");
            }

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }


        // =========================================================================
        // MÉTODOS BASE QUE DEBEN COMPLETAR CON LA LÓGICA 
        // =========================================================================

        static void ObtenerYMostrarTarjetas()
        {
            // Completar 
            // Ejemplo de impresión dentro del bucle: 
            // Console.WriteLine("{0,-12} {1,-18} {2,-20} {3,-15}", lector["num_cuenta"], lector["numero_tarjeta"], ...);
            
            string consulta = "SELECT num_cuenta, numero_tarjeta, banco_emisor, dni_titular FROM tarjetas";

    		using (MySqlConnection conexion = new MySqlConnection(connectionString))
    		{
        		try
        		{
            		conexion.Open();
            		using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
            		{
                	    using (MySqlDataReader lector = comando.ExecuteReader())
                	    {
                    	    if (!lector.HasRows)
                    	    {
                        	    Console.WriteLine("⚠️ No se encontraron tarjetas registradas.");
                        	    return;
                    	    }

                            while (lector.Read())
                            {
                                Console.WriteLine("{0,-12} {1,-18} {2,-20} {3,-15}", 
                                lector["num_cuenta"], lector["numero_tarjeta"], lector["banco_emisor"], lector["dni_titular"]);
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"❌ Error en la base de datos: {ex.Message}");
                }
            } 
        }
        

        static void MostrarDetalleCompleto(int cuenta)
        {
            // Completar haciendo un SELECT con JOIN de usuarios y tarjetas WHERE num_cuenta = @cuenta
            string consulta = "SELECT t.num_cuenta, t.numero_tarjeta, t.banco_emisor, t.saldo, t.estado, " +"u.nombre, u.apellido, u.email, u.documento " +"FROM tarjetas t " +"INNER JOIN usuarios u ON t.dni_titular = u.documento " +"WHERE t.num_cuenta = @cuenta";
            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@cuenta", cuenta);

                        using (MySqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                Console.WriteLine("\n==================================================");
                                Console.WriteLine(" 👤 DATOS DEL TITULAR (DOC: " + lector["documento"] + ")");
                                Console.WriteLine("==================================================");
                                Console.WriteLine("Nombre Completo: " + lector["apellido"] + ", " + lector["nombre"]);
                                Console.WriteLine("Email:           " + lector["email"]);
                                Console.WriteLine("\n==================================================");
                                Console.WriteLine(" 💳 DATOS DE LA TARJETA");
                                Console.WriteLine("==================================================");
                                Console.WriteLine("Nro Cuenta:      " + lector["num_cuenta"]);
                                Console.WriteLine("Nro Tarjeta:     " + lector["numero_tarjeta"]);
                                Console.WriteLine("Banco Emisor:    " + lector["banco_emisor"]);
                                Console.WriteLine("Estado Tarjeta:  " + lector["estado"]);
                                Console.WriteLine("Saldo Actual:    $" + lector["saldo"]);
                                Console.WriteLine("==================================================");
                            }
                            else
                            {
                                Console.WriteLine("⚠️ No se encontró la cuenta número: " + cuenta);
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"❌ Error al obtener detalle: {ex.Message}");
                }
            }
        }

        static bool DarDeBajaTarjeta(int cuenta)
        {
            // Completar usando un DELETE FROM tarjetas WHERE num_cuenta = @cuenta
            string consulta = "DELETE FROM tarjetas WHERE num_cuenta = @cuenta";

            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@cuenta", cuenta);
                        
                        if(comando.ExecuteNonQuery() == 0)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"❌ Error al eliminar: {ex.Message}");
                    return false;
                }
            }
        }

        static bool RegistrarTarjeta(string doc, string tipoDoc, string nom, string ape, string fechaNac, string email, string tarjeta, string banco)
        {
            
            string consultaUsuario = "INSERT INTO usuarios (documento, tipo_doc, nombre, apellido, fecha_nacimiento, email) " +
                                  "VALUES (@doc, @tipoDoc, @nom, @ape, @fechaNac, @email)";
            
            string consultaTarjeta = "INSERT INTO tarjetas (numero_tarjeta, banco_emisor, dni_titular, saldo) " +
                                  "VALUES (@tarjeta, @banco, @doc, 0.00)";

            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    
                    using (MySqlCommand comandoUsuario = new MySqlCommand(consultaUsuario, conexion))
                    {
                        comandoUsuario.Parameters.AddWithValue("@doc", doc);
                        comandoUsuario.Parameters.AddWithValue("@tipoDoc", tipoDoc);
                        comandoUsuario.Parameters.AddWithValue("@nom", nom);
                        comandoUsuario.Parameters.AddWithValue("@ape", ape);
                        comandoUsuario.Parameters.AddWithValue("@fechaNac", fechaNac);
                        comandoUsuario.Parameters.AddWithValue("@email", email);

                        if (comandoUsuario.ExecuteNonQuery() == 0)
                        {
                            return false;
                        };
                    }

                    
                    using (MySqlCommand comandoTarjeta = new MySqlCommand(consultaTarjeta, conexion))
                    {
                        comandoTarjeta.Parameters.AddWithValue("@tarjeta", tarjeta);
                        comandoTarjeta.Parameters.AddWithValue("@banco", banco);
                        comandoTarjeta.Parameters.AddWithValue("@doc", doc);

                        if (comandoTarjeta.ExecuteNonQuery() == 0)
                        {
                            return false;
                        };
                    }

                    return true;
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"❌ Error MySQL: {ex.Message}");
                    return false;
                }
            }
        }

        static bool RegistrarLiquidacion(int cuenta, string periodo, string vencimiento, decimal total, decimal minimo)
        {
            string consulta = "INSERT INTO liquidaciones (num_cuenta, periodo, fecha_vencimiento, total_a_pagar, pago_minimo) " +
                           "VALUES (@cuenta, @periodo, @vencimiento, @total, @minimo)";

            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@cuenta", cuenta);
                        comando.Parameters.AddWithValue("@periodo", periodo);
                        comando.Parameters.AddWithValue("@vencimiento", vencimiento);
                        comando.Parameters.AddWithValue("@total", total);
                        comando.Parameters.AddWithValue("@minimo", minimo);

                        if(comando.ExecuteNonQuery() == 0)
                        {
                            return false;
                        } else {
                            return true;
                        }
                        
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"❌ Error al insertar liquidación: {ex.Message}");
                    return false;
                }
            }
        }

        static bool CuentaExiste(int cuenta)
        {
            
            string consulta = "SELECT num_cuenta FROM tarjetas WHERE num_cuenta = @cuenta";

            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@cuenta", cuenta);

                        using (MySqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"❌ Error al buscar el nro de cuenta: {ex.Message}");
                    return false;
                }
            }
        }


    }
}

