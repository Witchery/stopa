"""Serve a local STOPA build using only Python 3's standard library."""

import argparse
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import webbrowser


ROOT = Path(__file__).resolve().parents[2] / "Builds" / "WebGL"


class GameHandler(SimpleHTTPRequestHandler):
    def list_directory(self, path):
        self.send_error(404)

    def guess_type(self, path):
        if path.endswith(".unityweb"):
            path = path[:-len(".unityweb")]
        if path.endswith(".wasm"):
            return "application/wasm"
        if path.endswith(".js"):
            return "application/javascript"
        return super().guess_type(path)

    def end_headers(self):
        # Unity's gzip fallback uses .unityweb for data, JS and WebAssembly.
        # Detect the actual bytes so builds with compression disabled still work.
        path = Path(self.translate_path(self.path))
        if path.suffix == ".unityweb" and path.is_file():
            with path.open("rb") as stream:
                if stream.read(2) == b"\x1f\x8b":
                    self.send_header("Content-Encoding", "gzip")
        self.send_header("Cache-Control", "no-cache")
        super().end_headers()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--port", type=int, default=8765)
    parser.add_argument("--no-browser", action="store_true")
    args = parser.parse_args()
    if not (ROOT / "index.html").is_file():
        parser.error("Missing Builds/WebGL/index.html. Run STOPA > Build WebGL in Unity.")
    handler = partial(GameHandler, directory=str(ROOT))
    with ThreadingHTTPServer(("127.0.0.1", args.port), handler) as server:
        url = f"http://127.0.0.1:{server.server_port}/"
        print(f"STOPA  {url}  (Ctrl+C to stop)", flush=True)
        if not args.no_browser:
            webbrowser.open(url)
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass


if __name__ == "__main__":
    main()
