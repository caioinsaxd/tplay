# tplay — Terminal Music Player

A terminal-based music player with a 100% ASCII interface.

## Features

- Play `.mp3`, `.flac`, `.ogg`, `.wav` files
- ASCII audio visualizer
- Album art converted to ASCII
- Keyboard-driven controls

## Build

```bash
cd src
dotnet restore
dotnet build
```

## Run

```bash
dotnet run -- <music-directory>
```

## Controls

| Key | Action |
|-----|--------|
| Space | Play/Pause |
| →/← | Seek ±5s |
| n | Next track |
| p | Previous track |
| +/- | Volume |
| s | Toggle shuffle |
| r | Toggle repeat |
| q | Quit |
