using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace WeDraw.Coloring
{
    internal static class ColoringProgressStore
    {
        const int Magic = 0x57444331;
        static readonly object gate = new object();
        static readonly object fileGate = new object();
        static readonly Dictionary<string, byte[]> latest = new Dictionary<string, byte[]>();
        static Task pending = Task.CompletedTask;

        internal static string PathFor(bool fill, string id) =>
            Path.Combine(Application.persistentDataPath, "WeDrawColoring",
                fill ? "ColorFill" : "Paint", id + ".wdcolor");

        internal static bool Load(bool fill, ColoringPicture picture, Color32[] pixels) =>
            Load(fill, picture, pixels, 0);

        static bool Load(bool fill, ColoringPicture picture, Color32[] pixels, int depth)
        {
            if (depth > 4) return false;
            string path = PathFor(fill, picture.saveId);
            byte[] data;
            lock (gate) latest.TryGetValue(path, out data);
            if (data == null)
                lock (fileGate) data = File.Exists(path) ? File.ReadAllBytes(path) : null;
            if (data == null) return LoadPrevious(fill, picture, pixels, depth);
            if (data.Length != 16 + pixels.Length * 4 ||
                BitConverter.ToInt32(data, 0) != Magic ||
                BitConverter.ToInt32(data, 4) != picture.Width ||
                BitConverter.ToInt32(data, 8) != picture.Height ||
                BitConverter.ToInt32(data, 12) != pixels.Length) return false;
            for (int i = 0; i < pixels.Length; i++)
            {
                int at = 16 + i * 4;
                pixels[i] = picture.LabelAt(i) > 0
                    ? new Color32(data[at], data[at + 1], data[at + 2], data[at + 3]) : default;
            }
            return true;
        }

        static float Reproject(float v, float a, float b, float c, float d)
        {
            if (v < a) return v / a * c;
            if (v > b) return d + (v - b) / (1 - b) * (1 - d);
            return c + (v - a) / (b - a) * (d - c);
        }

        static bool LoadPrevious(bool fill, ColoringPicture picture, Color32[] pixels, int depth)
        {
            var previous = picture.previousArtwork;
            if (previous == null || previous == picture) return false;
            var old = new Color32[previous.Width * previous.Height];
            if (!Load(fill, previous, old, depth + 1)) return false;
            Rect target = picture.artworkUv;
            Rect source = previous.backgroundRegion > 0 ? previous.artworkUv : new Rect(0, 0, 1, 1);
            for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                int at = y * picture.Width + x, label = picture.LabelAt(at);
                if (label == 0) continue;
                bool background = label == picture.backgroundRegion;
                if (background && previous.backgroundRegion == 0) continue;
                var uv = new Vector2((x + .5f) / picture.Width, (y + .5f) / picture.Height);
                if (background)
                    uv = new Vector2(Reproject(uv.x, target.xMin, target.xMax, source.xMin, source.xMax),
                        Reproject(uv.y, target.yMin, target.yMax, source.yMin, source.yMax));
                else
                {
                    if (!target.Contains(uv)) continue;
                    uv = source.position + Vector2.Scale((uv - target.position) / target.size, source.size);
                }
                int ox = Mathf.Clamp((int)(uv.x * previous.Width), 0, previous.Width - 1);
                int oy = Mathf.Clamp((int)(uv.y * previous.Height), 0, previous.Height - 1);
                int index = oy * previous.Width + ox, oldLabel = previous.LabelAt(index);
                if (background ? oldLabel == previous.backgroundRegion : oldLabel > 0 && oldLabel != previous.backgroundRegion)
                    pixels[at] = old[index];
            }
            return true;
        }

        internal static void Queue(bool fill, ColoringPicture picture, Color32[] pixels)
        {
            string path = PathFor(fill, picture.saveId);
            var data = new byte[16 + pixels.Length * 4];
            Buffer.BlockCopy(BitConverter.GetBytes(Magic), 0, data, 0, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(picture.Width), 0, data, 4, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(picture.Height), 0, data, 8, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(pixels.Length), 0, data, 12, 4);
            for (int i = 0; i < pixels.Length; i++)
            {
                int at = 16 + i * 4; Color32 c = pixels[i];
                data[at] = c.r; data[at + 1] = c.g; data[at + 2] = c.b; data[at + 3] = c.a;
            }
            lock (gate)
            {
                latest[path] = data;
                pending = pending.ContinueWith(_ => Write(path, data), TaskScheduler.Default);
            }
        }

        static void Write(string path, byte[] data)
        {
            try
            {
                lock (fileGate)
                {
                    lock (gate) if (latest[path] != data) return;
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    string temporary = path + ".tmp";
                    File.WriteAllBytes(temporary, data);
                    if (File.Exists(path)) File.Replace(temporary, path, null);
                    else File.Move(temporary, path);
                }
            }
            catch (Exception error) { Debug.LogError("[WeDraw Coloring] Save failed: " + error.Message); }
        }

        internal static void Flush()
        {
            Task task;
            lock (gate) task = pending;
            task.GetAwaiter().GetResult();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Flush();
            lock (gate) { latest.Clear(); pending = Task.CompletedTask; }
        }
    }
}
