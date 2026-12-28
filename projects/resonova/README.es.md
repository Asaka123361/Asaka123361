# RESONOVA · Seis caminos para armar una canción

[English](README.md) · [Portafolio](https://github.com/Asaka123361/Asaka123361/blob/main/README.es.md) · [Currículum](https://github.com/Asaka123361/Asaka123361/blob/main/docs/Eduardo-Reyes-ES.pdf)

**Programación de gameplay · Unity 6, C#, Yarn Spinner y TextMesh Pro**  
Prototipo para PC con dos escenas. Una sirve para tocar un piano de cuatro carriles. En la otra, el jugador explora su cuarto y construye una canción.

## La música iba a tiempo, pero las notas se sentían lentas

En las pruebas podía seguir el pulso de oído y aun así fallar al leer las notas. Separé la velocidad de desplazamiento, la altura de la línea de golpe y la compensación de latencia. Así pude ajustar cuánto veía por adelantado, dónde miraba y en qué instante se evaluaba cada tecla.

![Dos notas sostenidas en F y J mientras se acercan otras por D y K.](piano.jpg)

Usé el reloj DSP de Unity para programar el audio y calcular la posición de cada nota. A 120 BPM, un pulso dura 500 ms. Puedo acelerar la lectura y conservar ese pulso. El sistema admite notas simples, acordes y sostenidas. Tres recursos de canción reúnen **13 mapas de prueba** repartidos en seis dificultades, incluido un entrenamiento breve.

## Qué esconde la puntuación

Si toco una nota 40 ms antes y otra 40 ms después, el desfase medio da cero. El error absoluto medio sigue siendo de 40 ms. Por eso mostré las dos medidas junto con los aciertos tempranos y tardíos. El combo modifica los puntos y la precisión se calcula por separado. Las partidas de práctica conservan los récords locales.

![Resultado de una prueba de ritmo con 86,9 % de precisión y 35 ms de error absoluto medio.](scoring.jpg)

## Una misión que se escucha

En *Primera maqueta*, el jugador elige un sonido en la computadora y va al objeto que permite conseguirlo. Cada conversación completada aporta una pista a la mezcla.

| Interacción | Qué aporta a «Jacaranda» |
| --- | --- |
| Tocar en la controladora DJ | Ritmo |
| Escuchar junto a la puerta | Acordes de la calle |
| Descansar en la cama | Una melodía soñada |

Separé la pista elegida de las ya conseguidas. Cancelar una conversación conserva el contador. Las opciones completadas desaparecen del diálogo de Yarn Spinner. Las pistas activas comparten el mismo instante de inicio, así que cualquiera de los seis órdenes permite volver a la computadora y escuchar la mezcla completa.

Las capturas corresponden al prototipo de ritmo. Para probar las interacciones del cuarto usé figuras provisionales. Las dos escenas se prueban por separado y la misión dura una sesión.
