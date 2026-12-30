"""Run the PvP Session through a disposable, pinned loopback TLS/UDP gateway."""
import argparse
import base64
from pathlib import Path
import subprocess
import sys

from cryptography import x509
from cryptography.hazmat.primitives import hashes

root = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(root / "deploy/online"))
from probe import content, staged


def run(server, map_id, full):
    server = server.resolve(strict=True)
    with staged(server, content()) as (address, cert):
        identity = x509.load_pem_x509_certificate(cert.read_bytes())
        pin = base64.b64encode(identity.fingerprint(hashes.SHA256())).decode("ascii")
        config = cert.with_name("online.cfg")
        config.write_text(f"127.0.0.1:{address[1]}\n{pin}\n", encoding="ascii")
        args = ["powershell.exe", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File",
                str(Path(__file__).with_name("versus.ps1")), "-Server", str(server),
                "-OnlineConfig", str(config), "-Players", "8", "-Map", str(map_id)]
        if full:
            args.append("-Full")
        subprocess.run(args, check=True, cwd=root, timeout=420)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("server", type=Path)
    parser.add_argument("--map", type=int, choices=(0, 1), default=0)
    parser.add_argument("--full", action="store_true")
    options = parser.parse_args()
    run(options.server, options.map, options.full)
