# RESONOVA · One song, six paths

[Español](README.es.md) · [Back to my portfolio](https://github.com/Asaka123361/Asaka123361) · [Résumé](https://github.com/Asaka123361/Asaka123361/blob/main/docs/Eduardo-Reyes-EN.pdf)

**Gameplay programming · Unity 6, C#, Yarn Spinner, TextMesh Pro**  
A PC prototype in two scenes. One tests how players read a four-lane rhythm chart. The other lets them assemble a song while exploring a bedroom.

## What if the music is in sync but the notes feel slow?

That happened in playtesting. I separated three controls so I could tune each one independently. Scroll speed changes how early the next note becomes visible. The hit line changes where the player aims. Timing offset changes when input is judged.

![A four-lane chart in the Unity prototype. F and J are held while notes approach on D and K.](piano.jpg)

I used Unity's DSP clock to schedule playback and calculate note positions. At 120 BPM a beat lasts 500 ms. A player can speed up the display while the beat and chart stay the same. The chart reader supports taps, chords and holds. Three song assets contain **13 test charts** across six difficulty levels, including a short training exercise.

## What a score hides

I gave players a breakdown of early and late hits, mean offset and mean absolute error. A 40 ms early hit followed by a 40 ms late hit averages to zero, but the average distance from the beat is still 40 ms. Combo affects score. Accuracy is calculated separately. Practice runs leave local records intact.

![Result from an earlier playtest with 86.9 percent accuracy and a 35 ms mean absolute timing error.](scoring.jpg)

## An RPG quest you can hear

In *Primera maqueta*, the player picks a sound on the computer, then moves to the object that unlocks it. Each completed conversation adds one recorded layer to the mix.

| Interaction | Contribution to “Jacaranda” |
| --- | --- |
| Play the DJ controller | Rhythm |
| Listen by the door | Street chords |
| Rest on the bed | A melody from a dream |

I track the selected sound separately from the layers already collected. Cancelling a conversation leaves the count unchanged. Yarn Spinner filters out finished choices, and all active tracks start at the same scheduled instant. All six orders lead back to the computer for the final mix.

The screenshots show the rhythm prototype. I kept the room in blockout while testing interactions. The two scenes remain separate, and quest progress lasts for the session.
