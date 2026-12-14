#- Haced en Bash y en Python un script que haga lo siguiente:
# Leed el fichero de /etc/passwd,
# Procesar cada entrada
# Mostrar por pantalla el usuario el uid y el guid.
# Una salida correcta será:
# Tenemos 8 usuarios en el sistema, de los cuales los que son "reales" son:
#   David con guid 120 e id 1299
#   Linda con guid 188 e id 1450
# La salida será independiente del lenguaje usado.

import os
import sys

def process_passwd_file():
    real_users = []
    total_users = 0

    try:
        with open('/etc/passwd', 'r') as passwd_file:
            for line in passwd_file:
                # Skip empty lines or comments
                if not line.strip() or line.startswith('#'):
                    continue

                total_users += 1
                parts = line.split(':')
                username = parts[0]
                uid = int(parts[2])
                gid = int(parts[3])

                if uid >= 1000:
                    real_users.append((username, gid, uid))

        # Output results
        print(f"Tenemos {total_users} usuarios en el sistema, de los cuales los que son \"reales\" son:")
        for user in real_users:
            print(f"  {user[0]} con guid {user[1]} e id {user[2]}")

    except FileNotFoundError:
        print("Error: No se pudo encontrar el archivo /etc/passwd.")
    except Exception as e:
        print(f"Error: {e}")

if __name__ == "__main__":
    process_passwd_file()