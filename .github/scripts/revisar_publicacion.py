"""Revisión preventiva del árbol de la demo. Nunca imprime valores encontrados."""
from pathlib import Path
import re
import subprocess
import sys

PROHIBIDOS = {
    ".bak", ".bck", ".bacpac", ".trn", ".mdf", ".ndf", ".ldf", ".sqlite", ".db",
    ".pdf", ".eapx", ".pubxml", ".pfx", ".key", ".pem", ".p12", ".zip", ".rar",
    ".7z", ".exe", ".dll", ".user", ".suo", ".docx", ".xlsx", ".csv",
}
PATRONES = [
    (re.compile(r"-----BEGIN (?:[A-Z0-9 ]+ )?PRIVATE KEY-----"), "clave privada"),
    (re.compile(r"\b(?:gh[pousr]_|github_pat_)[A-Za-z0-9_]{30,}"), "posible token"),
    (re.compile(r"""(?i)(?<![\w"'])(["']?)(?:password|pwd|client.?secret|keyString|ivString|BOOKGO_DATA_KEY)\1"""
                r"""\s*[:=]\s*["'][^"'\r\n]{5,}["']"""), "posible credencial literal"),
    (re.compile(r"""(?i)\b(?:password|pwd)\s*=\s*[^;\s"']+;"""), "contraseña de conexión"),
    (re.compile(r"(?i)\b[\w.+-]+@(?!(?:example\.invalid|example\.org)\b)[\w.-]+\.[a-z]{2,}\b"),
     "correo ajeno a la demo"),
    (re.compile(r"(?i)[a-z]:[\\/]+Users[\\/]+[^\\/\s]+"), "ruta personal"),
]


def revisar(path):
    nombre = path.name.lower()
    if path.is_symlink() or path.suffix.lower() in PROHIBIDOS or nombre in {
        "connectionstring.json", "secrets.json", "appsettings.local.json", ".env"
    } or nombre.startswith(".env.") and nombre != ".env.example":
        yield "archivo excluido"
        return
    if path.suffix.lower() in {".png", ".ico"}:
        return
    try:
        texto = path.read_text(encoding="utf-8-sig")
    except UnicodeError:
        yield "archivo binario sin revisar"
        return
    for patron, motivo in PATRONES:
        if patron.search(texto):
            yield motivo


def main():
    rutas = subprocess.check_output(["git", "ls-files", "-z"]).decode("utf-8").split("\0")
    archivos = [Path(ruta) for ruta in rutas if ruta]
    problemas = [(p, error) for p in archivos for error in revisar(p)]
    for ruta, motivo in problemas:
        print(f"{ruta.as_posix()} | {motivo}")
    print(f"{len(archivos)} archivos revisados. {len(problemas)} alertas.")
    return int(bool(problemas))


if __name__ == "__main__":
    sys.exit(main())
