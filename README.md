# Mouse Polling Rate Tester

Una herramienta doble (Web y Ejecutable Nativo) para medir de forma precisa los Hercios (Hz) o el *Polling Rate* real de tu ratón.

## Versión Web (HTML/JS)
Usa los eventos `pointermove` y extrae los eventos de hardware originales (`getCoalescedEvents()`) para evadir el límite de Hz que imponen los monitores en el navegador. 
- Abre `index.html` en tu navegador y mueve el ratón.

## Versión Nativa (C#)
Una aplicación de escritorio independiente y súper ligera escrita en C# puro. Lee la API `WM_INPUT` (Raw Input) de Windows, que es el nivel más bajo y preciso para capturar eventos USB del ratón directamente desde el sistema operativo.
- Ejecuta `MouseHzTester.exe`.

---
Creado como un experimento rápido y preciso.
