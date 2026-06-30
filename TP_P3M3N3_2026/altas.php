<?php


include ('conecta.php');

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $nombre = trim($_POST['nombre'] ?? '');
    $apellido = trim($_POST['apellido'] ?? '');
    $tipo_doc = trim($_POST['tipo_doc'] ?? '');
    $documento = trim($_POST['documento'] ?? '');
    $fecha_nacimiento = trim($_POST['fecha_nacimiento'] ?? '');
    $email = trim($_POST['email'] ?? '');
    $usuario = strtolower(trim($_POST['usuario'] ?? ''));
    $password = $_POST['passwordA'] ?? '';
    $passwordB = $_POST['passwordB'] ?? '';

    if (empty($usuario) || empty($password) || empty($documento) || empty($tipo_doc)) {
        $conexion->close();
        die("Error: Faltan datos necesarios para procesar el alta.");
    }

    $sql = "SELECT dni_titular FROM tarjetas WHERE dni_titular = ?";
    if ($stmt = $conexion->prepare($sql)) {
        
        $stmt->bind_param("s", 
        $documento
        );


        if ($stmt->execute()) {
            $result = $stmt->get_result();
            if ($row = $result->fetch_assoc()) {
                $dnititular = $row['dni_titular'];
            } else {
                $conexion->close();
                die('Error: No se encontro tarjeta cargada. Comuniquese con su banco.');
            }
        } else {
            $conexion->close();
            die("Error: Falla en execute!");
        }
        $stmt->close();
    }

    if(isset($dnititular)) {
        $sql = "UPDATE usuarios SET usuario = ?, password = ? WHERE documento = ?";

        if ($stmt = $conexion->prepare($sql)) {
        
            $stmt->bind_param("sss", 
            $usuario,
            $password,
            $dnititular
            );

            if ($stmt->execute()) {
                echo "<h2>🎉 ¡Alta de Usuario Exitosa!</h2>";
                echo "<p>El usuario :  <strong>" . $usuario . "</strong> fue creado.</p>";
                echo "<hr>";
                echo "<br><a href='ingreso.html' style='padding: 10px 20px; background-color: #004691; color: white; text-decoration: none; border-radius: 20px;'>Ir al Ingreso</a>";
            } else {
                // Evaluar código de error por duplicados (DNI o Email ya registrados)
                if ($conexion->errno == 1062) {
                    echo "<p style='color:red;'>Error: El documento, correo electrónico o usuario ya se encuentran registrados.</p>";
                } else {
                    echo "<p style='color:red;'>Error al procesar el alta: " . $conexion->error . "</p>";
                }
                echo "<a href='registro.html'>Volver al formulario</a>";
            }

            $stmt->close();
        } else {
            $conexion->close();
            header('Location: registro.html');
            exit;
        } 

    } else {
        $conexion->close();
        die('Error: No se encontro tarjeta cargada. Comuniquese con su banco.');
    }

}

$conexion->close();

?>
