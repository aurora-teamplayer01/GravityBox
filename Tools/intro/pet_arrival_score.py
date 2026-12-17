"""First Signal · Pet Life. Run with Python, NumPy and SciPy to rebuild the mono cue.
The lab loop's four-note question (D F# A G#) lives in Tools/audio/synth_coghe_audio.py.
Here it only comes into focus when COghe is safe on the scientist's hand.
"""
from pathlib import Path
import numpy as np
from scipy import signal
from scipy.io.wavfile import write

SR = 32000
rng = np.random.default_rng(20261216)
target = Path(__file__).resolve().parents[2] / 'Studies/PetLife/Assets/Resources/PetArrival/FirstSignal.wav'
mix = np.zeros(round(12.55 * SR))
tau = 2 * np.pi


def axis(length):
    return np.arange(round(SR * length)) / SR


def fade(t, duration):
    return np.sin(np.clip(t / duration, 0, 1) * np.pi / 2) ** 2


def put(start, sound, gain, attack=.005, release=.05):
    t = np.arange(len(sound)) / SR
    i = round(SR * start)
    count = min(len(mix) - i, len(t))
    e = fade(t, attack) * fade(t[-1] - t, release)
    mix[i:i+count] += gain * (e * sound)[:count]


def hz(note):
    return 440 * 2 ** ((note - 69) / 12)


def phase(f):
    return tau * np.cumsum(f) / SR


def noise(t, low, high):
    band = signal.butter(3, [low, high], 'bandpass', fs=SR, output='sos')
    n = signal.sosfilt(band, rng.normal(size=len(t)))
    return n / np.std(n)


def chord(start, length, notes, level, swell):
    # Three separately bowed voices per note. Higher harmonics emerge during the swell.
    t = axis(length)
    for i, note in enumerate(notes):
        voice = np.zeros_like(t)
        for spread in [-.0037, 0, .0042]:
            angle = rng.uniform(0, tau)
            pitch = hz(note) * (1 + spread + .0019*np.sin(28*t + angle) + .001*np.cos(4*t))
            p = phase(pitch) + angle
            bright = .35 + .65*fade(t, length*.6)
            for h in range(1, 7):
                voice += np.sin(p*h) * np.exp(-hz(note)*h/2450) / (h**1.35) * (1 if h == 1 else bright)
        voice *= .78 + .2*np.sin(3*t + i)
        put(start + .012*i, voice, level/(1+.16*i), swell, .39*length)


def key(start, note, gain, bell=False, sustain=1.7):
    t = axis(sustain)
    p = tau * hz(note) * t
    if bell:
        partials = [(1, 1, .58), (2, .31, .25), (3.97, .13, .12), (5.52, .05, .036)]
    else:
        partials = [(1, 1, .72), (2.002, .49, .43), (3.005, .22, .24), (4.01, .11, .15)]
    x = sum(a*np.sin(p*r + .9*r)*np.exp(-t/d) for r, a, d in partials)
    x += .023 * noise(t, 280, 3000) * np.exp(-t/.018)
    put(start, x, gain, .002 if bell else .005, .25)


def swoop(start, length, first, last, gain):
    # Turbulent air moving with a pitch bend, broadening towards the close pass.
    t = axis(length)
    p = phase(np.geomspace(first, last, len(t)))
    air = noise(t, 25, 145) * np.cos(p) + .42*noise(t, 25, 500) * np.sin(1.62*p)
    put(start, air + .17*np.sin(p), gain, .72*length, .28*length)


# Night sky and entry. Low mids carry the impact on small speakers.
chord(0, 2.76, [35, 47, 54, 61, 62], .054, .63)
swoop(0, 1.82, 150, 1250, .066)
swoop(.82, .89, 2700, 170, .073)
t = axis(1.68)
p = phase(120 + 520*(t/1.68)**2)
put(.04, np.sin(p)+.36*np.sin(2.01*p), .069, 1.54, .09)
for i, n in enumerate([59, 66, 73]):
    key(.08 + .39*i, n, .081, True)

t = axis(2.02)
p = phase(49 + 108*np.exp(-t/.055))
boom = np.sin(p)+.51*np.sin(2.03*p)+.6*np.sin(2.98*p+.31)
put(1.75, boom*np.exp(-t/.305), .55, .003)
put(1.75, noise(t, 81, 305)*np.exp(-t/.43), .29, .006)
put(1.748, noise(t, 380, 5900)*np.exp(-t/.063), .23, .001)
for _ in range(24):
    t = axis(.14)
    f = rng.uniform(450, 3400)
    chip = np.sin(t*tau*f) + noise(t, 230, 4900)
    put(1.79+rng.random()**2*1.04, chip*np.exp(-t/.018), rng.uniform(.016, .084), .001)

# A mechanical latch turns. Its two detents open onto a weightless suspended fourth.
chord(2.32, 3.44, [42, 54, 57, 61, 64], .049, .76)
t = axis(1.97)
put(2.42, np.sin(tau*146.83*t)*(1+.42*np.cos(16*t)), .068, .46, .62)
for i in [3.19, 3.32, 4.09]:
    u = axis(.15)
    put(i, (np.sin(phase(342+856*np.exp(-u/.012)))+noise(u, 900, 2900))*np.exp(-u/.018), .11, .001)
swoop(3.23, .97, 340, 1870, .043)
put(3.28, noise(t, 3400, 7300)*np.exp(-t/.32), .035, .055)
for i, n in enumerate([66, 71, 73, 76, 81]):
    key(3.89+.083*i, n, .089, True)
# Space for the baby's first coo at 4.75.
chord(4, 2.23, [45, 52, 59, 62], .031, .21)
key(5.16, 57, .122)
key(5.46, 61, .139)
swoop(5.04, .88, 380, 1120, .023)

# Warm contact. Quarter = 0.8s. A rising arpeggio follows the lift of the palm.
for start, length, notes in [
        (5.64, 2.38, [38, 50, 57, 61, 66]),
        (7.15, 1.97, [43, 50, 59, 62, 66]),
        (8.7, 1.87, [47, 54, 57, 62, 64]),
        (9.54, 1.67, [45, 52, 59, 61, 64]),
        (10.27, 2.20, [38, 50, 57, 61, 64, 66])]:
    chord(start, length, notes, .052, .36)
for start, notes in [(5.8, [50, 57, 61, 66]), (7.4, [43, 50, 59, 62]),
                     (9., [47, 54]), (9.8, [45, 52]), (10.6, [50, 57, 64, 66])]:
    for i, n in enumerate(notes):
        key(start+i*.40, n, .25 if not i else .17)
for i, n in enumerate([74, 78, 81, 80, 78, 74]):
    key(5.8+i*.40, n, .206 if i < 4 else .166, True)
for i, n in enumerate([62, 66, 69, 73, 76, 81, 85]):
    key(8.2+i*.16, n, .137-i*.006, True)
swoop(8.1, 1.35, 260, 1080, .025)

# Glass release with the sound of a bead peeling off. Let the lab loop take the final chord.
key(9.62, 88, .085, True)
key(9.87, 85, .089, True)
swoop(9.67, .94, 1230, 220, .035)
u = axis(.36)
put(10.35, np.sin(phase(399+956*(u/.22)**1.54))*np.exp(-u/.067), .22, .002)
for i, n in enumerate([86, 81, 78, 76, 74]):
    key(10.46+i*.215, n, .098, True)
swoop(10.65, 1.5, 880, 160, .032)
for i, n in enumerate([69, 74, 78, 81, 88]):
    key(11.63+i*.079, n, .092, True)

# A short diffuse room response, filtered to keep the bass and glints clear.
t = axis(1.25)
ir = noise(t, 310, 4800) * np.exp(-t/.206) * fade(t, .042)
mix += signal.fftconvolve(mix, ir/np.linalg.norm(ir))[:len(mix)]*.3
mix = signal.sosfilt(signal.butter(2, 42, 'highpass', fs=SR, output='sos'), mix)
mix = .72*np.tanh(1.45*mix) * fade(axis(12.55)[::-1], .52)
assert np.isfinite(mix).all() and np.max(np.abs(mix)) < .75
target.parent.mkdir(exist_ok=True, parents=True)
write(target, SR, np.round(mix*32767).astype('<i2'))
