<div align="center">
  <img src="media/logo.png" alt="logo" width="200" />
  <h1>RégieMaster</h1>
  <p>Une application faite pour les régisseurs lumière !</p>

<details>
  <summary>Autres logiciels liés</summary>
  <ul>
    <li>
      <a href="https://codefirst.iut.uca.fr/gitlab/IUT_INF63/projets-etudiants/SAE_assistant_regie/php">
      Site web</a>
    </li>
    <li>
      <a href="https://codefirst.iut.uca.fr/gitlab/IUT_INF63/projets-etudiants/SAE_assistant_regie/android">
      Application mobile</a>
    </li>
    <li>
        <a href="https://codefirst.iut.uca.fr/gitlab/IUT_INF63/projets-etudiants/SAE_assistant_regie/blazor">
        Application administrateur</a>
    </li>
    <li>
        <a href="https://codefirst.iut.uca.fr/gitlab/IUT_INF63/projets-etudiants/SAE_assistant_regie/server">
        Serveur Python</a>
    </li>
  </ul>
</details>
</div>

## Fonctionnalité
Logiciel permettant de communiquer avec une base de données, réalisant les opérations CRUD nécessaires pour le bon fonctionnement des applications.

## Utilisation
Vous pouvez avoir un aperçu de son utilisation sur [swagger](https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master-swagger/).

[Connecter](https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master-swagger/#/Auth/Auth_Login) (/api/v2/auth/login) ou [enregistrer](https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master-swagger/#/Auth/Auth_Register) (/api/v2/auth/register) vous afin d'avoir les droits nécessaires pour effectuer les opérations. Ainsi, en vous connectant via la route /api/v2/auth/login  récupérer le token qui sera présenté comme ceci :
```
{
  "accessToken": "<token>",
  "refreshToken": "...",
  "expiresIn": 3600,
  "tokenType": "Bearer"
}
```

En haut de la page, le bouton **Authorize**, vous permettra de vous connecter en entrant :
```
Bearer <token>
```

Enfin, vous pouvez réaliser des opérations via les différentes sections.