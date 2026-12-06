# One-time data converter server (NOT needed to play the game).
# Serves the game folder AND lets tools/convert.html save the converted files into assets/.
# Run:  powershell -ExecutionPolicy Bypass -File tools\convert-server.ps1   then open http://localhost:8081/tools/convert.html
param([int]$Port = 8081)
$root = Split-Path $PSScriptRoot -Parent
$allowed = @('jezero_height.bin', 'jezero_color.jpg', 'jezero_color_hi.jpg', 'jezero_map.jpg', 'jezero_info.json', 'ui_bg.jpg', 'ui_bg_phone.jpg')
$listener = New-Object System.Net.HttpListener
$listener.Prefixes.Add("http://localhost:$Port/")
$listener.Start()
Write-Host "Converter server: http://localhost:$Port/tools/convert.html"
$types = @{ '.html'='text/html; charset=utf-8'; '.js'='text/javascript'; '.jpg'='image/jpeg'; '.png'='image/png'; '.json'='application/json'; '.tif'='image/tiff'; '.glb'='model/gltf-binary'; '.bin'='application/octet-stream' }
while ($listener.IsListening) {
  $ctx = $listener.GetContext(); $req = $ctx.Request; $res = $ctx.Response
  try {
    if ($req.HttpMethod -eq 'POST' -and $req.Url.AbsolutePath -eq '/save') {
      $name = $req.QueryString['name']
      if ($allowed -contains $name) {
        $out = Join-Path (Join-Path $root 'assets') $name
        $fs = [IO.File]::Create($out); $req.InputStream.CopyTo($fs); $fs.Close()
        Write-Host "saved $name"; $res.StatusCode = 200
      } else { $res.StatusCode = 403 }
    } else {
      $path = [Uri]::UnescapeDataString($req.Url.AbsolutePath).TrimStart('/'); if ($path -eq '') { $path = 'index.html' }
      $file = Join-Path $root $path
      if ((Test-Path $file -PathType Leaf) -and ((Resolve-Path $file).Path.StartsWith($root))) {
        $ext = [IO.Path]::GetExtension($file).ToLower()
        $res.ContentType = $(if ($types[$ext]) { $types[$ext] } else { 'application/octet-stream' })
        $fs = [IO.File]::OpenRead($file); $res.ContentLength64 = $fs.Length; $fs.CopyTo($res.OutputStream); $fs.Close()
      } else { $res.StatusCode = 404 }
    }
  } catch { Write-Host $_ }
  $res.Close()
}
