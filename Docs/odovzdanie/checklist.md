# Checklist odovzdania (portál)

- [ ] **Zdrojové kódy** – zip z GitHubu (Code → Download ZIP) alebo odkaz na repo
- [ ] **Buildy** – WebGL + Android APK (z posledného Release)
- [ ] **GDD** (PDF)
- [ ] **ADD** (PDF)
- [ ] **TDD** (PDF)
- [ ] **Testovacie záznamy** – plán, prípady, protokoly s bugmi a riešeniami
- [ ] **README** – ako projekt spustiť, používať a upravovať
- [ ] **Trailer do 1 minúty**
- [ ] **Krátky opis projektu** – [popis-projektu.md](popis-projektu.md)
- [ ] Výsledky dotazníka
- [ ] Projekt sa spustí na čistom počítači/zariadení (overené Adamom)

## Windows prototyp

V Unity 6000.3.29f1 vytvoriť Windows build `STOPA.exe` do samostatného priečinka. Na zabalenie z koreňa repozitára použiť PowerShell a Windows SDK. Certifikát vydavateľa s privátnym kľúčom musí byť dostupný pod účtom, ktorý balí vydanie. Do premennej `$teamThumbprint` vložiť odtlačok tímového certifikátu z úložiska CurrentUser\My.

```powershell
./Unity/Tools/Pack-STOPA-Windows.ps1 -BuildDirectory ./Builds/Windows -OutputZip ./Builds/STOPA-Windows.zip -SigningThumbprint $teamThumbprint
```

Skript overí manifest `asInvoker`, podpis a časovú pečiatku. Môže tiež zabaliť už podpísaný build bez argumentu `-SigningThumbprint`. Pre interný build je dostupné `-UnsignedPreview`. Po vydaní nového Windows balíka aktualizovať verziu a SHA-256 v `Play-STOPA.cmd` podľa výstupu skriptu. Adamov test vykonať cez stiahnutý ZIP na čistom štandardnom účte so zapnutými pôvodnými ochrannými politikami Windows.
