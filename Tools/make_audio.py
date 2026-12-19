# Synthesizes the museum's audio: ambient music loop + 3 sound effects (all original).
import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, lfilter

SR = 44100
OUT = "/mnt/user-data/outputs/arta/audio/"
rng = np.random.default_rng(7)

def save(name, x, peak=0.9):
    x = x / (np.max(np.abs(x)) + 1e-9) * peak
    wavfile.write(OUT + name, SR, (x * 32767).astype(np.int16))

def lowpass(x, hz, order=2):
    b, a = butter(order, hz / (SR / 2), 'low'); return lfilter(b, a, x)

def bandpass(x, lo, hi, order=2):
    b, a = butter(order, [lo / (SR / 2), hi / (SR / 2)], 'band'); return lfilter(b, a, x)

def midi(n): return 440.0 * 2 ** ((n - 69) / 12)

# ---------- ambient music: Am - F - C - G, 4 s per chord, 2 loops = 32 s ----------
chord_len = 4.0
chords = [[57, 60, 64], [53, 57, 60], [48, 52, 55], [55, 59, 62]]   # Am F C G
bars = chords * 2
total = len(bars) * chord_len
N = int(total * SR)
t = np.arange(N) / SR
music = np.zeros(N)

def pad_tone(f, n):
    tt = np.arange(n) / SR
    # soft pad: a few detuned sines with gentle harmonics
    s = sum(np.sin(2 * np.pi * f * d * tt) for d in (0.998, 1.0, 1.003))
    s += 0.3 * np.sin(2 * np.pi * 2 * f * tt) + 0.1 * np.sin(2 * np.pi * 3 * f * tt)
    return s

for i, ch in enumerate(bars):
    start = int(i * chord_len * SR)
    n = int((chord_len + 1.5) * SR)            # overlap into next chord (crossfade)
    env = np.ones(n)
    a = int(1.2 * SR); r = int(1.5 * SR)
    env[:a] = np.linspace(0, 1, a) ** 2
    env[-r:] = np.linspace(1, 0, r) ** 2
    tone = sum(pad_tone(midi(nn), n) for nn in ch) * env
    end = min(N, start + n)
    music[start:end] += tone[:end - start]
    # wrap the overlapping tail to the start, so the loop is seamless
    if start + n > N:
        music[:start + n - N] += tone[N - start:]

    # gentle arpeggio (bell-like) one octave up, 8 notes per chord
    notes = [ch[0] + 12, ch[1] + 12, ch[2] + 12, ch[1] + 12] * 2
    for k, nn in enumerate(notes):
        s0 = start + int(k * chord_len / 8 * SR)
        ln = int(1.6 * SR)
        tt = np.arange(ln) / SR
        f = midi(nn)
        bell = (np.sin(2 * np.pi * f * tt) + 0.25 * np.sin(2 * np.pi * 2.01 * f * tt)) * np.exp(-tt * 3.0)
        bell *= 0.18
        e = s0 + ln
        if e <= N:
            music[s0:e] += bell
        else:
            music[s0:N] += bell[:N - s0]; music[:e - N] += bell[N - s0:]

def loop_lowpass(x, hz):
    # filter three copies and keep the middle one, so the start and end join smoothly
    y = lowpass(np.tile(x, 3), hz); return y[len(x):2 * len(x)]

music = loop_lowpass(music, 3500)
# soft stereo-free "room": a few delayed echoes, wrapped for a seamless loop
wet = np.zeros(N)
for d, g in ((0.11, 0.35), (0.23, 0.25), (0.37, 0.18), (0.53, 0.12)):
    wet += g * np.roll(music, int(d * SR))
music = music + loop_lowpass(wet, 2000)
save("museum_ambient_loop.wav", music, 0.6)

# ---------- UI click: short soft tick ----------
n = int(0.08 * SR); tt = np.arange(n) / SR
click = np.sin(2 * np.pi * 1200 * tt) * np.exp(-tt * 90) + 0.4 * rng.standard_normal(n) * np.exp(-tt * 300)
save("ui_click.wav", bandpass(click, 400, 6000), 0.7)

# ---------- door: wooden creak (resonant, pitch wobble) + soft thump ----------
n = int(1.1 * SR); tt = np.arange(n) / SR
creak_f = 220 + 60 * np.sin(2 * np.pi * 1.3 * tt) + 25 * rng.standard_normal(n).cumsum() / np.sqrt(SR) * 10
phase = 2 * np.pi * np.cumsum(creak_f) / SR
creak = np.sign(np.sin(phase)) * 0.3 + np.sin(phase)            # rough, wood-like
creak = bandpass(creak * (0.6 + 0.4 * rng.random(n)), 300, 2500)
env = np.minimum(1, tt / 0.08) * np.exp(-tt * 1.8)
creak *= env
thump_t = np.arange(int(0.35 * SR)) / SR
thump = np.sin(2 * np.pi * 70 * thump_t) * np.exp(-thump_t * 18) + 0.5 * lowpass(rng.standard_normal(len(thump_t)), 400) * np.exp(-thump_t * 25)
door = np.zeros(int(1.3 * SR))
door[:n] += creak * 0.6
s = int(0.85 * SR); door[s:s + len(thump)] += thump[:len(door) - s] * 1.2
save("door_creak.wav", door, 0.8)

# ---------- bounce: short hollow "tock" ----------
n = int(0.18 * SR); tt = np.arange(n) / SR
f = 520 * np.exp(-tt * 6)            # slight pitch drop
tock = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-tt * 35) + 0.3 * rng.standard_normal(n) * np.exp(-tt * 200)
save("ball_bounce.wav", lowpass(tock, 4000), 0.8)
print("done")
