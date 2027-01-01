// Every sound is made here in code, so there are no audio files to download
const volume = 0.25;

let context;
let output;

const sounds = {
    Click: () => tone({ from: 520, to: 700, length: 0.08, loud: 0.5 }),
    Truck: () => {
        tone({ type: "triangle", from: 70, to: 120, length: 0.7 });
        noise({ from: 200, to: 420, length: 0.7, loud: 0.7 });
    },
    Plane: () => noise({ from: 250, to: 2200, length: 1.5, loud: 2 }),
    Stamp: () => {
        tone({ from: 190, to: 60, length: 0.16 });
        noise({ from: 900, to: 300, length: 0.07, loud: 0.8 });
    },
    Problem: () => {
        tone({ type: "triangle", from: 330, length: 0.18 });
        tone({ type: "triangle", from: 247, length: 0.3, at: 0.2 });
    },
    Right: () => {
        tone({ from: 660, length: 0.12 });
        tone({ from: 880, length: 0.22, at: 0.11 });
    },
    Coin: () => {
        tone({ from: 988, length: 0.08 });
        tone({ from: 1319, length: 0.35, at: 0.08 });
    },
    Wrong: () => tone({ type: "triangle", from: 280, to: 170, length: 0.3 }),
    Delivered: () => {
        [523, 659, 784, 1047].forEach((note, index) => tone({ from: note, length: 0.22, at: index * 0.12 }));
        meow(0.6);
    },
    Meow: () => meow(0)
};

export function play(name) {
    if (!context) {
        context = new AudioContext();
        output = context.createGain();
        output.gain.value = volume;
        output.connect(context.destination);
    }

    if (context.state === "suspended") {
        context.resume();
    }

    sounds[name]();
}

function tone({ type = "sine", from, to = from, at = 0, length, loud = 0.8 }) {
    const start = context.currentTime + at;
    const wave = new OscillatorNode(context, { type });

    wave.frequency.setValueAtTime(from, start);
    wave.frequency.exponentialRampToValueAtTime(to, start + length);
    wave.connect(fade(start, length, loud));
    wave.start(start);
    wave.stop(start + length);
}

function noise({ from, to, length, loud }) {
    const start = context.currentTime;
    const buffer = context.createBuffer(1, context.sampleRate * length, context.sampleRate);
    const samples = buffer.getChannelData(0);

    for (let index = 0; index < samples.length; index++) {
        samples[index] = Math.random() * 2 - 1;
    }

    const source = new AudioBufferSourceNode(context, { buffer });
    const filter = new BiquadFilterNode(context, { type: "bandpass", Q: 1 });

    filter.frequency.setValueAtTime(from, start);
    filter.frequency.exponentialRampToValueAtTime(to, start + length);
    source.connect(filter).connect(fade(start, length, loud));
    source.start(start);
}

// The pitch goes up and down, and the filter opens and closes like a mouth
function meow(at) {
    const start = context.currentTime + at;
    const voice = new OscillatorNode(context, { type: "sawtooth" });
    const mouth = new BiquadFilterNode(context, { type: "bandpass", Q: 2.5 });

    voice.frequency.setValueAtTime(430, start);
    voice.frequency.exponentialRampToValueAtTime(760, start + 0.18);
    voice.frequency.exponentialRampToValueAtTime(390, start + 0.6);
    mouth.frequency.setValueAtTime(700, start);
    mouth.frequency.exponentialRampToValueAtTime(1900, start + 0.22);
    mouth.frequency.exponentialRampToValueAtTime(600, start + 0.6);
    voice.connect(mouth).connect(fade(start, 0.6, 1.8));
    voice.start(start);
    voice.stop(start + 0.6);
}

// A soft start and end, so there is no click noise
function fade(start, length, loud) {
    const gain = context.createGain();

    gain.gain.setValueAtTime(0, start);
    gain.gain.linearRampToValueAtTime(loud, start + Math.min(0.03, length / 3));
    gain.gain.setValueAtTime(loud, start + length * 0.4);
    gain.gain.linearRampToValueAtTime(0, start + length);
    gain.connect(output);

    return gain;
}
