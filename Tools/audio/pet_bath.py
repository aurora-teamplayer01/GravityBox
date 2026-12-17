"""Short, original mono foley. The shower overlaps on a soft 0.58 s crossfade."""
from math import exp, sin, tau
from pathlib import Path
from random import Random
import struct
import wave

out = Path(__file__).resolve().parents[2] / "Studies/PetLife/Assets/Resources/COgheAudio"
out.mkdir(parents=True, exist_ok=True)
sr = 24000
rng = Random(407)

def sound(name, duration, peak, bubbles, cutoff):
    result = []
    low = body = slow = 0
    for i in range(round(duration * sr)):
        t = i / sr
        low += cutoff * (rng.uniform(-1, 1) - low)
        body += .09 * (low - body)
        slow += .025 * (low - slow)
        texture = .38 * (low - body) + .82 * (body - slow)
        if name == 'rinse':
            a = min(1, t / .13, (duration - t) / .13)
            env = sin(1.570796 * a)
        else:
            env = sin(3.141593 * t / duration) ** 2
            env *= .62 + .38 * sin(14*t+.35) ** 2
        result.append(texture * env)
    for _ in range(bubbles):
        start = rng.randrange(90, len(result)-1550)
        freq = rng.uniform(540, 2200)
        amp = rng.uniform(.035, .14) if name == 'rinse' else rng.uniform(.1, .20)
        for i in range(1500):
            t = i / sr
            result[start+i] += amp * sin(tau * freq * t * (1+6*t)) * (1-exp(-920*t)) * exp(-83*t)
    gain = peak * 32767 / max(map(abs, result))
    with wave.open(str(out / ('wash_'+name+'.wav')), 'wb') as f:
        f.setparams((1, 2, sr, 0, 'NONE', ''))
        f.writeframes(struct.pack('<%dh' % len(result), *(round(v * gain) for v in result)))

sound('rinse', .71, .74, 31, .74)
sound('soap', .44, .59, 9, .38)
sound('dry', .33, .72, 0, .26)
