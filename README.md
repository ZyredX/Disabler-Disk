# Disabler Disk

Disabler Disk es una aplicación sencilla de Windows Forms desarrollada en C# que permite activar y desactivar un disco duro específico del sistema mediante comandos de PowerShell.

## Características

- Interfaz gráfica sencilla con botones para activar y desactivar el disco.
- Utiliza los comandos de PowerShell `Enable-PnpDevice` y `Disable-PnpDevice`.
- Solicita automáticamente privilegios de administrador para ejecutar los comandos necesarios.

## Requisitos

- Windows 10 o superior (con PowerShell incluido).
- Permisos de Administrador (la aplicación pedirá elevación de privilegios al ejecutar una acción).
- .NET Framework (versión compatible con la configuración del proyecto).

## Configuración

Actualmente, la aplicación está configurada para apuntar a un ID de instancia de hardware específico:
`SCSI\DISK&VEN_&PROD_ST1000LM035-1RK1\4&15C244E0&0&000000`

Para usar esta aplicación con un disco diferente, debes cambiar el valor de la variable `discoId` en el archivo `Form1.cs` por el ID de instancia del dispositivo que deseas controlar. Puedes encontrar este ID de instancia desde el Administrador de dispositivos de Windows, en las Propiedades del disco > pestaña Detalles > "Ruta de acceso de la instancia del dispositivo" (o ID de hardware).

## Uso

1. Ejecuta la aplicación.
2. Haz clic en el botón correspondiente para activar o desactivar el disco.
3. Se abrirá una ventana de confirmación de permisos de administrador (UAC). Acéptala.
4. Aparecerá un mensaje indicando si el disco ha sido activado o desactivado exitosamente.

## Advertencia

- **Úsalo bajo tu propio riesgo.** Desactivar el disco duro equivocado (especialmente donde está el sistema operativo) puede causar inestabilidad en el sistema.
- Asegúrate de conocer exactamente el ID de instancia del dispositivo antes de realizar modificaciones en el código.
