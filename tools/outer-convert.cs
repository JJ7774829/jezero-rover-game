using System; using System.IO; using System.Drawing; using System.Drawing.Imaging;
public static class Outer {
  const double R = 3396190, D2R = Math.PI / 180, LAT0 = 18.32, LON0 = 77.70, MPP = 27.34375, MPU = 22.5;
  const int CX = 1022, CY = 948, OUT = 1024; const double OW = 18000;
  static double E(double x) { return -28000 + CX * MPP + x * MPU; }
  static double Nn(double z) { return 28000 - CY * MPP - z * MPU; }
  static double Lon(double x) { return LON0 + E(x) / (R * Math.Cos(LAT0 * D2R)) / D2R; }
  static double Lat(double z) { return LAT0 + Nn(z) / R / D2R; }
  public static string Run(string dl, string outDir) {
    // ---- heights ----
    byte[] raw = File.ReadAllBytes(Path.Combine(dl, "mola_rows.bin"));
    int rows = raw.Length / 23040, row0 = 2849, W = 11520;
    Func<int, int, double> M = (r, c) => { r = Math.Max(0, Math.Min(rows - 1, r)); c = ((c % W) + W) % W; int o = r * 23040 + c * 2; return (short)((raw[o] << 8) | raw[o + 1]); };
    short[] hs = new short[OUT * OUT]; double mn = 1e9, mx = -1e9;
    for (int j = 0; j < OUT; j++) for (int i = 0; i < OUT; i++) {
      double x = -OW / 2 + (i + 0.5) * OW / OUT, z = -OW / 2 + (j + 0.5) * OW / OUT;
      double fr = (44 - Lat(z)) * 128 - 0.5 - row0, fc = Lon(x) * 128 - 0.5;
      int r = (int)Math.Floor(fr), c = (int)Math.Floor(fc); double tr = fr - r, tc = fc - c;
      double h = (M(r, c) * (1 - tc) + M(r, c + 1) * tc) * (1 - tr) + (M(r + 1, c) * (1 - tc) + M(r + 1, c + 1) * tc) * tr;
      hs[j * OUT + i] = (short)Math.Round(h); mn = Math.Min(mn, h); mx = Math.Max(mx, h);
    }
    byte[] ob = new byte[OUT * OUT * 2]; Buffer.BlockCopy(hs, 0, ob, 0, ob.Length);   // little-endian Int16
    File.WriteAllBytes(Path.Combine(outDir, "outer_height.bin"), ob);
    // ---- color: stitch Viking tiles (z7, 1.40625 deg, 256 px) ----
    int T = 256, tc0 = 180, tr0 = 48, NT = 6; var big = new Bitmap(T * NT, T * NT);
    using (var g = Graphics.FromImage(big)) for (int r = 0; r < NT; r++) for (int c = 0; c < NT; c++)
      using (var t = Image.FromFile(Path.Combine(dl, "tiles", (tr0 + r) + "_" + (tc0 + c) + ".jpg"))) g.DrawImage(t, c * T, r * T, T, T);
    var bd = big.LockBits(new Rectangle(0, 0, big.Width, big.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
    int[] src = new int[big.Width * big.Height]; System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, src, 0, src.Length); big.UnlockBits(bd);
    int BW = big.Width; double ppd = T / 1.40625, lonL = -180 + tc0 * 1.40625, latT = 90 - tr0 * 1.40625;
    var outB = new Bitmap(OUT, OUT, PixelFormat.Format32bppArgb); int[] dst = new int[OUT * OUT];
    for (int j = 0; j < OUT; j++) for (int i = 0; i < OUT; i++) {
      double x = -OW / 2 + (i + 0.5) * OW / OUT, z = -OW / 2 + (j + 0.5) * OW / OUT;
      double fx = (Lon(x) - lonL) * ppd - 0.5, fy = (latT - Lat(z)) * ppd - 0.5;
      int px = Math.Max(0, Math.Min(BW - 2, (int)Math.Floor(fx))), py = Math.Max(0, Math.Min(BW - 2, (int)Math.Floor(fy))); double ax = Math.Max(0, Math.Min(1, fx - px)), ay = Math.Max(0, Math.Min(1, fy - py));
      double rr = 0, gg = 0, bb = 0; int[] k = { py * BW + px, py * BW + px + 1, (py + 1) * BW + px, (py + 1) * BW + px + 1 }; double[] w = { (1 - ax) * (1 - ay), ax * (1 - ay), (1 - ax) * ay, ax * ay };
      for (int q = 0; q < 4; q++) { int p = src[k[q]]; rr += ((p >> 16) & 255) * w[q]; gg += ((p >> 8) & 255) * w[q]; bb += (p & 255) * w[q]; }
      dst[j * OUT + i] = unchecked((int)0xFF000000) | ((int)rr << 16) | ((int)gg << 8) | (int)bb;
    }
    var od = outB.LockBits(new Rectangle(0, 0, OUT, OUT), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb); System.Runtime.InteropServices.Marshal.Copy(dst, 0, od.Scan0, dst.Length); outB.UnlockBits(od);
    var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg"); var ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 82L);
    outB.Save(Path.Combine(outDir, "outer_color.jpg"), enc, ep);
    return string.Format("rows {0} min {1:F0} max {2:F0} lon {3:F3}..{4:F3} lat {5:F3}..{6:F3}", rows, mn, mx, Lon(-OW/2), Lon(OW/2), Lat(OW/2), Lat(-OW/2));
  }
}
