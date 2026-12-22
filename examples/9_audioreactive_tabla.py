from src import AudioBands, CameraOverlay, Impulse, ISFFilter, Output, Pipeline

with Pipeline() as pipeline:
    audio = AudioBands(
        # device="VB-Cable",
        attack=0.01,
        release=0.16,
    )
    tabla = ISFFilter("shaders/tabla_lotus.fs")

    tabla.bass = audio.low
    tabla.strike = Impulse(audio.low)
    tabla.resonance = audio.mid
    tabla.treble = audio.high
    tabla.flow = (audio.level ** 0.7).map(0.0, 0.55)

    output = Output()
    tabla >> output
