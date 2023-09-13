# Neues Release erstellen und deployen

Um ein neues Release zu erstellen und zu deployen, müssen die folgende Schritte nacheinander durchgeführt werden.

## Release vorbereiten

1. Neue Version in `CHANGELOG.md` ausfüllen.
2. In `variables.tf` Docker-Images Tags ändern.
   - Staging Env: `staging-api-image` und `staging-admin-frontend-image`
   - Prod Env: `prod-api-image` und `prod-admin-frontend-image`
3. Ggf. Version in `Docs/public-api-spec.yaml` erhöhen.
4. Änderungen zu Git pushen.

## Git Tag erstellen

1. Als nächstes muss entsprechend der neuen Version ein entsprechendes Git Tag erzeugt werden mit dem Präfix `v` -- z.B. `v1.2.0-rc2`.

```
git tag -a v1.0.0-rc2
git push origin v1.0.0-rc2
```

2. Warten bis CI (GitHub Actions) die Images für AWS gebaut und in das Registry (ECR) gepusht hat.

## Deploy via Terraform

Zuvor müssen die Zugangsdaten für AWS eingerichtet worden sein.

1. `cd Deploy/AWS`
2. `terraform apply`
   - Terraform fragt nach einigen Zugangsdaten. Diese sind in 1password abgelegt.
   - Im nächsten Schritt berechnet Terraform die Unterschiede. Diese sollten auf Plausibilität kontrolliert werden.
   - **ACHTUNG: Falsch eingegebene Zugangsdaten führen nicht zu einem Fehler, sondern zu einer großen Anzahl an erkannten Änderungen.
     Das Deployment wird dann nicht funktionieren**
3. Wenn alles erfolgreich war, endet Terraform mit _Apply complete_.
4. Warten, bis das Deployment verfügbar ist (typisch sind 2min).

Die aktuell deployte Version kann unter dem Endpunkt `/v1/version` abgefragt werden.

- [api.patenmatch.de/v1/version](https://api.patenmatch.de/v1/version)
- [api.staging.patenmatch.de/v1/version](https://api.staging.patenmatch.de/v1/version)

## Deploy Frontend

Wir unterscheiden zwischen der Staging und der Production Version. Der typische Workflow sieht vor, zuerst die aktuelle Version als Staging Version zu deployen, zu testen und dann die Production Version zu deployen.

### Staging Deployment

1. Navigate into UserFrontend folder `cd UserFrontend/`
2. Build NextJS app `npm run build`
3. Export app to static files in ./out directory with staging environment `npm run export:staging`
4. Navigate to deployment folder `cd ../Deploy/AWS`
5. Run script to sync the static files to staging AWS S3 `sh sync_user_frontend.sh staging`

### Production Deployment

1. Navigate into UserFrontend folder `cd UserFrontend/`
2. Build NextJS app `npm run build`
3. Export app to static files in ./out directory with production environment `npm run export:prod`
4. Navigate to deployment folder `cd ../Deploy/AWS`
5. Run script to sync the static files to production AWS S3 `sh sync_user_frontend.sh prod`
