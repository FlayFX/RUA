"""Assemble la visionneuse autonome à partir des 70 prises de vue de -ruaSerres."""
from base64 import b64encode
from pathlib import Path
import json
import struct

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / 'Logs/Captures/Serres'
DEST = ROOT / 'Builds/RUA - Les Serres.html'
FONTS = ROOT / 'Assets/Resources/Fonts'


def encode(data):
    return b64encode(data).decode('ascii')


def main():
    models = {}
    for group, count, shots in [('V', 10, 2), ('T', 10, 1), ('P', 5, 1), ('S', 10, 2), ('F', 5, 3)]:
        for i in range(1, count + 1):
            for angle in range(shots):
                key = f'{group}{i:02}-{angle}'
                png = (SRC / (key + '.png')).read_bytes()
                if png[:8] != b'\x89PNG\r\n\x1a\n' or struct.unpack('>II', png[16:24]) != (1080, 1080):
                    raise ValueError(key)
                models[key] = 'data:image/png;base64,' + encode(png)
    html = Path(__file__).with_suffix('.html').read_text(encoding='utf8')
    html = html.replace('__ROMAN__', encode((FONTS / 'CourierPrime-Regular.ttf').read_bytes()))
    html = html.replace('__GRAS__', encode((FONTS / 'CourierPrime-Bold.ttf').read_bytes()))
    license_text = (ROOT / 'Docs/CourierPrime-LICENSE.txt').read_text(encoding='utf-8-sig')
    html = html.replace('__LICENSE__', license_text.replace('-->', '-- >'))
    html = html.replace('__ASSETS__', json.dumps(models, separators=(',', ':')))
    DEST.parent.mkdir(exist_ok=True)
    DEST.write_text(html, encoding='utf8')
    print(f'{DEST} · {len(models)} vues · {DEST.stat().st_size / 1048576:.1f} Mio')


if __name__ == '__main__':
    main()
