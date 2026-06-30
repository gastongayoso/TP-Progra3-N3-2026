<?php
$server = "localhost";
$usuario = "admingas";
$password = "RiverPlate91218!";
$baseDatos = "mi_banco_db";

// Crea conexión (objeto)
$conexion = new mysqli($server, $usuario, $password, $baseDatos);

// Verifica establecimientro de la conexión:
if ($conexion->connect_error) {
  die("Fallo al conectar: " . $conexion->connect_error);
}
?>
