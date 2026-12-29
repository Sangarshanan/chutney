"""
Circuit board that slowly evolves with
whatever it hears.

Any parameter takes a fixed number or
signal.map(lo, hi) from the lists below.
"""

from src import AudioBands
from src.signals import Drift, Smooth
from src import ISFGenerator, Output, Pipeline

with Pipeline() as pipeline:
    audio = AudioBands(device="VB-Cable")

    # Follow the sound, eased over N seconds
    bass = Smooth(audio.low, 1.5)
    melody = Smooth(audio.mid, 3.0)
    treble = Smooth(audio.high, 1.5)
    energy = Smooth(audio.level, 4.0)

    # Travel lo -> hi -> lo, only with sound.
    # Seconds per round trip at full volume
    morph = Drift(energy, 120)
    swell = Drift(melody, 70, start=0.5)
    dolly = Drift(bass, 50, start=0.3)
    colour = Drift(melody, 150)

    board = ISFGenerator("shaders/circuits.fs")

    # --- Shape ---
    # 1 to 3.5: the pattern itself
    board.fold = morph.map(1.45, 2)
    # 0.05 to 0.6: solder pad radius
    board.pad = swell.map(0.2, 0.3)
    # 0.5 to 3: higher is closer
    board.zoom = dolly.map(1.0, 2.4)
    # 0.01 to 0.1: world scale, also slides
    board.offset = 0.1

    # --- Motion ---
    # -8 to 8: travel speed
    board.rate = energy.map(0.2, 1.6)
    # 0 to 400: pulses along the traces
    board.trace = energy.map(15.0, 110.0)
    # -6.28 to 6.28: rotation
    board.angle = 0.0
    # -3 to 3: pan x, y
    board.center = (0.0, 0.0)
    # 6 to 60: path restart, takes hours
    board.runtime = 24.0

    # --- Light ---
    # 0 to 9: base brightness
    board.glow = treble.map(0.5, 4.0)
    # 0.0005 to 0.0025: trace thickness
    board.intensity = bass.map(0.0008, 0.0015)
    # 0 to 10: solder pad brightness
    board.spark = bass.map(1.5, 5.0)
    # 0.8 to 2.5: lower is darker edges
    board.falloff = 1.5

    # --- Colour (r, g, b) ---
    board.tint = (0.0, 0.5, 0.0)
    board.sparkColor = (1.0, 0.7, 0.3)

    # 1 to 64: smoothness, lower if slow
    board.samples = 16

    output = Output(background=(0, 0, 0))
    # radians: 6.28 is the full colour wheel
    output.hue = colour.map(0.0, 6.28)
    output.saturation = 1.0
    output.contrast = 1.0
    output.exposure = 1.0
    output.bloom = treble.map(0.05, 0.35)
    output.bloom_threshold = 0.7
    # 0 to 0.95: feedback, 0 is off
    output.trails = 0.0
    # above 1 pushes trails outward
    output.trails_zoom = 1.0
    output.vignette = 0.0
    # "none", "aces" or "reinhard"
    output.tonemap = "aces"
    # list of (r, g, b) stops, and its mix
    output.palette = None
    output.palette_mix = 0.0
    # 1 to 4: supersampling, expensive
    output.render_scale = 1.0
    # hides banding in dark gradients
    output.dither = True

    board >> output
