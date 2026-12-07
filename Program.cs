// Live2D Avatar – AstrieOS-Mod in C# (API 4).
//
// Ein Live2D-Modell schwebt über dem Desktop, wie bei VTube Studio:
//   - folgt der Maus, mit der Webcam auch deinem Gesicht (Face-Tracking, Kamera-Knopf in der Avatar-Leiste)
//   - Lip-Sync: mit dem Mikrofon bewegt sich der Mund, wenn du sprichst
//   - ziehen zum Verschieben, Mausrad für die Größe, eigenes Modell (.zip) über die Avatar-Leiste
//   - reagiert auf Klicks/Antippen, osu!-Kiai, neue Fenster, neue Songs, Erfolge, Schütteln (Handy) und wenn du zurückkommst
//   - Live-Untertitel: was du sagst, erscheint als Untertitel oder Sprechblase (Erkennung nur auf dem Gerät)
//   - mehrere eigene Modelle: Alt+M wechselt zum nächsten; Physik, Toggles usw. stellt AstrieOS pro Modell ein
//   - vier Desktop-Verknüpfungen: „Avatar“ (ein-/ausblenden), „Face-Tracking“ (Kamera), „Lip-Sync“ (Mikrofon)
//     und „Untertitel“; am Handy (Touch-Oberfläche) werden daraus Apps. Dazu Alt+A (Avatar ein/aus).
// Was der Avatar sagt und welche Bewegungen er nimmt, steht in avatar.json.
using System.Text.Json;
using AstrieOS;

var einstellungen = EinstellungenLesen();
var zufall = Random.Shared;
Wert modell = Wert.Leer;     // Ergebnis von Avatar.Laden / Avatar.Info
var sichtbar = true;
var tracking = false;
var mikrofon = false;
var untertitel = false;
var letzteFensterReaktion = DateTime.MinValue;
var letzteSongReaktion = DateTime.MinValue;
var letztesSchuetteln = DateTime.MinValue;

bool Geladen() => modell["geladen"].Wahr();

// ------------------------------------------------------------------ Start

Astrie.On("start", async _ =>
{
    var gespeichert = await Astrie.Speicher.Lesen("sichtbar");
    sichtbar = gespeichert.IstLeer || gespeichert.Wahr();

    await ModellLaden();
    await Einrichten();
    if (!sichtbar) await Versuchen(() => Astrie.Avatar.Zeigen(false));

    await VerknuepfungAvatar();
    await VerknuepfungTracking();
    await VerknuepfungMikrofon();
    await VerknuepfungUntertitel();
    await Versuchen(() => Astrie.Tastenkuerzel(einstellungen.Tastenkuerzel));
    await Versuchen(() => Astrie.Tastenkuerzel(einstellungen.TastenkuerzelModell));
    if (sichtbar) await Sagen("start");
});

Astrie.On("tastenkuerzel", async daten =>
{
    if (Gleich(daten["kombi"].Text(), einstellungen.TastenkuerzelModell)) await NaechstesModell();
    else await SichtbarSetzen(!sichtbar);
});

static bool Gleich(string? a, string b) =>
    string.Equals(a?.Replace(" ", ""), b.Replace(" ", ""), StringComparison.OrdinalIgnoreCase);

// Alt+M: der Reihe nach durch das Modell der Mod und die eigenen Modelle der Person
async Task NaechstesModell()
{
    if (!sichtbar) await SichtbarSetzen(true);
    try
    {
        if ((await Astrie.Avatar.Modelle()).Elemente().Any()) await Astrie.Avatar.Wechseln("naechstes");
        else await Astrie.Untertitel.Zeigen("Noch keine eigenen Modelle – über die Avatar-Leiste (Figur-Knopf) hinzufügen.", 4000, einstellungen.Sprecher);
    }
    catch (AstrieFehler fehler)
    {
        Astrie.Warn(fehler.Message);
    }
}

// Beim ersten Modell die Größe aus avatar.json (am Handy kleiner), danach entscheidet die Person
// (Mausrad, am Handy mit zwei Fingern).
async Task Einrichten()
{
    if (!Geladen() || !(await Astrie.Speicher.Lesen("eingerichtet")).IstLeer) return;
    var handy = false;
    try { handy = (await Astrie.TouchInfo())["aktiv"].Wahr(); } catch (AstrieFehler) { /* AstrieOS ohne Touch */ }
    await Versuchen(() => Astrie.Avatar.Position(groesse: handy ? einstellungen.GroesseHandy : einstellungen.Groesse));
    await Astrie.Speicher.Schreiben("eingerichtet", true);
}

async Task ModellLaden()
{
    try
    {
        modell = await Astrie.Avatar.Laden(einstellungen.Modell);
        if (Geladen())
            Astrie.Log($"Modell „{modell["name"].Text("?")}“ geladen (Cubism {modell["cubism"].Text("?")}, {modell["quelle"].Text()}" +
                $"{(modell["erzeugt"].Wahr() ? ", Einstellungen erzeugt" : "")}), Bewegungen: {modell["bewegungen"].Json}");
        else
            Astrie.Log("Noch kein Modell. In der Avatar-Leiste „Modell wählen“ (ZIP mit einer .model3.json) oder in avatar.json „modell“ setzen.");
    }
    catch (AstrieFehler fehler)
    {
        modell = Wert.Leer;
        Astrie.Warn(fehler.Message);
    }
}

// ------------------------------------------------------------------ Desktop-Verknüpfungen

Astrie.On("desktop.verknuepfung", async daten =>
{
    switch (daten["id"].Text())
    {
        case "avatar":
            await SichtbarSetzen(!sichtbar);
            break;
        case "tracking":
            await TrackingUmschalten();
            break;
        case "mikrofon":
            await MikrofonUmschalten();
            break;
        case "untertitel":
            await UntertitelUmschalten();
            break;
    }
});

Task VerknuepfungAvatar() => Versuchen(() => Astrie.Desktop.Verknuepfung(
    "avatar", "Avatar", "assets/avatar.svg",
    sichtbar ? "Avatar ausblenden" : "Avatar einblenden"));

Task VerknuepfungTracking() => Versuchen(() => Astrie.Desktop.Verknuepfung(
    "tracking", tracking ? "Tracking an" : "Face-Tracking", tracking ? "assets/kamera-an.svg" : "assets/kamera.svg",
    tracking ? "Kamera ausschalten" : "Der Avatar folgt deinem Gesicht (Webcam). Kamerabilder bleiben in AstrieOS."));

Task VerknuepfungMikrofon() => Versuchen(() => Astrie.Desktop.Verknuepfung(
    "mikrofon", mikrofon ? "Lip-Sync an" : "Lip-Sync", mikrofon ? "assets/mikro-an.svg" : "assets/mikro.svg",
    mikrofon ? "Mikrofon ausschalten" : "Der Mund bewegt sich, wenn du sprichst (Mikrofon). Ton bleibt in AstrieOS."));

Task VerknuepfungUntertitel() => Versuchen(() => Astrie.Desktop.Verknuepfung(
    "untertitel", untertitel ? "Untertitel an" : "Untertitel", untertitel ? "assets/untertitel-an.svg" : "assets/untertitel.svg",
    untertitel ? "Live-Untertitel ausschalten" : "Was du sagst, erscheint als Untertitel (Spracherkennung nur auf diesem Gerät)."));

async Task SichtbarSetzen(bool an)
{
    if (!Geladen() && an) await ModellLaden();
    try
    {
        sichtbar = await Astrie.Avatar.Zeigen(an);
    }
    catch (AstrieFehler)
    {
        // z. B. Avatar wurde entfernt: neu laden
        await ModellLaden();
        sichtbar = an && await Astrie.Avatar.Zeigen(true);
    }
    if (!sichtbar) tracking = mikrofon = untertitel = false;
    await Astrie.Speicher.Schreiben("sichtbar", sichtbar);
    await VerknuepfungAvatar();
    await VerknuepfungTracking();
    await VerknuepfungMikrofon();
    await VerknuepfungUntertitel();
    if (sichtbar) await Sagen("zurueck");
}

async Task TrackingUmschalten()
{
    if (!tracking && !sichtbar) await SichtbarSetzen(true);
    try
    {
        tracking = await Astrie.Avatar.Tracking(!tracking);
    }
    catch (AstrieFehler fehler)
    {
        tracking = false;
        Astrie.Warn(fehler.Message);
        await Versuchen(() => Astrie.Untertitel.Zeigen(fehler.Message, 5000, einstellungen.Sprecher));
    }
    await VerknuepfungTracking();
}

async Task MikrofonUmschalten()
{
    if (!mikrofon && !sichtbar) await SichtbarSetzen(true);
    try
    {
        mikrofon = await Astrie.Avatar.Mikrofon(!mikrofon);
    }
    catch (AstrieFehler fehler)
    {
        mikrofon = false;
        Astrie.Warn(fehler.Message);
        await Versuchen(() => Astrie.Untertitel.Zeigen(fehler.Message, 5000, einstellungen.Sprecher));
    }
    await VerknuepfungMikrofon();
}

async Task UntertitelUmschalten()
{
    if (!untertitel && !sichtbar) await SichtbarSetzen(true);
    try
    {
        // Das Sprachmodell lädt beim ersten Mal (~45 MB); AstrieOS zeigt dazu selbst einen Hinweis
        untertitel = await Astrie.Avatar.Untertitel(!untertitel);
    }
    catch (AstrieFehler fehler)
    {
        untertitel = false;
        Astrie.Warn(fehler.Message);
        await Versuchen(() => Astrie.Untertitel.Zeigen(fehler.Message, 5000, einstellungen.Sprecher));
    }
    await VerknuepfungUntertitel();
}

// ------------------------------------------------------------------ Was die Person in der Avatar-Leiste macht

Astrie.On("avatar.tracking", async daten =>
{
    var an = daten["aktiv"].Wahr();
    if (an == tracking) return;
    tracking = an;
    await VerknuepfungTracking();
});

Astrie.On("avatar.mikrofon", async daten =>
{
    var an = daten["aktiv"].Wahr();
    if (an == mikrofon) return;
    mikrofon = an;
    await VerknuepfungMikrofon();
});

Astrie.On("avatar.untertitel", async daten =>
{
    var an = daten["aktiv"].Wahr();
    if (an == untertitel) return;
    untertitel = an;
    await VerknuepfungUntertitel();
});

Astrie.On("avatar.sichtbar", async daten =>
{
    sichtbar = daten["sichtbar"].Wahr();
    if (!sichtbar) tracking = mikrofon = untertitel = false;
    await Astrie.Speicher.Schreiben("sichtbar", sichtbar);
    await VerknuepfungAvatar();
    if (sichtbar) return;
    await VerknuepfungTracking();
    await VerknuepfungMikrofon();
    await VerknuepfungUntertitel();
});

Astrie.On("avatar.modell", async daten =>
{
    // „eigenes“: die Person hat ein Modell gewählt. „mod“: eigenes entfernt → das aus avatar.json laden.
    if (daten["quelle"].Text() == "mod") await ModellLaden();
    else modell = await Astrie.Avatar.Info();
    await Einrichten();
    if (Geladen()) await Sagen("start");
});

// ------------------------------------------------------------------ Reaktionen

Astrie.On("avatar.klick", async daten =>
{
    if (!Geladen()) return;
    var bereich = daten["bereich"].Text("koerper") ?? "koerper";
    var gruppe = BewegungFuer(bereich);
    if (gruppe is not null) await Versuchen(() => Astrie.Avatar.Bewegung(gruppe));
    else await Versuchen(() => Astrie.Avatar.Parameter(new Dictionary<string, double?> { ["ParamCheek"] = 1 }, 1500));
    await Sagen("klick");
});

Astrie.On("kiai", async daten =>
{
    if (daten["type"].Text() != "start" || !Geladen() || !sichtbar) return;
    var kiai = einstellungen.Kiai;
    if (kiai?.Ausdruck is { } ausdruck) await Versuchen(() => Astrie.Avatar.Ausdruck(ausdruck));
    else await Versuchen(() => Astrie.Avatar.Parameter(new Dictionary<string, double?> { ["ParamCheek"] = 1, ["ParamMouthForm"] = 1 }, 3000));
    var gruppe = kiai?.Bewegung ?? BewegungFuer("kiai");
    if (gruppe is not null) await Versuchen(() => Astrie.Avatar.Bewegung(gruppe));
    await Sagen("kiai");
});

Astrie.On("fenster.geoeffnet", async _ =>
{
    if (!Geladen() || !sichtbar || tracking) return;
    if (DateTime.UtcNow - letzteFensterReaktion < TimeSpan.FromSeconds(20)) return;
    letzteFensterReaktion = DateTime.UtcNow;
    // Neue Fenster gehen meist in der Mitte auf: kurz dorthin schauen
    await Versuchen(() => Astrie.Avatar.Schauen(-0.7, 0.1, 1800));
    if (zufall.NextDouble() < 0.35) await Sagen("fenster");
});

Astrie.On("titel", async daten =>
{
    // Neuer Song im Mediaplayer: manchmal ein Kommentar, höchstens einmal pro Minute
    if (!Geladen() || !sichtbar) return;
    if (DateTime.UtcNow - letzteSongReaktion < TimeSpan.FromMinutes(1) || zufall.NextDouble() > 0.4) return;
    letzteSongReaktion = DateTime.UtcNow;
    var titel = daten["titel"].Text("") ?? "";
    if (titel.Length == 0) return;
    await Sagen("titel", ("titel", titel), ("kuenstler", daten["kuenstler"].Text("?") ?? "?"));
});

Astrie.On("erfolg", async daten =>
{
    if (!Geladen() || !sichtbar) return;
    await Versuchen(() => Astrie.Avatar.Parameter(new Dictionary<string, double?> { ["ParamMouthForm"] = 1, ["ParamCheek"] = 1 }, 2500));
    if (BewegungFuer("kiai") is { } gruppe) await Versuchen(() => Astrie.Avatar.Bewegung(gruppe));
    await Sagen("erfolg", ("name", daten["name"].Text("?") ?? "?"));
});

Astrie.On("geschuettelt", async daten =>
{
    // Handy kräftig geschüttelt: dem Avatar wird schwindelig
    if (!Geladen() || !sichtbar || daten["staerke"].Zahl(0) < 30) return;
    if (DateTime.UtcNow - letztesSchuetteln < TimeSpan.FromSeconds(8)) return;
    letztesSchuetteln = DateTime.UtcNow;
    await Versuchen(() => Astrie.Geraet.Vibrieren(40, 60, 40));
    await Versuchen(() => Astrie.Avatar.Parameter(new Dictionary<string, double?>
    {
        ["ParamEyeLOpen"] = 0.2, ["ParamEyeROpen"] = 0.2, ["ParamAngleZ"] = -18, ["ParamBodyAngleZ"] = -8, ["ParamMouthForm"] = -1
    }, 2200));
    await Sagen("schuetteln");
});

Astrie.On("inaktiv", async daten =>
{
    if (!Geladen()) return;
    if (daten["inactive"].Wahr())
    {
        // Müde Augen, solange niemand da ist
        await Versuchen(() => Astrie.Avatar.Parameter(new Dictionary<string, double?> { ["ParamEyeLOpen"] = 0.35, ["ParamEyeROpen"] = 0.35 }));
    }
    else
    {
        await Versuchen(() => Astrie.Avatar.Parameter(new Dictionary<string, double?> { ["ParamEyeLOpen"] = null, ["ParamEyeROpen"] = null }));
        if (sichtbar) await Sagen("zurueck");
    }
});

// ------------------------------------------------------------------ Hilfen

// Bewegungsgruppe für einen angeklickten Bereich: erst avatar.json („klick“), sonst irgendeine Gruppe außer Idle.
string? BewegungFuer(string bereich)
{
    var gruppen = modell["bewegungen"].Als<Dictionary<string, int>>() ?? new();
    if (einstellungen.Klick?.TryGetValue(bereich, out var gewuenscht) == true && gruppen.ContainsKey(gewuenscht)) return gewuenscht;
    var andere = gruppen.Keys.Where(g => !g.Equals("Idle", StringComparison.OrdinalIgnoreCase) && gruppen[g] > 0).ToArray();
    return andere.Length == 0 ? null : andere[zufall.Next(andere.Length)];
}

// Ein zufälliger Satz aus avatar.json; {name} usw. werden durch `werte` ersetzt.
async Task Sagen(string art, params (string Name, string Wert)[] werte)
{
    // Ohne Modell redet niemand (nur der Hinweis „Modell wählen“ ist zu sehen)
    if (!sichtbar || !Geladen() || einstellungen.Saetze?.TryGetValue(art, out var saetze) != true || saetze!.Length == 0) return;
    var satz = saetze[zufall.Next(saetze.Length)];
    foreach (var (name, wert) in werte) satz = satz.Replace($"{{{name}}}", wert);
    var ms = Math.Clamp(satz.Length * 70, 1200, 4000);
    await Versuchen(() => Astrie.Untertitel.Zeigen(satz, ms + 800, einstellungen.Sprecher));
    await Versuchen(() => Astrie.Avatar.Sprechen(ms));
}

// Fehler wie „Erlaubnis ist aus“ oder ein Limit sollen die Mod nicht stören – nur ins Log.
static async Task Versuchen(Func<Task> aufruf)
{
    try { await aufruf(); }
    catch (AstrieFehler fehler) { Astrie.Warn(fehler.Message); }
}

static Einstellungen EinstellungenLesen()
{
    try
    {
        return JsonSerializer.Deserialize<Einstellungen>(Astrie.Datei("avatar.json"), new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new();
    }
    catch (Exception fehler) when (fehler is AstrieFehler or JsonException)
    {
        Astrie.Warn($"avatar.json: {fehler.Message} – nehme die Standardwerte.");
        return new();
    }
}

record Einstellungen(
    string? Modell = null,
    string Sprecher = "Avatar",
    double Groesse = 0.55,
    double GroesseHandy = 0.4,
    string Tastenkuerzel = "Alt+A",
    string TastenkuerzelModell = "Alt+M",
    Dictionary<string, string>? Klick = null,
    KiaiEinstellung? Kiai = null,
    Dictionary<string, string[]>? Saetze = null);

record KiaiEinstellung(string? Ausdruck = null, string? Bewegung = null);
