# Exemple SSO SAML2 avec ASP.NET Core

Exemple minimal utilisant le package `Sustainsys.Saml2.AspNetCore2`. Le fournisseur d'identité (IdP) est configuré par son Entity ID et son URL de métadonnées.

## Configuration

Remplacez dans `appsettings.json` :

- `Saml:IdentityProvider:EntityId` par l'Entity ID de votre IdP ;
- `Saml:IdentityProvider:MetadataLocation` par l'URL de ses métadonnées SAML ;
- `Saml:ServiceProvider:EntityId` par l'identifiant public et stable de votre application.

Déclarez ensuite votre application auprès de l'IdP. Avec cette configuration, l'ACS (Assertion Consumer Service) est `https://localhost:5001/Saml2/Acs` et l'Entity ID SP est `https://localhost:5001/Saml2`. Confirmez ces valeurs avec les métadonnées générées par l'application et la configuration de votre IdP. En production, utilisez l'URL HTTPS publique réelle.

## Exécution

Depuis le dossier `SsoSaml` :

```powershell
dotnet run --urls "https://localhost:5001"
```

Ouvrez `https://localhost:5001/login` pour démarrer l'authentification SAML, puis `https://localhost:5001/me` pour voir les claims reçus. `POST /logout` termine uniquement la session locale ; le Single Logout SAML n'est pas configuré dans cet exemple.

Pour exposer les métadonnées du Service Provider à votre IdP, utilisez l'endpoint de métadonnées fourni par Sustainsys sous le chemin `/Saml2` et confirmez son URL exacte dans votre déploiement.

## À adapter avant la production

Utilisez une URL HTTPS stable, sécurisez les cookies et configurez le certificat du Service Provider si vous devez signer les requêtes ou activer le Single Logout. Protégez les secrets et certificats avec un gestionnaire de secrets, et configurez la validation des claims/autorisation selon votre application. Ne conservez pas les valeurs `example.com` en production.
