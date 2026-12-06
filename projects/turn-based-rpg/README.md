# Turn-based RPG in C#

A small Spanish-language console game about turn order and resource management. This is a self-contained programming exercise, separate from *The Final Mask*. The portfolio edition adds a .NET project, an explicit exit on end-of-input, culture-independent capitalization and repeatable checks.

## Play

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). From this directory run:

```sh
dotnet run
```

Enter a name and select a class. The guardian starts at 120 HP and deals 20 damage. The player starts at 100 HP with three potions.

| Choice | Class | Damage per hit |
| --- | --- | ---: |
| 1 | Guerrero | 30 |
| 2 | Mago | 35 |
| 3 | Arquero | 25 |

**1** attacks. The guardian responds only if still alive. **2** restores up to 30 HP. An attempt at full health keeps the potion but still gives the guardian a turn. **3** shows both characters and increments the turn counter without triggering an enemy action.

## Reproduce a result

Enter a name, choose **1** and attack four times. The last hit ends combat before the enemy can respond. Expect a win with 40 HP, no potions used and four turns.

Run `python smoke-test.py` with Python 3.9+ and the same SDK to check five sessions against the actual console output, including invalid input, healing, defeat and early end-of-input. The test builds the project in Debug mode.

[Read the game loop and character classes](Program.cs)
