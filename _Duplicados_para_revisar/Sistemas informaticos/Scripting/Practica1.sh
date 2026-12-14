#- Haced en Bash y en Python un script que haga lo siguiente:
# Leed el fichero de /etc/passwd,
# Procesar cada entrada
# Mostrar por pantalla el usuario el uid y el guid.
# Una salida correcta será:
# Tenemos 8 usuarios en el sistema, de los cuales los que son "reales" son:
#   David con guid 120 e id 1299
#   Linda con guid 188 e id 1450
# La salida será independiente del lenguaje usado.

#!/bin/bash

# filepath: /home/victor/Script.sh

real_users=()
total_users=0

while IFS=: read -r username _ uid gid _; do
    ((total_users++))

    if [[ $uid -ge 1000 ]]; then
        real_users+=("$username con guid $gid e id $uid")
    fi
done < /etc/passwd

echo "Tenemos $total_users usuarios en el sistema, de los cuales los que son \"reales\" son:"
for user in "${real_users[@]}"; do
    echo "  $user"
done