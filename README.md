<div align="center">

# ⏻ PcDown

### Spegnimento programmato del PC, semplice e multipiattaforma

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Avalonia](https://img.shields.io/badge/UI-Avalonia-8B44AC)
![Windows](https://img.shields.io/badge/Windows-0078D6?logo=windows&logoColor=white)
![Linux](https://img.shields.io/badge/Linux-FCC624?logo=linux&logoColor=black)

<img src="docs/screenshot.png" alt="PcDown screenshot" width="420"/>

</div>

---

## ✨ Funzionalità

| | |
|---|---|
| 🕒 **Fino a 10 orari salvati** | Definisci i tuoi orari preferiti (HH:MM), salvati automaticamente |
| 🎯 **Selezione rapida** | Scegli l'orario e premi *Attiva spegnimento* |
| ⏳ **Countdown live** | Orario di spegnimento in grande 🔵 e tempo mancante HH:MM:SS 🟡 |
| ➕ **Regolazione al volo** | Pulsanti **±1m** e **±1h** per spostare lo spegnimento |
| 🔔 **Avviso preventivo** | Avviso a schermo intero con suono di campanella X minuti prima (default 10, configurabile), con possibilità di annullare |
| 🌙 **Dopo mezzanotte** | Se l'orario è già passato, lo spegnimento viene programmato per il giorno dopo |
| 💻 **Cross‑platform** | Windows (`shutdown /s`) e Linux (`systemctl poweroff`) |

## 🚀 Avvio rapido

```bash
git clone https://github.com/tommyleo/PcDown.git
cd PcDown
dotnet run
```

## 📦 Pubblicazione

```bash
# Windows
dotnet publish -c Release -r win-x64 --self-contained
# Linux
dotnet publish -c Release -r linux-x64 --self-contained
```

## 🧪 Modalità prova

Imposta la variabile d'ambiente `PCDOWN_DRYRUN=1`: il countdown funziona normalmente ma il PC **non** viene spento.

```powershell
$env:PCDOWN_DRYRUN = "1"; dotnet run
```

## ⚙️ Configurazione

Le impostazioni sono salvate in `settings.json` nella cartella dati utente:

- Windows: `%APPDATA%\PcDown\settings.json`
- Linux: `~/.config/PcDown/settings.json`

## 🐧 Nota per Linux

`systemctl poweroff` può richiedere i permessi adeguati (polkit) per l'utente corrente.

---

<div align="center">Fatto con ❤️ in C# e Avalonia</div>
