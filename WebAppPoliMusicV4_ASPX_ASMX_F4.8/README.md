# PoliMusic V4 · laboratorio SOAP + XML

Abre SlnAppPoliMusic.slnx en el repositorio. El ZIP también incluye PoliMusicV4.slnx para abrir V4 por separado. Ambos proyectos requieren .NET Framework 4.8.

## Ejecutar y comprobar

1. En Visual Studio, selecciona WebServicePoliMusicV4 como proyecto de inicio y pulsa Ctrl+F5 con IIS Express. Abre http://localhost:64493/WebServiceSong.asmx y comprueba Create, Delete, Read, ReadDataSet y Update. En Service Description comprueba que abra el WSDL. En ReadDataSet pulsa Invoke desde el equipo local y confirma que aparezcan las filas de TBL_SONG.
2. Con el servicio abierto, crea un New SOAP Project en SoapUI. Usa WebServiceSong como nombre y http://localhost:64493/WebServiceSong.asmx?WSDL como Initial WSDL. Marca Create Requests. Abre WebServiceSongSoap → Read → Request 1 y envía la solicitud. En XML debes ver ReadResponse y cinco elementos Song si la base sigue con los datos originales.
3. Para comprobar escrituras, prueba Create con el nombre Prueba SOAP V4 y la ruta ~/songFiles/bensound-adventure.mp3. La respuesta debe ser 1. Ejecuta Read para obtener el Id de esa fila, nunca el de una canción original. Ejecuta Update con ese idSong, el nombre Prueba SOAP V4 editada y la misma ruta. Verifica con Read y finalmente ejecuta Delete con ese mismo Id. Cada escritura exitosa devuelve 1.
4. Mantén el servicio abierto e inicia WebAppPoliMusicV4 con IIS Express. Puedes configurar ambos como proyectos de inicio simultáneo en las propiedades de la solución. Abre http://localhost:64494/Song.aspx y verifica los dos GridView, el enlace Song y el nombre PoliMusic Alexis Villareal. Reproduce bensound-adventure.mp3. Toma aquí el PNG de evidencia.

El servicio usa la BDD_PoliMusic existente con usr_polimusic en localhost,50680. Si cambia el puerto SQL, actualiza Data Source solo en el Web.config del servicio. Si cambia el puerto HTTP del servicio, actualiza WebServiceSongUrl en el Web.config de la web. El cliente SOAP versionado en ServiceReferenceSong sigue el WSDL. No es necesario volver a agregar la referencia en Visual Studio.

Los recursos en el repositorio local se copiaron desde V3. El único MP3 disponible era bensound-adventure.mp3. La base incluye también dreams, energy, scifi y tomorrow. Para reproducir esas filas, copia sus archivos originales a WebAppPoliMusicV4/SongFiles. El ZIP omite las tres carpetas de recursos según la guía. Para reproducir audio desde el ZIP extraído, repón esos recursos desde V3 o desde el material del curso.

## Entregar

Sube el ZIP de V4 y el PNG de Song que muestre ambas tablas, el reproductor y el nombre en la barra. Para el control de versiones, revisa y sube los cambios de V4 y SlnAppPoliMusic.slnx. Puede haber cambios de V3 no relacionados en Git Changes, por lo que conviene incluir solo los archivos del taller.