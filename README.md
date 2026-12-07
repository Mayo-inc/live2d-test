## Live2D Avatar – AstrieOS-Mod (C#)

Ein Live2D-Modell schwebt über deinem AstrieOS-Desktop, wie bei VTube Studio:

- folgt der Maus, mit **Face-Tracking** per Webcam auch deinem Gesicht (Kopf, Augen, Blick, Brauen, Mund)
- **Lip-Sync** übers Mikrofon: der Mund bewegt sich, wenn du sprichst
- **Live-Untertitel**: was du sagst, erscheint Wort für Wort als Untertitel oder Sprechblase (Deutsch/Englisch,
  Spracherkennung nur auf deinem Gerät; das Sprachmodell lädt beim ersten Mal ~45 MB)
- **mehrere eigene Modelle**: im Modell-Menü der Leiste hinzufügen, wechseln, löschen – oder **Alt+M** für das nächste
- **Einstellungen pro Modell** (Zahnrad in der Leiste): Physik (Stärke, Wind), **Toggles** für Ausdrücke und
  Parameter mit eigenen Tastenkürzeln (VTube-Studio-Hotkeys werden übernommen), Tracking- und Lip-Sync-Feinheiten,
  Idle/Atmen/Blinzeln, Spiegeln, Drehung, Deckkraft
- **ziehen** zum Verschieben, **Mausrad** für die Größe, kleine Leiste für Kamera, Kalibrieren, eigenes Modell, Ausblenden
- **am Handy** (Touch-Oberfläche): antippen zeigt die Leiste, mit einem Finger ziehen, mit zwei Fingern die Größe ändern;
  startet dort kleiner (`groesseHandy`)
- reagiert auf **Klicks**, osu!-**Kiai**, neue **Fenster**, neue **Songs**, **Erfolge**, **Schütteln** (Handy, mit
  Vibration) und wenn du **zurückkommst** (mit Untertiteln + Mundbewegung)
- vier **Desktop-Verknüpfungen**: „Avatar“ (ein-/ausblenden), „Face-Tracking“ (Kamera), „Lip-Sync“ (Mikrofon) und
  „Untertitel“ – am Handy erscheinen sie als Apps
- Tastenkürzel **Alt+A**: Avatar ein-/ausblenden, **Alt+M**: nächstes Modell (in `avatar.json` änderbar)

Braucht AstrieOS mit Mod-API **4** und dem Avatar-Stand mit Modell-Bibliothek und Live-Untertiteln
(`astrie.avatar.wechseln`, `astrie.avatar.untertitel`).

### Bauen

```sh
dotnet build -c Release     # .NET 10 SDK
```

- `Live2dAvatar.dll` – die gebaute Mod (führt AstrieOS aus, mit committen)
- `bin/mod-paket/live2d-avatar.zip` – in AstrieOS unter **Einstellungen → Modding → Mod installieren**

### Modell

Im Paket ist **kein** Modell. Beim ersten Start zeigt der Avatar „Modell wählen…“: ZIP, Ordner oder Dateien wählen
oder einfach auf den Avatar ziehen – AstrieOS merkt es sich. Es geht Cubism 3 bis 5.3 (`.model3.json` + `.moc3`),
auch nur eine `.moc3` mit Texturen und VTube-Studio-Ordner. Cubism 2 (`.moc`) geht, wenn du die alte Laufzeit
`live2d.min.js` selbst hast: Beim Ablegen eines Cubism-2-Modells fragt AstrieOS danach (oder Avatar-Leiste → Modell →
„Cubism-2-Laufzeit hinzufügen…“). Sie bleibt nur in deinem Browser – weder AstrieOS noch diese Mod liefern sie mit.
Eigenes Modell mitliefern: siehe `modell/LIES-MICH.md`.

### Anpassen

`avatar.json`: Modell im Paket, Sprechername, Startgröße (Desktop und Handy), Tastenkürzel (`tastenkuerzel`,
`tastenkuerzelModell`), welche Bewegung beim
Klick auf welchen Bereich, Kiai-Ausdruck/-Bewegung und die Sätze (`{titel}`, `{kuenstler}` und `{name}` werden ersetzt). Code: `Program.cs`.

### Erlaubnisse

`avatar` (Modell zeigen), `kamera` (Face-Tracking – Kamerabilder bleiben in AstrieOS, die Mod bekommt sie nie),
`mikrofon` (Lip-Sync und Live-Untertitel – die Erkennung läuft in AstrieOS, weder Ton noch Text gehen an die Mod),
`desktop` (Verknüpfungen), `untertitel` (Sprechblasen).
