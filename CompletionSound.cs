using System;
using System.IO;
using System.Media;

namespace BaiduRenamer
{
    // The melody is generated in memory, so no sound file is needed alongside the app.
    internal static class CompletionSound
    {
        private const int SampleRate = 44100;
        private const int DurationSeconds = 5;

        public static void Play()
        {
            using (MemoryStream wave = CreateWave())
            using (SoundPlayer player = new SoundPlayer(wave))
            {
                player.PlaySync();
            }
        }

        internal static MemoryStream CreateWave()
        {
            // Two gentle ascending phrases, ending on a sustained high note.
            double[] frequencies = { 523.25, 659.25, 783.99, 1046.50, 783.99, 1046.50, 1318.51, 1567.98 };
            double[] starts = { 0.0, 0.28, 0.56, 0.84, 1.45, 1.73, 2.01, 2.29 };
            double[] lengths = { 0.38, 0.38, 0.38, 0.65, 0.38, 0.38, 0.38, 2.4 };
            int sampleCount = SampleRate * DurationSeconds;
            MemoryStream wave = new MemoryStream(44 + sampleCount * 2);
            BinaryWriter writer = new BinaryWriter(wave);
            writer.Write(new char[] { 'R', 'I', 'F', 'F' });
            writer.Write(36 + sampleCount * 2);
            writer.Write(new char[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(new char[] { 'd', 'a', 't', 'a' });
            writer.Write(sampleCount * 2);

            for (int i = 0; i < sampleCount; i++)
            {
                double time = (double)i / SampleRate;
                double value = 0;
                for (int note = 0; note < frequencies.Length; note++)
                {
                    double elapsed = time - starts[note];
                    if (elapsed < 0 || elapsed >= lengths[note]) continue;
                    double attack = Math.Min(1, elapsed / 0.025);
                    double release = Math.Min(1, (lengths[note] - elapsed) / 0.22);
                    double envelope = attack * release * Math.Exp(-1.5 * elapsed);
                    double phase = 2 * Math.PI * frequencies[note] * elapsed;
                    value += envelope * (Math.Sin(phase) + 0.18 * Math.Sin(phase * 2));
                }
                value = Math.Max(-1, Math.Min(1, value * 0.24));
                writer.Write((short)(value * short.MaxValue));
            }

            writer.Flush();
            wave.Position = 0;
            return wave;
        }
    }
}
