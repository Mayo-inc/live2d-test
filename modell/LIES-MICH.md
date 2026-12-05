# Eigenes Modell mitliefern (optional)

Leg hier ein Live2D-Modell (Cubism 3/4) ab, z. B. `modell/meinmodell.model3.json` mit `.moc3`, Texturen,
`motions/` usw., und trag den Pfad in `avatar.json` ein: `"modell": "modell/meinmodell.model3.json"`.
Danach `dotnet build -c Release` – der Ordner landet im Mod-Paket.

Achte auf die Lizenz des Modells, bevor du es veröffentlichst. Ohne Modell im Paket wählt jede Person ihr
eigenes Modell in der Avatar-Leiste („Modell wählen“, ZIP mit `.model3.json`).
