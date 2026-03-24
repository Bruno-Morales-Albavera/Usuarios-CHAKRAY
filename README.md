USUARIOS - BRUNO MORALES ALBAVERA

******************* CÓMO CORRER EL PROYECTO *******************
--------------- Desde Visual Studio ---------------
1- Abrir usuarios.slnx
2- Asegurarse que PL_API sea el proyecto de inicio
3- Ejecutar
--------------- Desde Docker ---------------
1- Abrir Docker Desktop
2- Ejecutar los siguientes comandos:
  - docker build -t usuarios-api .
  - docker run -p 8080:8080 usuarios-api
3- En el navegador acceder a: http://localhost:8080/swagger

******************* ENDPOINTS *******************
GET/Usuarios -> Lista todos los usuarios
GET/Usuarios?ordenarPor=nombre -> Lista ordenada por campo
GET/Usuarios?filtro=nombre+co+user -> Lista filtrada
POST/Usuarios -> Crea un nuevo usuario
PATCH/Usuarios/{id} -> Actualiza campos de un usuario
DELETE/Usuarios/{id} -> Elimina un usuario
POST/login -> Autenticación, regresa JWT

****************** Abreviaciones de Filtros ******************
co -> Contiene -> nombre+co+user
eq -> Igual a -> rfc+eq+AARR990101XXX
sw -> Empieza contelefono+sw+555
ew -> Termina con -> email+ew+mail.com

****************** EJEMPLOS DE PRUEBAS EN SWAGGER ******************
POST / Usuarios
{
  "email": "user4@mail.com",
  "nombre": "user4",
  "telefono": "+52 5512345678",
  "password": "pass@word1",
  "rfc": "DDRR990404WWW",
  "direcciones": [
    {
      "nombre": "casa",
      "calle": "Av. Siempre Viva 123",
      "codigoPais": "MX"
    }
  ]
}

POST / login
{
  "rfc": "AARR990101XXX",
  "password": "pass@word1"
}

PATCH/Usuarios/{id}
{
  "nombre": "nombre actualizado"
}
