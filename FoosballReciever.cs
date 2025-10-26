using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

public class FoosballReceiver : MonoBehaviour
{
    [Header("Connection")]
    public string host = "172.20.10.9"; // <-- set to your Pi's IP
    public int port = 5555;

    [Header("Latest values (read-only)")]
    public long tsMs;
    public int pull0, rot0, pull1, rot1, pull2, rot2, pull3, rot3;

    private Thread _thread;
    private volatile bool _running;
    private object _lock = new object();

    public void Start()
    {
        _running = true;
        _thread = new Thread(ReaderThread) { IsBackground = true };
        _thread.Start();
    }

    public void OnDestroy()
    {
        _running = false;
        try { _thread?.Join(200); } catch { }
    }

    private void ReaderThread()
    {
        try
        {
            using (var client = new TcpClient())
            {
                client.Connect(host, port);
                using (var ns = client.GetStream())
                using (var sr = new StreamReader(ns))
                using (var sw = new StreamWriter(ns)) // for commands (RESET/RATE)
                {
                    sw.AutoFlush = true;

                    // Optional: set rate from Unity side
                    sw.WriteLine("RATE 200");

                    string line;
                    while (_running && (line = sr.ReadLine()) != null)
                    {
                        if (line.Length == 0) continue;
                        if (line[0] == '#') continue; // skip header comments

                        // CSV: ts_ms,pull0,rot0,pull1,rot1,pull2,rot2,pull3,rot3
                        var parts = line.Split(',');
                        if (parts.Length != 9) continue;

                        long ts; int p0, r0, p1, r1, p2, r2, p3, r3;
                        if (long.TryParse(parts[0], out ts) &&
                            int.TryParse(parts[1], out p0) &&
                            int.TryParse(parts[2], out r0) &&
                            int.TryParse(parts[3], out p1) &&
                            int.TryParse(parts[4], out r1) &&
                            int.TryParse(parts[5], out p2) &&
                            int.TryParse(parts[6], out r2) &&
                            int.TryParse(parts[7], out p3) &&
                            int.TryParse(parts[8], out r3))
                        {
                            lock (_lock)
                            {
                                tsMs = ts;
                                pull0 = p0; rot0 = r0;
                                pull1 = p1; rot1 = r1;
                                pull2 = p2; rot2 = r2;
                                pull3 = p3; rot3 = r3;
                            }
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("FoosballReceiver thread error: " + e.Message);
        }
    }

    // Example: get a snapshot safely (call from your gameplay code)
    public (long ts, int p0, int r0, int p1, int r1, int p2, int r2, int p3, int r3) GetSnapshot()
    {
        lock (_lock)
        {
            return (tsMs, pull0, rot0, pull1, rot1, pull2, rot2, pull3, rot3);
        }
    }

    // Example: zero all counts from Unity (button/keypress)
    public void ResetCounts()
    {
        // You can expand ReaderThread to keep StreamWriter available outside and send here.
        // Simpler: create a second TCP client just to send the command once:
        new Thread(() =>
        {
            try
            {
                using (var c = new TcpClient(host, port))
                using (var sw = new StreamWriter(c.GetStream()))
                {
                    sw.AutoFlush = true;
                    sw.WriteLine("RESET");
                }
            }
            catch { }
        }).Start();
    }
}
