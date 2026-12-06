"""Run the console game's public interface without third-party Python packages."""
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parent
subprocess.run(["dotnet", "build", "Combat.csproj", "--nologo"], cwd=ROOT, check=True)
dll = ROOT / "bin" / "Debug" / "net10.0" / "Combat.dll"


def play(inputs, expected, *, code=0):
    run = subprocess.run(
        ["dotnet", str(dll)], cwd=ROOT, input=inputs, timeout=10,
        encoding="utf-8", capture_output=True
    )
    output = run.stdout + run.stderr
    if run.returncode != code or any(text not in output for text in expected):
        raise AssertionError(f"Input {inputs!r}, status {run.returncode}: {output[-800:]}")


play("Luna\n1\n1\n1\n1\n1\n", ["Victoria", "Salud final del jugador: 40",
     "Salud final del enemigo: 0", "Turnos realizados: 4", "Pociones restantes: 3"])
play("Sol\n2\n2\n1\n1\n1\n1\n", ["Victoria", "Pociones restantes: 3",
     "Salud final del jugador: 20", "Turnos realizados: 5"])
play("Nube\n3\n2\n1\n1\n1\n1\n", ["Derrota", "Salud final del enemigo: 20"])
play("Flor\nx\n2\n3\n1\n2\n1\n1\n1\n", ["Elige una opción", "Victoria",
     "Pociones restantes: 2", "Salud final del jugador: 40", "Turnos realizados: 6"])
play("Mar\n1\n", ["Se terminó la entrada"], code=1)
print("5 console scenarios passed")
