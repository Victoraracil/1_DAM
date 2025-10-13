#!/bin/bash

mostrar_menu() {
  echo "====================================="
  echo "  Analizador Básico de Registros Web"
  echo "====================================="
  echo "1. Listar todas las IPs que accedieron al sitio."
  echo "2. Mostrar la cantidad total de peticiones."
  echo "3. Mostrar la cantidad de peticiones por código de estado."
  echo "4. Listar las peticiones al archivo 'index.html'."
  echo "5. Salir."
  echo "====================================="
}

# Bucle principal
while true; do
  mostrar_menu
  read -p "Selecciona una opción: " opcion
  echo ""

  case "$opcion" in
    1)
      echo "--- IPs de acceso ---"
      awk '{ print $1 }' acceso.log
      ;;
    2)
      echo "--- Cantidad total de peticiones ---"
      awk 'END { print NR }' acceso.log
      ;;
    3)
      echo "--- Peticiones por código de estado ---"
      awk '{ estados[$9]++ } END { for (codigo in estados) { print codigo ": " estados[codigo] } }' acceso.log
      ;;
    4)
      echo "--- Peticiones a index.html ---"
      awk -F'"' '{ if ($2 ~ /GET \/index.html/) print $0 }' acceso.log
      ;;
    5)
      echo "Saliendo."
      exit 0
      ;;
    *)
      echo "Opción inválida. Intenta de nuevo."
      ;;
  esac

  echo ""
done