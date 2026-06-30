<?php
session_start();


include('conecta.php');

if ($_SERVER["REQUEST_METHOD"] === "POST") {
    $INtipo_doc = trim($_POST['tipo_doc'] ?? '');
    $INdocumento = trim($_POST['documento'] ?? '');
    $INusuario = strtolower(trim($_POST['usuario'] ?? ''));
    $INpassword = $_POST['password'] ?? '';

    if (empty($INusuario) || empty($INpassword) || empty($INdocumento) || empty($INtipo_doc)) {
    	$conexion->close();
        die("Error: Faltan datos necesarios para el login");
    }

    $sql = "SELECT documento, usuario, password FROM usuarios WHERE usuario = ? AND documento = ?";


    if ($stmt = $conexion->prepare($sql)) {
        
    // "ss" representa los 2 strings que le pasamos por parámetro
        $stmt->bind_param("ss", 
        $INusuario, 
        $INdocumento
        );

        if ($stmt->execute()) {
              $result = $stmt->get_result();
              if ($row = $result->fetch_assoc()) {
                if ($INpassword === $row['password']) {
                    session_regenerate_id(true);
                    $_SESSION['user_id'] = $row['documento'];
                    $_SESSION['username'] = $row['usuario'];

                    $conexion->close();
                    header('Location: resumen.php');
                    exit;

                } else {
                	$conexion->close();
                    die("Error: usuario o password incorrecto");
                }
              } else {
              	$conexion->close();
                die("Error: usuario o password incorrecto"); //Si no encuentra el usuario, o documento, o ambos, el mensaje de error es el mismo que si el password esta incorrecto, por seguridad.
              }
        } else {
        	$conexion->close();
            die("Error: Falla en execute");
        }
      }
} else {
	$conexion->close();
    die("Error: no se recibieron datos por POST");
}

?>
