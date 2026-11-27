# No Auger Recoil

Mod de cliente para **7 Days to Die** que elimina el retroceso de cámara de la **barrena** (`meleeToolPickT3Auger`) y la **motosierra** (`meleeToolAxeT3Chainsaw`). Las herramientas siguen disparando y animando con normalidad; solo dejan de mover la vista.

## Requisitos

- 7 Days to Die con EAC desactivado.
- `0_TFP_Harmony` instalado en `Mods/` (viene con el juego).
- No requiere instalar nada en el servidor. Es un mod solo de cliente.

## Instalación

1. Descarga `NoAugerRecoil-vX.Y.Z.zip` desde la sección Releases y descomprímelo en:
   `7 Days To Die/Mods/`
   También puedes copiar la carpeta `NoAugerRecoil/` del repositorio.
2. Reinicia el juego.
3. Entra al mundo y dispara la barrena.

La estructura instalada debe quedar así:

```text
Mods/
└── NoAugerRecoil/
    ├── ModInfo.xml
    └── NoAugerRecoil.dll
```

## Estructura del repositorio

```text
.
├── NoAugerRecoil/          # carpeta que se instala en Mods/
│   ├── ModInfo.xml
│   └── NoAugerRecoil.dll
├── src/
│   └── NoAugerRecoil.cs    # código fuente
├── scripts/
│   └── release-wizard.sh   # asistente de releases
├── .release/               # convenciones del flujo de release
├── CHANGELOG.md
├── README.md
└── .gitignore
```

`ModInfo.xml` y el DLL deben quedar en la raíz de `NoAugerRecoil/`: el cargador de mods del juego solo busca DLLs en ese nivel.

## Cómo funciona

El mod usa Harmony para enganchar `EntityPlayerLocal.OnFired`, el método que aplica el retroceso de cámara. Si el arma en la mano es `meleeToolPickT3Auger` o `meleeToolAxeT3Chainsaw`, ejecuta solo la animación de disparo y omite el resto del método; para cualquier otra arma no hace nada.

- No modifica daño, cadencia, alcance ni dispersión.
- Cubre la barrena y la motosierra; no toca otras armas.
- No se ejecuta en el servidor.

## Compilar

Requiere `mcs` (Mono) y una instalación local del juego:

```bash
GAME_DIR="$HOME/.local/share/Steam/steamapps/common/7 Days To Die"
MANAGED="$GAME_DIR/7DaysToDie_Data/Managed"

mcs -target:library -out:NoAugerRecoil/NoAugerRecoil.dll \
  -r:"$MANAGED/Assembly-CSharp.dll" \
  -r:"$GAME_DIR/Mods/0_TFP_Harmony/0Harmony.dll" \
  -r:"$MANAGED/UnityEngine.CoreModule.dll" \
  -r:"$MANAGED/UnityEngine.dll" \
  -r:"$MANAGED/netstandard.dll" \
  src/NoAugerRecoil.cs
```

## Releases

El repositorio incluye un wizard interactivo que sigue el flujo de `.release/`:

```bash
./scripts/release-wizard.sh
```

El wizard:

1. Comprueba que el árbol esté limpio y que `gh` esté autenticado.
2. Propone la siguiente versión a partir de los commits y te deja cambiarla.
3. Genera la sección del `CHANGELOG.md` y te la enseña para aprobarla.
4. Actualiza `NoAugerRecoil/ModInfo.xml`, crea el commit `chore(release): vX.Y.Z`, el tag anotado y la rama `release/vX.Y.Z`.
5. Genera `dist/NoAugerRecoil-vX.Y.Z.zip`, enseña exactamente qué va a pushear y pide una última confirmación antes de publicar el release en GitHub con el ZIP adjunto.

Necesita `gh auth login`, Python 3 y un editor de texto (`$EDITOR`, `nano`, `vim` o `vi`). Si cancelas en la última confirmación, los comandos para terminar la publicación quedan en pantalla. El ZIP contiene la carpeta `NoAugerRecoil/` en la raíz, lista para descomprimir en `Mods/`.

## Estado

El juego carga e inicializa el mod correctamente (verificado en el log). No se ha probado en una partida real.
