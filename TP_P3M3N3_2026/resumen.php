<?php
session_start();


if (!isset($_SESSION['user_id']) || !isset($_SESSION['username'])) {
    session_unset();
    session_destroy();
    header("Location: ingreso.html");
    exit;
}

$documentoUsuario = htmlspecialchars($_SESSION['user_id']);
$nombreUsuario = htmlspecialchars($_SESSION['username']);

include('conecta.php');

$sql = "SELECT numero_tarjeta, banco_emisor, num_cuenta FROM tarjetas WHERE dni_titular = ? AND estado = 'Activa'";


if ($stmt = $conexion->prepare($sql)) {
        
    $stmt->bind_param("s", 
    $documentoUsuario
    );

    if ($stmt->execute()) {
        $result = $stmt->get_result();
        if ($row = $result->fetch_assoc()) {
            $nrotarjeta = $row['numero_tarjeta'];
            $bancousuario = $row['banco_emisor'];
            $cuentausuario = $row['num_cuenta'];
            $sintarjetas = false;
        } else {
            $sintarjetas = true;
        }
    } else {
        $conexion->close();
        die("Error: Falla en execute!");
    }
    $stmt->close();
}


?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Mis Tarjetas - Resumen de Cuenta</title>
    <script src="https://cdn.tailwindcss.com"></script>
</head>
<body class="bg-gray-100 font-sans min-h-screen flex flex-col justify-between">

    <!-- BARRA SUPERIOR -->
    <header class="bg-[#004691] text-white py-4 px-6 shadow-md flex flex-col sm:flex-row justify-between items-center space-y-2 sm:space-y-0">
        <h1 class="text-xl font-semibold">Mis <span class="font-bold">Tarjetas</span></h1>
        
        <div class="flex items-center space-x-4 text-xs sm:text-sm bg-blue-900/40 px-4 py-2 rounded border border-blue-400/30">
            <div>
                <span class="text-blue-200 uppercase font-semibold text-[10px] block">Usuario</span>
                <span class="font-medium"><?php echo $nombreUsuario; ?></span>
            </div>
            <div class="border-l border-blue-400/40 h-6"></div>
            <div>
                <span class="text-blue-200 uppercase font-semibold text-[10px] block">Documento</span>
                <span class="font-medium"><?php echo $documentoUsuario; ?></span>
            </div>
        </div>

        <a href="logout.php" class="bg-red-600 hover:bg-red-700 text-white font-medium text-xs py-2 px-4 rounded-full transition duration-200">
            Cerrar Sesión
        </a>
    </header>

    <main class="flex-grow flex items-center justify-center p-4 sm:p-8">
        

        <div class="w-full max-w-4xl space-y-6">
            
            <!-- ================= BLOQUE DE TARJETA =============== -->
            <div class="w-full bg-white rounded shadow-md p-6 border border-gray-200">
                <div class="border-b border-gray-200 pb-4 mb-6 flex items-center justify-between">
                    <h2 class="text-xl font-bold text-gray-800">Resumen de Cuenta</h2>
                    <span class="bg-blue-50 border border-blue-200 text-blue-700 text-xs font-semibold px-3 py-1 rounded-full uppercase tracking-wider">
                        <?php
                        if ($sintarjetas) {
                            echo "Sin tarjetas registradas";  
                        } else {
                            echo $bancousuario;
                            echo " - Cuenta: ";
                            echo $cuentausuario;
                            echo " - ";
                            echo "Tarjeta: xxxx-xxxx-xxxx-" . substr($nrotarjeta, -4);
  
                        }
                        
                        ?>
                    </span>
                </div>
                
                <div class="overflow-x-auto">
                    <table class="w-full text-left text-sm border-collapse">
                        <thead>
                            <tr class="bg-gray-50 border-b border-gray-200 text-xs font-semibold text-gray-500 uppercase tracking-wider">
                                <th class="p-3">ID Liquidacion</th>
                                <th class="p-3">Nro de Cuenta</th>
                                <th class="p-3">Período</th>
                                <th class="p-3">Fecha Venc.</th>
                                <th class="p-3 text-right">Total a Pagar</th>
                                <th class="p-3 text-right">Pago Mínimo</th>
                            </tr>
                        </thead>
                        <tbody class="divide-y divide-gray-100 text-gray-700">
                            <?php
                                if(!$sintarjetas) {
                                    $tr1 = '<tr class="hover:bg-gray-50/70 transition-colors">';
                                    $fintr = '</tr>';
                                    $td1 = '<td class="p-3 font-medium text-gray-900">';
                                    $td2y3 = '<td class="p-3">';
                                    $td4 = '<td class="p-3 text-right font-semibold text-gray-900">';
                                    $td5 = '<td class="p-3 text-right text-gray-500">';
                                    $fintd = '</td>';
                                    $sql = "SELECT * FROM liquidaciones WHERE num_cuenta = ?";

                                    if ($stmt = $conexion->prepare($sql)) {
        
                                        $stmt->bind_param("s", 
                                        $cuentausuario
                                        );

                                        if ($stmt->execute()) {
                                            $result = $stmt->get_result();
                                            
                                            if ($result->num_rows === 0) {
                                                echo '<tr><td colspan="6" class="p-4 text-center text-gray-500">No hay liquidaciones disponibles para esta cuenta.</td></tr>';
                                            }

                                            while($row = $result->fetch_assoc()) {
                                                echo $tr1;
                                                echo $td1;
                                                echo htmlspecialchars($row['id_liquidacion']);
                                                echo $fintd;
                                                echo $td1;
                                                echo htmlspecialchars($row['num_cuenta']);
                                                echo $fintd;
                                                echo $td2y3;
                                                echo htmlspecialchars($row['periodo']);
                                                echo $fintd;
                                                echo $td2y3;
                                                echo htmlspecialchars($row['fecha_vencimiento']);
                                                echo $fintd;
                                                echo $td4;
                                                echo "$ " . number_format($row['total_a_pagar'], 2, ',', '.');
                                                echo $fintd;
                                                echo $td5;
                                                echo "$ " . number_format($row['pago_minimo'], 2, ',', '.');
                                                echo $fintd;
                                                echo $fintr;
                                            }
                                        } else {
                                            $conexion->close();
                                            die("Error: Falla en execute!");
                                        }
                                        $stmt->close();
                                    }
                                } else {
                                    $tr1 = '<tr class="hover:bg-gray-50/70 transition-colors">';
                                    $td = '<td colspan="6" class="p-4 text-center italic">Asocie una tarjeta para ver sus consumos.</td>';
                                    $fintr = '</tr>';
                                    echo $tr1;
                                    echo $td;
                                    echo $fintr;
                                }
                            ?>
                        </tbody>
                    </table>
                </div>
            </div>

        </div>
    </main>

    <footer class="bg-gray-50 text-[10px] text-gray-500 text-center p-4 border-t border-gray-200">
        Portal Oficial de Consultas de Liquidaciones Progra3card.
    </footer>

</body>
</html>
