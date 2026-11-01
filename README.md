# weaponpaints-web

Skin, sticker and glove picker website for the [cs2-WeaponPaints](https://github.com/Nereziel/cs2-WeaponPaints) plugin, forked from its website (build 466) and changed for a CS2 server run with Docker.

Changes from upstream:

- Separate T and CT loadouts (`?team=t` / `?team=ct`).
- Wear, seed and sticker editing for knives, gloves and weapons.
- StatTrak toggle per weapon.
- CSRF protection on forms; the database and Steam settings come from environment variables.
- PHP 8.3 Apache `Dockerfile`.

The code stays under the upstream project's license; see the upstream repository.

```bash
docker build -t weaponpaints-web .
```
