## Live2D Avatar – AstrieOS-Mod (C#)

Ein Live2D-Modell schwebt über deinem AstrieOS-Desktop, wie bei VTube Studio:

- folgt der Maus, mit **Face-Tracking** per Webcam auch deinem Gesicht (Kopf, Augen, Blick, Brauen, Mund)
- **Lip-Sync** übers Mikrofon: der Mund bewegt sich, wenn du sprichst
- **ziehen** zum Verschieben, **Mausrad** für die Größe, kleine Leiste für Kamera, Kalibrieren, eigenes Modell, Ausblenden
- reagiert auf **Klicks**, osu!-**Kiai**, neue **Fenster** und wenn du **zurückkommst** (mit Untertiteln + Mundbewegung)
- drei **Desktop-Verknüpfungen**: „Avatar“ (ein-/ausblenden), „Face-Tracking“ (Kamera) und „Lip-Sync“ (Mikrofon)

Braucht AstrieOS mit Mod-API **3** (`astrie.avatar`, `astrie.desktop`).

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

`avatar.json`: Modell im Paket, Sprechername, Startgröße, welche Bewegung beim Klick auf welchen Bereich,
Kiai-Ausdruck/-Bewegung und die Sätze. Code: `Program.cs`.

### Erlaubnisse

`avatar` (Modell zeigen), `kamera` (Face-Tracking – Kamerabilder bleiben in AstrieOS, die Mod bekommt sie nie),
`mikrofon` (Lip-Sync – nur die Lautstärke bewegt den Mund, kein Ton geht an die Mod),
`desktop` (Verknüpfungen), `untertitel` (Sprechblasen).
