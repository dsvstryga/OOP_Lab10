using System;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;

namespace WindowsFormsApp1
{
    public class Form1 : Form
    {
        Thread thread1, thread2, thread3;
        RichTextBox rtb1, rtb2, rtb3;

        public Form1()
        {
            this.Text = "Варіант 19 — 3-WAY | SHA-1 | Ріп ван Вінкль";
            this.Size = new Size(760, 430);

            var lbl1 = new Label { Text = "3-WAY", Location = new Point(10, 8), Size = new Size(230, 18) };
            var lbl2 = new Label { Text = "SHA-1", Location = new Point(250, 8), Size = new Size(230, 18) };
            var lbl3 = new Label { Text = "Ріп ван Вінкль", Location = new Point(490, 8), Size = new Size(230, 18) };

            rtb1 = new RichTextBox { Location = new Point(10, 28), Size = new Size(230, 200), ReadOnly = true, BackColor = Color.White, Font = new Font("Consolas", 8f) };
            rtb2 = new RichTextBox { Location = new Point(250, 28), Size = new Size(230, 200), ReadOnly = true, BackColor = Color.White, Font = new Font("Consolas", 8f) };
            rtb3 = new RichTextBox { Location = new Point(490, 28), Size = new Size(230, 200), ReadOnly = true, BackColor = Color.White, Font = new Font("Consolas", 8f) };

            var b1 = new Button { Text = "Запустити 1 потік", Location = new Point(10, 235), Size = new Size(230, 26) };
            var b2 = new Button { Text = "Запустити 2 потік", Location = new Point(250, 235), Size = new Size(230, 26) };
            var b3 = new Button { Text = "Запустити 3 потік", Location = new Point(490, 235), Size = new Size(230, 26) };
            var b4 = new Button { Text = "Зупинити 1 потік", Location = new Point(10, 267), Size = new Size(230, 26), ForeColor = Color.Red };
            var b5 = new Button { Text = "Зупинити 2 потік", Location = new Point(250, 267), Size = new Size(230, 26), ForeColor = Color.Red };
            var b6 = new Button { Text = "Зупинити 3 потік", Location = new Point(490, 267), Size = new Size(230, 26), ForeColor = Color.Red };
            var b7 = new Button { Text = "Запустити всі потоки", Location = new Point(10, 305), Size = new Size(710, 28) };
            var b8 = new Button { Text = "Зупинити всі потоки", Location = new Point(10, 339), Size = new Size(710, 28), ForeColor = Color.Red };

            b1.Click += (s, e) => Run(ref thread1, Method_3WAY);
            b2.Click += (s, e) => Run(ref thread2, Method_SHA1);
            b3.Click += (s, e) => Run(ref thread3, Method_RVW);
            b4.Click += (s, e) => Stop(ref thread1);
            b5.Click += (s, e) => Stop(ref thread2);
            b6.Click += (s, e) => Stop(ref thread3);
            b7.Click += (s, e) => { Run(ref thread1, Method_3WAY); Run(ref thread2, Method_SHA1); Run(ref thread3, Method_RVW); };
            b8.Click += (s, e) => { Stop(ref thread1); Stop(ref thread2); Stop(ref thread3); };
            this.FormClosing += (s, e) => { Stop(ref thread1); Stop(ref thread2); Stop(ref thread3); };

            this.Controls.AddRange(new Control[] { lbl1, lbl2, lbl3, rtb1, rtb2, rtb3, b1, b2, b3, b4, b5, b6, b7, b8 });
        }

        void Run(ref Thread t, ThreadStart m)
        {
            if (t == null || !t.IsAlive)
            {
                t = new Thread(m) { IsBackground = true };
                t.Start();
            }
        }

        void Stop(ref Thread t)
        {
            try { if (t != null && t.IsAlive) { t.Interrupt(); t = null; } } catch { }
        }

        // ── 3-WAY ──────────────────────────────────────────────────
        void Method_3WAY()
        {
            var rnd = new Random();
            uint[] RC = { 0x0b0b, 0x1616, 0x2c2c, 0x5858, 0xb0b0, 0x7171, 0xe2e2, 0xd5d5, 0xbbbb, 0x6767, 0xcece };
            try
            {
                while (true)
                {
                    Thread.Sleep(600);
                    uint p0 = (uint)rnd.Next(), p1 = (uint)rnd.Next(), p2 = (uint)rnd.Next();
                    uint k0 = (uint)rnd.Next(), k1 = (uint)rnd.Next(), k2 = (uint)rnd.Next();
                    uint a = p0, b = p1, c = p2;
                    for (int r = 0; r < 11; r++)
                    {
                        a ^= k0 ^ (RC[r] << 16); b ^= k1; c ^= k2 ^ RC[r];
                        uint ta = a ^ (a >> 16) ^ (b << 16) ^ (b >> 16) ^ (c << 16) ^ (c >> 16);
                        uint tb = a ^ (a >> 8) ^ (b << 24) ^ c ^ (c >> 8) ^ (a << 24);
                        uint tc = a ^ b ^ (b >> 16) ^ (c << 16);
                        a = ta; b = tb; c = tc;
                        a = (a << 1) | (a >> 31); c = (c << 22) | (c >> 10);
                    }
                    string txt = $"Блок: {p0:X8}{p1:X8}{p2:X8}\r\nКлюч: {k0:X8}{k1:X8}{k2:X8}\r\n  =>  {a:X8}{b:X8}{c:X8}\r\n";
                    rtb1.Invoke((MethodInvoker)(() => { rtb1.AppendText(txt); rtb1.ScrollToCaret(); }));
                }
            }
            catch (ThreadInterruptedException) { }
        }

        // ── SHA-1 ──────────────────────────────────────────────────
        void Method_SHA1()
        {
            var rnd = new Random();
            try
            {
                while (true)
                {
                    Thread.Sleep(600);
                    string msg = rnd.Next(100000, 999999).ToString();
                    byte[] data = Encoding.UTF8.GetBytes(msg);
                    uint H0 = 0x67452301, H1 = 0xEFCDAB89, H2 = 0x98BADCFE, H3 = 0x10325476, H4 = 0xC3D2E1F0;
                    int ol = data.Length, pl = ol + 1 + ((55 - ol % 64 + 64) % 64) + 8;
                    byte[] pad = new byte[pl];
                    Array.Copy(data, pad, ol); pad[ol] = 0x80;
                    long bits = (long)ol * 8;
                    for (int i = 0; i < 8; i++) pad[pl - 1 - i] = (byte)(bits >> (i * 8));
                    uint[] W = new uint[80];
                    for (int i = 0; i < 16; i++) { int o = i * 4; W[i] = o + 3 < pl ? ((uint)pad[o] << 24 | (uint)pad[o + 1] << 16 | (uint)pad[o + 2] << 8 | pad[o + 3]) : 0u; }
                    for (int i = 16; i < 80; i++) { uint w = W[i - 3] ^ W[i - 8] ^ W[i - 14] ^ W[i - 16]; W[i] = (w << 1) | (w >> 31); }
                    uint a = H0, b = H1, c = H2, d = H3, e = H4;
                    for (int i = 0; i < 80; i++)
                    {
                        uint f, k;
                        if (i < 20) { f = (b & c) | (~b & d); k = 0x5A827999; }
                        else if (i < 40) { f = b ^ c ^ d; k = 0x6ED9EBA1; }
                        else if (i < 60) { f = (b & c) | (b & d) | (c & d); k = 0x8F1BBCDC; }
                        else { f = b ^ c ^ d; k = 0xCA62C1D6; }
                        uint t = ((a << 5) | (a >> 27)) + f + e + k + W[i];
                        e = d; d = c; c = (b << 30) | (b >> 2); b = a; a = t;
                    }
                    string hash = $"{H0 + a:X8}{H1 + b:X8}{H2 + c:X8}{H3 + d:X8}{H4 + e:X8}";
                    string txt = $"Вхід: \"{msg}\"\r\nHash: {hash}\r\n";
                    rtb2.Invoke((MethodInvoker)(() => { rtb2.AppendText(txt); rtb2.ScrollToCaret(); }));
                }
            }
            catch (ThreadInterruptedException) { }
        }

        // ── Ріп ван Вінкль ─────────────────────────────────────────
        uint lfsr = 0b10110100110101010111001101u;
        byte LfsrStep()
        {
            uint bit = ((lfsr >> 25) ^ (lfsr >> 22) ^ (lfsr >> 2) ^ lfsr) & 1u;
            lfsr = ((lfsr << 1) | bit) & 0x3FFFFFFu;
            return (byte)(lfsr & 0xFF);
        }

        void Method_RVW()
        {
            var rnd = new Random();
            string abc = "АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЮЯ";
            try
            {
                while (true)
                {
                    Thread.Sleep(600);
                    int len = 5 + rnd.Next(5);
                    var plain = new char[len];
                    for (int i = 0; i < len; i++) plain[i] = abc[rnd.Next(abc.Length)];
                    int skip = 3 + rnd.Next(8);
                    for (int s = 0; s < skip; s++) LfsrStep();
                    var cipher = new char[len];
                    for (int i = 0; i < len; i++) { byte g = LfsrStep(); cipher[i] = abc[(abc.IndexOf(plain[i]) + g) % abc.Length]; }
                    string txt = $"Текст:  {new string(plain)}\r\nПропуск: {skip}\r\nCipher: {new string(cipher)}\r\n";
                    rtb3.Invoke((MethodInvoker)(() => { rtb3.AppendText(txt); rtb3.ScrollToCaret(); }));
                }
            }
            catch (ThreadInterruptedException) { }
        }
    }
}