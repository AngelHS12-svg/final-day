# Descargar o clonar Final Day

## Jugar en Windows

La candidata actual es **1.0.0-rc.2**, con música, estados, extracción y diagnóstico de recorrido completo. Su ZIP se llama `FinalDay-1.0.0-rc.2-Windows-x64.zip`; el proyecto editable está en `FinalDay-1.0.0-rc.2-Proyecto-Unity.zip`. Las instrucciones de extracción son iguales a las de las versiones anteriores, que se conservan como antecedentes.

1. Abre [Final Day en GitHub](https://github.com/AngelHS12-svg/final-day). Inicia sesión con una cuenta que tenga acceso al repositorio privado.
2. Abre [Releases](https://github.com/AngelHS12-svg/final-day/releases) y elige el ZIP de Windows desde **Assets**. Para la candidata actual se llama `FinalDay-1.0.0-rc.2-Windows-x64.zip`. El archivo «Source code (zip)» contiene el proyecto editable.
3. Extrae el ZIP completo en una carpeta local. Ejecuta `Final Day.exe` junto a la carpeta `Final Day_Data`, `UnityPlayer.dll` y los demás archivos extraídos. No necesitas instalar Unity para jugar. El ejecutable incluido es para Windows de 64 bits.
4. Consulta [la guía de controles actual](MANUAL-WINDOWS.md) para iniciar una expedición.

Si ya tienes el ZIP de la entrega local, puedes copiarlo a otra computadora y seguir desde el paso 3. En la computadora de desarrollo está en `Entrega/v1.0.0-rc.2/FinalDay-1.0.0-rc.2-Windows-x64.zip`.

## Clonar el proyecto para editarlo

Instala Git y Unity Hub en la otra computadora. En Unity Hub instala el editor **Unity 6000.0.37f1**. Blender es opcional: el proyecto incluye los modelos FBX que Unity necesita y su archivo `.blend` editable.

1. Abre PowerShell donde quieres guardar el proyecto y ejecuta:

   ```powershell
   git clone https://github.com/AngelHS12-svg/final-day.git FinalDay
   cd FinalDay
   ```

2. En Unity Hub selecciona **Add > Add project from disk** y elige la carpeta `FinalDay`, que contiene `Assets`, `Packages` y `ProjectSettings`. Espera a que se importen los paquetes.
3. En Unity abre `Assets/FinalDay/Scenes/SurvivalDemo.unity` y pulsa **Play**.

Si no necesitas historial ni subir cambios, usa **Code > Download ZIP**, extrae el archivo y abre la carpeta resultante en Unity Hub. Para tener una copia que se actualice con `git pull`, usa `git clone`.

## Actualizar la copia o generar tu ejecutable

- Para recibir cambios de GitHub, ejecuta `git pull` en la carpeta clonada. Si modificaste archivos en esa computadora, guarda tus cambios en un commit antes de actualizar.
- Para compilar la candidata, instala el soporte de compilación para Windows de tu editor y usa **Tools > Final Day > Crear ejecutable para entrega (Windows)**. El resultado actual queda en `Builds/FinalDayRelease/`; `Builds/FinalDayDemo/` corresponde a las entregas previas.
- Git no guarda los ejecutables generados, el caché de Unity ni las partidas del refugio. Clonar el proyecto no transfiere tu progreso de una computadora a otra.

Referencia: [Cómo clonar un repositorio en GitHub](https://docs.github.com/en/repositories/creating-and-managing-repositories/cloning-a-repository).
